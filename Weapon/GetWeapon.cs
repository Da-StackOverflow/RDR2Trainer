using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon
{
	internal sealed partial class GetWeapon : TriggerItem
	{
		private readonly ItemInfo _info;

		public GetWeapon(string caption, ItemInfo model) : base(caption)
		{
			_info = model;
		}

		protected override void OnExecute()
		{
			var hash = GET_HASH_KEY(_info.HashKey);
			GIVE_DELAYED_WEAPON_TO_PED(PlayerPed, hash, 100, true, 0x2cd419dc);
			SET_PED_AMMO(PlayerPed, hash, 100);
			SET_CURRENT_PED_WEAPON(PlayerPed, hash, true, WeaponAttachPoint.FirstHand, false, false);
		}
	}
}
