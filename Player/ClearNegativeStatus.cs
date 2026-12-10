using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	/// <summary>
	/// Clear drunk / dirt / poison / sickness and related visual status effects.
	/// Drunk warp is driven by short_update via Global_1935436 — must zero that
	/// or PlayerDrunk01 is replayed every frame.
	/// </summary>
	internal sealed class ClearNegativeStatus : TriggerItem
	{
		private const int SaFatigued = 9;
		private const int SaInebriated = 10;
		private const int SaPoisoned = 11;
		private const int SaOverfed = 14;
		private const int SaSickness = 15;
		private const int SaDirtiness = 16;
		private const int SaDirtinessHat = 17;
		private const int SaDirtinessSkin = 22;

		// Matches long_update func_385 / pause_menu sober path.
		private const int DrunkGlobal = 1935436;
		private const int DrunkStage = 0;
		private const int DrunkLevel = 9;       // f_9
		private const int DrunkPassOut = 8;     // f_8
		private const int DrunkSoberFlag = 11;  // f_11
		private const int DrunkFxStrength = 12; // f_12
		private const int DrunkFxTarget = 13;   // f_12.f_1
		private const int DrunkFxPotency = 14;  // f_12.f_2
		private const int DrunkFxPrev = 15;     // f_12.f_3
		private const int DrunkFxFlag = 16;     // f_12.f_4

		// eUiRpgStatusEffect (skip STATUS_NONE = 0)
		private static readonly int[] StatusIcons =
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14,
		};

		private static readonly int[] NegativeAttrs =
		{
			SaFatigued,
			SaInebriated,
			SaPoisoned,
			SaOverfed,
			SaSickness,
			SaDirtiness,
			SaDirtinessHat,
			SaDirtinessSkin,
		};

		private static readonly string[] DrunkPostFx =
		{
			"PlayerDrunk01",
			"PlayerDrunk01_PassOut",
			"PlayerDrunkAberdeen",
			"PlayerDrunkSaloon1",
			"PlayerWakeUpDrunk",
			"PlayerDrugsPoisonWell",
			"playerdrugshalluc01",
		};

		public ClearNegativeStatus(string caption) : base(caption)
		{
		}

		protected override unsafe void OnExecute()
		{
			int ped = PlayerPed;
			if (ped == 0 || !DOES_ENTITY_EXIST(ped))
			{
				SetTips("玩家无效");
				return;
			}

			foreach (int attr in NegativeAttrs)
			{
				SET_ATTRIBUTE_POINTS(ped, attr, 0);
				SET_ATTRIBUTE_BASE_RANK(ped, attr, 0);
				DISABLE_ATTRIBUTE_OVERPOWER(ped, attr);
			}

			ClearDrunkState(ped);

			_SET_PED_DIRT_CLEANED(ped, 0.0f, -1, true, true);
			CLEAR_PED_ENV_DIRT(ped);
			CLEAR_PED_BLOOD_DAMAGE(ped);
			_CLEAR_PED_BLOOD_DAMAGE_FACIAL(ped, 0);
			CLEAR_PED_DAMAGE_DECAL_BY_ZONE(ped, 10, "ALL");
			CLEAR_PED_WETNESS(ped);

			foreach (int icon in StatusIcons)
			{
				_STOP_STATUS_EFFECT_PERIODIC_ICON(icon);
			}
			_SET_STATUS_EFFECT_CORE_ICON(0);

			SetTips("负面状态已清除");
		}

		private static unsafe void ClearDrunkState(int ped)
		{
			ulong* drunk = GetGlobalPtr(DrunkGlobal);
			if (drunk != null)
			{
				// Same field clears as long_update func_385(true).
				drunk[DrunkStage] = 0;
				*(float*)&drunk[DrunkPassOut] = 0.0f;
				*(float*)&drunk[DrunkLevel] = 0.0f;
				*(float*)&drunk[DrunkFxStrength] = 0.0f;
				*(float*)&drunk[DrunkFxTarget] = 0.0f;
				*(float*)&drunk[DrunkFxPotency] = 0.0f;
				*(float*)&drunk[DrunkFxPrev] = 0.0f;
				drunk[DrunkFxFlag] = 0;
				drunk[DrunkSoberFlag] = 1;
			}

			_0x3C4AE8506638C7E2((uint)PlayerId, 1);
			_0x8F44EBB3BA8F6D44((uint)PlayerId, 0);
			_SET_PED_MOTIVATION(ped, 10, 0.0f, 0);
			SET_PED_IS_DRUNK(ped, false);
			_SET_PED_DRUNKNESS(ped, false, 0.0f);
			_CLEAR_PED_DESIRED_LOCO_MOTION_TYPE(ped);

			foreach (string fx in DrunkPostFx)
			{
				if (ANIMPOSTFX_IS_RUNNING(fx))
				{
					ANIMPOSTFX_STOP(fx);
				}
				_ANIMPOSTFX_CLEAR_EFFECT(fx);
			}
			// Force stop even if IS_RUNNING lied / strength-only.
			ANIMPOSTFX_STOP("PlayerDrunk01");
			CLEAR_TIMECYCLE_MODIFIER();
			SET_TRANSITION_OUT_OF_TIMECYCLE_MODIFIER(0.0f);

			_STOP_GAMEPLAY_CAM_SHAKING_WITH_NAME("DRUNK_SHAKE", true);
			_STOP_GAMEPLAY_CAM_SHAKING_WITH_NAME("POV_DRUNK_SHAKE", true);
			_STOP_GAMEPLAY_CAM_SHAKING_WITH_NAME("POV_AIM_DRUNK_SHAKE", true);
			if (IS_GAMEPLAY_CAM_SHAKING())
			{
				STOP_GAMEPLAY_CAM_SHAKING(false);
			}
		}
	}
}
