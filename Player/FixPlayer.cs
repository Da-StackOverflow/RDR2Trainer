using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class FixPlayer : UpdateableItem
	{
		public FixPlayer(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerID, 1000.0f);
		}

		protected override void OnInactive()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerID, 1.0f);
		}
	}
}
