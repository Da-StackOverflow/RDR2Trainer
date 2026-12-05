using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class FastHeal : UpdateableItem
	{
		public FastHeal(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerId, 1.0f);
		}

		protected override void OnUpdate()
		{
			SET_PLAYER_HEALTH_RECHARGE_MULTIPLIER(PlayerId, 1000.0f);
		}
	}
}
