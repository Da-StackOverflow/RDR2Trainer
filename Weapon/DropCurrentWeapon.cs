using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon
{
	internal sealed partial class DropCurrentWeapon : TriggerItem
	{
		public DropCurrentWeapon(string title) : base(title)
		{
		}

		protected override unsafe void OnExecute()
		{
			uint unarmed = GET_HASH_KEY("WEAPON_UNARMED");
			uint cur = 0;
			if (GET_CURRENT_PED_WEAPON(PlayerPed, &cur, false, 0, false) && IS_WEAPON_VALID(cur) && cur != unarmed)
			{
				SET_PED_DROPS_INVENTORY_WEAPON(PlayerPed, cur, 0.0f, 0.0f, 0.0f, 1);
			}
		}
	}
}
