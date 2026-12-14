using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player;

/// <summary>
/// Everyone ignores the player, and New Austin / Guarma invisible sniper is disabled.
/// </summary>
[Update]
internal sealed partial class EveryoneIgnored
{
	private const int LawData = 1934266;
	/// <summary>medium_update skips the New Austin sniper when this is non-zero.</summary>
	private const int LawSniperDisable = 56;

	[Off]
	private void Deactivate()
	{
		SET_EVERYONE_IGNORE_PLAYER(PlayerId, false);
		SetLawSniperDisabled(false);
	}

	[Pending]
	private void Tick()
	{
		SET_EVERYONE_IGNORE_PLAYER(PlayerId, true);
		SetLawSniperDisabled(true);
	}

	private static unsafe void SetLawSniperDisabled(bool disabled)
	{
		ulong* law = GetGlobalPtr(LawData);
		if (law != null)
		{
			law[LawSniperDisable] = disabled ? 1UL : 0UL;
		}
	}
}
