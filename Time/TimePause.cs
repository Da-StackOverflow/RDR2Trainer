using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Switch]
internal sealed partial class TimePause
{
	[On]
	private void Activate()
	{
		PAUSE_CLOCK(true, 0);
	}

	[Off]
	private void Deactivate()
	{
		PAUSE_CLOCK(false, 0);
	}
}
