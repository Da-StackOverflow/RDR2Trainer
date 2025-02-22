using ScriptUI;
using static ScriptUI.Functions;

namespace Time
{
	internal sealed partial class TimeModify : TriggerItem
	{
		private readonly int _hour;
		public TimeModify(string title, int hour) : base(title)
		{
			_hour = hour;
		}

		protected override void OnExecute()
		{
			ADD_TO_CLOCK_TIME(_hour, 0, 0);
		}
	}
}
