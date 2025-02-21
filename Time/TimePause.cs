using ScriptUI;
using static ScriptUI.Functions;

namespace Time
{
	internal sealed partial class TimePause : SwitchItem
	{
		public TimePause(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			PAUSE_CLOCK(true, 0);
		}

		protected override void OnInactive()
		{
			PAUSE_CLOCK(false, 0);
		}
	}
}
