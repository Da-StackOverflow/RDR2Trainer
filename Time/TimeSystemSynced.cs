using ScriptUI;
using System;
using static ScriptUI.Functions;

namespace Time
{
	internal sealed partial class TimeSystemSynced : UpdateableItem
	{
		public TimeSystemSynced(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			var now = DateTime.Now;
			SET_CLOCK_TIME(now.Hour, now.Minute, now.Second);
		}
	}
}
