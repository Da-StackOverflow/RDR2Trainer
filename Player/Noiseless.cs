using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class Noiseless : UpdateableItem
	{
		public Noiseless(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_PLAYER_NOISE_MULTIPLIER(PlayerId, 1.0f);
			SET_PLAYER_SNEAKING_NOISE_MULTIPLIER(PlayerId, 1.0f);
		}

		protected override void OnUpdate()
		{
			SET_PLAYER_NOISE_MULTIPLIER(PlayerId, 0.0f);
			SET_PLAYER_SNEAKING_NOISE_MULTIPLIER(PlayerId, 0.0f);
		}
	}
}
