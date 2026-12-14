using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class FastHeal
{
	[Off]
	private void Deactivate()
	{
		SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerId, 1.0f);
	}

	[Pending]
	private void Tick()
	{
		SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerId, 1000.0f);
	}
}
