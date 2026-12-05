using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon
{
	/// <summary>
	/// Single-action / lever / pump / bolt guns: after a shot, when the player
	/// releases fire, pulse one native attack to start the real cock animation,
	/// then disable attack until that animation has had time to finish.
	/// Double-action revolvers are excluded — they already fire on one click.
	/// </summary>
	internal sealed class AutoCock : UpdateableItem
	{
		private const uint InputAttack = 0x07CE1E61;
		private const uint InputHorseAttack = 0x60C81CDE;
		private const uint InputVehAttack = 0x27AD4433;

		private enum Phase : byte
		{
			Idle,
			WaitRelease,
			Block
		}

		private Phase _phase = Phase.Idle;
		private int _blockFrames;
		private bool _forced;

		public AutoCock(string title) : base(title)
		{
			IsActive = true;
		}

		private static bool IsDoubleActionRevolver(uint weapon)
		{
			return weapon == GET_HASH_KEY("WEAPON_REVOLVER_DOUBLEACTION")
				|| weapon == GET_HASH_KEY("WEAPON_REVOLVER_DOUBLEACTION_MICAH")
				|| weapon == GET_HASH_KEY("WEAPON_REVOLVER_DOUBLEACTION_GAMBLER")
				|| weapon == GET_HASH_KEY("WEAPON_REVOLVER_DOUBLEACTION_EXOTIC");
		}

		private static bool NeedsManualCock(uint weapon)
		{
			// Double-action: one click cocks+fires. Auto-cock would fire a second shot.
			if (IsDoubleActionRevolver(weapon))
			{
				return false;
			}

			if (IS_WEAPON_REVOLVER(weapon))
			{
				return true;
			}

			if (IS_WEAPON_REPEATER(weapon) || IS_WEAPON_RIFLE(weapon) || _IS_WEAPON_SNIPER(weapon))
			{
				return true;
			}

			if (weapon == GET_HASH_KEY("WEAPON_SHOTGUN_PUMP")
				|| weapon == GET_HASH_KEY("WEAPON_SHOTGUN_REPEATING"))
			{
				return true;
			}

			return weapon == GET_HASH_KEY("WEAPON_PISTOL_VOLCANIC");
		}

		/// <summary>Block duration long enough for the native cock/pump/lever anim.</summary>
		private static int GetBlockFrames(uint weapon)
		{
			if (IS_WEAPON_REVOLVER(weapon) || weapon == GET_HASH_KEY("WEAPON_PISTOL_VOLCANIC"))
			{
				return 36; // ~0.6s
			}
			if (IS_WEAPON_REPEATER(weapon)
				|| weapon == GET_HASH_KEY("WEAPON_SHOTGUN_PUMP")
				|| weapon == GET_HASH_KEY("WEAPON_SHOTGUN_REPEATING"))
			{
				return 55; // ~0.9s lever/pump
			}
			// Bolt rifles / snipers / varmint
			return 50;
		}

		private static bool IsPlayerAttackHeld()
		{
			const int pad = 0;
			return IS_CONTROL_PRESSED(pad, InputAttack)
				|| IS_CONTROL_PRESSED(pad, InputHorseAttack)
				|| IS_CONTROL_PRESSED(pad, InputVehAttack);
		}

		private static void InjectAttackPulse()
		{
			const int pad = 0;
			SET_CONTROL_VALUE_NEXT_FRAME(pad, InputAttack, 1.0f);
			if (IS_PED_ON_MOUNT(PlayerPed))
			{
				SET_CONTROL_VALUE_NEXT_FRAME(pad, InputHorseAttack, 1.0f);
			}
			if (IS_PED_IN_ANY_VEHICLE(PlayerPed, false))
			{
				SET_CONTROL_VALUE_NEXT_FRAME(pad, InputVehAttack, 1.0f);
			}
		}

		private static void DisableAttackThisFrame()
		{
			const int pad = 0;
			DISABLE_CONTROL_ACTION(pad, InputAttack, true);
			DISABLE_CONTROL_ACTION(pad, InputHorseAttack, true);
			DISABLE_CONTROL_ACTION(pad, InputVehAttack, true);
		}

		private void Reset()
		{
			_phase = Phase.Idle;
			_blockFrames = 0;
			_forced = false;
		}

		protected override unsafe void OnUpdate()
		{
			uint weapon = 0;
			if (!GET_CURRENT_PED_WEAPON(PlayerPed, &weapon, true, 0, false)
				|| !IS_WEAPON_VALID(weapon)
				|| !NeedsManualCock(weapon)
				|| IS_PED_RELOADING(PlayerPed))
			{
				Reset();
				return;
			}

			bool ready = IS_PED_WEAPON_READY_TO_SHOOT(PlayerPed);

			switch (_phase)
			{
				case Phase.Idle:
					if (!ready && (IS_PED_SHOOTING(PlayerPed) || IsPlayerAttackHeld()))
					{
						_phase = Phase.WaitRelease;
					}
					break;

				case Phase.WaitRelease:
					if (ready)
					{
						Reset();
						break;
					}
					if (IsPlayerAttackHeld())
					{
						break;
					}

					// Must still be uncocked — otherwise a pulse would fire.
					if (!IS_PED_WEAPON_READY_TO_SHOOT(PlayerPed))
					{
						InjectAttackPulse();
					}

					_phase = Phase.Block;
					_blockFrames = GetBlockFrames(weapon);
					_forced = false;
					DisableAttackThisFrame();
					break;

				case Phase.Block:
					// Eat attack for the whole cock window so the pulse cannot become a shot.
					DisableAttackThisFrame();

					if (_blockFrames > 0)
					{
						_blockFrames--;
					}

					// Only force-cock near the end if the anim never finished — keeps ROF honest.
					if (!ready && !_forced && _blockFrames > 0 && _blockFrames <= 5)
					{
						_SET_FORCE_CURRENT_WEAPON_INTO_COCKED_STATE(PlayerPed, 0);
						_SET_FORCE_CURRENT_WEAPON_INTO_COCKED_STATE(PlayerPed, 1);
						_forced = true;
					}

					if (_blockFrames <= 0)
					{
						if (!IS_PED_WEAPON_READY_TO_SHOOT(PlayerPed))
						{
							_SET_FORCE_CURRENT_WEAPON_INTO_COCKED_STATE(PlayerPed, 0);
							_SET_FORCE_CURRENT_WEAPON_INTO_COCKED_STATE(PlayerPed, 1);
						}
						Reset();
					}
					break;
			}
		}

		protected override void OnInactive()
		{
			Reset();
		}
	}
}
