using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Trigger]
internal sealed partial class GetWeapon
{
	[Arg]
	private readonly ItemInfo _info;

	[On]
	private void Execute()
	{
		var hash = GET_HASH_KEY(_info.HashKey);
		GIVE_DELAYED_WEAPON_TO_PED(PlayerPed, hash, 100, true, 0x2cd419dc);
		SET_PED_AMMO(PlayerPed, hash, 100);
		SET_CURRENT_PED_WEAPON(PlayerPed, hash, true, WeaponAttachPoint.FirstHand, false, false);
	}
}
