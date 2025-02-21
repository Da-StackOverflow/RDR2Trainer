using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class EveryoneIgnored : SwitchItem
	{
		public EveryoneIgnored(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerID, false);
		}

		protected override void OnInactive()
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerID, true);
		}
	}
}
