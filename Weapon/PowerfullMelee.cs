using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Update]
internal sealed partial class PowerfullMelee
{
	[Off]
	private void Deactivate()
	{
		SET_PLAYER_MELEE_WEAPON_DAMAGE_MODIFIER(PlayerId, 1.0f);
	}

	[Pending]
	private void Tick()
	{
		SET_PLAYER_MELEE_WEAPON_DAMAGE_MODIFIER(PlayerId, 100.0f);
	}
}
