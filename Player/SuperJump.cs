using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class SuperJump
{
	[Pending]
	private void Tick()
	{
		SET_SUPER_JUMP_THIS_FRAME(PlayerId);
	}
}
