using ScriptUI;
using static ScriptUI.Functions;

namespace Weather
{
	internal sealed partial class ChangeWeather : TriggerItem
	{
		private readonly ItemInfo _weatherInfo;
		public ChangeWeather(ItemInfo weatherInfo) : base(weatherInfo.Name)
		{
			_weatherInfo = weatherInfo;
		}

		protected override void OnExecute()
		{
			CLEAR_OVERRIDE_WEATHER();
			var weather = GET_HASH_KEY(_weatherInfo.HashKey);
			SET_WEATHER_TYPE(weather, true, true, false, 0.0f, false);
			CLEAR_WEATHER_TYPE_PERSIST();
		}
	}
}
