using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class Noiseless
{
	[Off]
	private void Deactivate()
	{
		SET_PLAYER_NOISE_MULTIPLIER(PlayerId, 1.0f);
		SET_PLAYER_SNEAKING_NOISE_MULTIPLIER(PlayerId, 1.0f);
	}

	[Pending]
	private void Tick()
	{
		SET_PLAYER_NOISE_MULTIPLIER(PlayerId, 0.0f);
		SET_PLAYER_SNEAKING_NOISE_MULTIPLIER(PlayerId, 0.0f);
	}
}
