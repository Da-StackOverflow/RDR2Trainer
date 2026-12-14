using ScriptUI;
using System;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class TimeSystemSynced
{
	[Pending]
	private void Tick()
	{
		var now = DateTime.Now;
		SET_CLOCK_TIME(now.Hour, now.Minute, now.Second);
	}
}
