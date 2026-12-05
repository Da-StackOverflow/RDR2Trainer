using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class ClearWanted : TriggerItem
	{
		private readonly bool _clearBounty;
		private readonly bool _clearBountyHunterPursuit;
		public ClearWanted(string title, bool clearBounty = true, bool clearBountyHunterPursuit = true) : base(title)
		{
			_clearBounty = clearBounty;
			_clearBountyHunterPursuit = clearBountyHunterPursuit;
		}

		protected override void OnExecute()
		{
			if (_clearBounty)
			{
				CLEAR_BOUNTY(PlayerId);
			}

			if (_clearBountyHunterPursuit)
			{
				_SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
				CLEAR_WANTED_SCORE(PlayerId);
			}
		}
	}
}
