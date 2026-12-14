using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class UnlimStamina
{
	[Pending]
	private void Tick()
	{
		RESTORE_PLAYER_STAMINA(PlayerId, 100.0f);
	}
}
