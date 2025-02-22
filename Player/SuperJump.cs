using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class SuperJump : UpdateableItem
	{
		public SuperJump(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			SET_SUPER_JUMP_THIS_FRAME(PlayerID);
		}
	}
}
