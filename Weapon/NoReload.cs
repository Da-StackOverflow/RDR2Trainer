using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon
{
	internal sealed class NoReload : UpdateableItem
	{
		public NoReload(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			_SET_PED_INFINITE_AMMO_CLIP(PlayerPed, true);
		}

		protected override void OnInactive()
		{
			_SET_PED_INFINITE_AMMO_CLIP(PlayerPed, false);
		}

		protected override unsafe void OnUpdate()
		{
			_SET_PED_INFINITE_AMMO_CLIP(PlayerPed, true);

			uint cur = 0;
			if (!GET_CURRENT_PED_WEAPON(PlayerPed, &cur, true, 0, false) || !IS_WEAPON_VALID(cur) || !IS_WEAPON_A_GUN(cur))
			{
				return;
			}

			int maxAmmo = 0;
			if (GET_MAX_AMMO(PlayerPed, &maxAmmo, cur) && maxAmmo > 0)
			{
				SET_PED_AMMO(PlayerPed, cur, maxAmmo);
			}

			int maxClip = GET_MAX_AMMO_IN_CLIP(PlayerPed, cur, true);
			if (maxClip > 0)
			{
				SET_AMMO_IN_CLIP(PlayerPed, cur, maxClip);
			}

			_REFILL_AMMO_IN_CURRENT_PED_WEAPON(PlayerPed);
		}
	}
}
