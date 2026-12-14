using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Switch]
internal sealed partial class WeatherFreeze
{
	[On]
	private void Activate()
	{
		_SET_WEATHER_TYPE_FROZEN(true);
	}

	[Off]
	private void Deactivate()
	{
		_SET_WEATHER_TYPE_FROZEN(false);
	}
}
