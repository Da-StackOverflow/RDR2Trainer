using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class FastHeal : SwitchItem
	{
		public FastHeal(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerID, 1.0f);
		}

		protected override void OnInactive()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerID, 1000.0f);
		}
	}
}
