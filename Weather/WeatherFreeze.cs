using ScriptUI;
using static ScriptUI.Functions;

namespace Weather
{
	internal sealed partial class WeatherFreeze : SwitchItem
	{
		public WeatherFreeze(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			_SET_WEATHER_TYPE_FROZEN(true);
		}

		protected override void OnInactive()
		{
			_SET_WEATHER_TYPE_FROZEN(false);
		}
	}
}
