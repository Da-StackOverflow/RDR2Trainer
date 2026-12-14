using ScriptUI;
using System.Collections.Generic;
using static Weather.WeatherResources;

namespace Weather;

public sealed class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Weather Init");
		_controller.MainMenu.AddItem(new SubMenu("天气系统", GetOrCreateWeatherMenu));
		Log.Info("Weather Init Finish");
	}

	private List<ExecuteItem> GetOrCreateWeatherMenu()
	{
		var items = new List<ExecuteItem>(WeatherInfos.Length + 2)
		{
			new WeatherFreeze("保持当前天气"),
			new StrongWind("强风天气"),
		};
		foreach (var weather in WeatherInfos)
		{
			items.Add(new ChangeWeather(weather.Name, weather));
		}
		return items;
	}
}
