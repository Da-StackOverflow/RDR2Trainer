using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class UnlimAbility
{
	[Pending]
	private void Tick()
	{
		_SPECIAL_ABILITY_START_RESTORE(PlayerId, -1, false);
	}
}
