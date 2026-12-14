using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Trigger]
internal sealed partial class TimeModify
{
	[Arg]
	private readonly int _hour;

	[On]
	private void Execute()
	{
		ADD_TO_CLOCK_TIME(_hour, 0, 0);
	}
}
