using ScriptUI;
using System;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class TimeRealistic
{
	private int _seconds = 0;

	[On]
	private void Activate()
	{
		var now = DateTime.Now;
		var h = (GET_CLOCK_HOURS() - now.Hour) * 3600;
		var m = (GET_CLOCK_MINUTES() - now.Minute) * 60;
		var s = GET_CLOCK_SECONDS() - now.Second;
		_seconds = h + m + s;
	}

	[Pending]
	private void Tick()
	{
		var now = DateTime.Now;
		var time = now.AddSeconds(_seconds);
		SET_CLOCK_TIME(time.Hour, time.Minute, time.Second);
	}
}
