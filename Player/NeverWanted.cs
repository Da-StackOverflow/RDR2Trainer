using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class NeverWanted : UpdateableItem
	{
		public NeverWanted(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_WANTED_LEVEL_MULTIPLIER(1.0f);
		}

		protected override void OnUpdate()
		{
			_SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
			SET_BOUNTY(PlayerID, 0);
			SET_WANTED_SCORE(PlayerID, 0);
			SET_WANTED_LEVEL_MULTIPLIER(0.0f);
		}
	}
}
