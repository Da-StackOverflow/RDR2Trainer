using ScriptUI;
using static Weather.WeatherResources;

namespace Weather
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Weather Init");
			_controller.MainMenu.AddItem(new SubMenu("天气系统", GetOrCreateWeatherMenu));
			Log.Info("Weather Init Finish");
		}

		private Menu GetOrCreateWeatherMenu()
		{
			if (!_controller.TryGetMenu("天气系统", out Menu menu))
			{
				menu = new Menu("天气系统");
				menu.AddItem(new WeatherFreeze("保持当前天气"));
				menu.AddItem(new StrongWind("强风天气"));
				foreach (var weather in WeatherInfos)
				{
					menu.AddItem(new ChangeWeather(weather));
				}
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
