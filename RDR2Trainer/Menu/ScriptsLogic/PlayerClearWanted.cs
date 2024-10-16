using static RDR2Trainer.Function;

namespace RDR2Trainer.Menu.ScriptsLogic
{
	internal class PlayerClearWanted(string caption, bool ClearBounty = true, bool ClearBountyHunterPursuit = true) : TriggerItem(caption)
	{
		private readonly bool clearBounty = ClearBounty;
		private readonly bool clearBountyHunterPursuit = ClearBountyHunterPursuit;
		public override void OnExecute()
		{
			if (clearBounty)
			{
				CLEAR_BOUNTY(PlayerID);
			}

			if (clearBountyHunterPursuit)
			{
				SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
				CLEAR_WANTED_SCORE(PlayerID);
			}
			SetTips($"Player has to be in pursuit\n\nhead price: {GET_BOUNTY(PlayerID) / 100}\nwanted intensity: {GET_WANTED_SCORE(PlayerID)}");
		}
	}
}
