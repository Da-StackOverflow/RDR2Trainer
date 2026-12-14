using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Update]
internal sealed partial class PowerfullGuns
{
	[Off]
	private void Deactivate()
	{
		SET_PLAYER_WEAPON_DAMAGE_MODIFIER(PlayerId, 1.0f);
	}

	[Pending]
	private void Tick()
	{
		SET_PLAYER_WEAPON_DAMAGE_MODIFIER(PlayerId, 100.0f);
	}
}
