using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Trigger]
internal sealed partial class ChangeWeather
{
    [Arg]
    private readonly ItemInfo _weatherInfo;

    [On]
    private void Execute()
    {
        CLEAR_OVERRIDE_WEATHER();
        var weather = GET_HASH_KEY(_weatherInfo.HashKey);
        SET_WEATHER_TYPE(weather, true, true, false, 0.0f, false);
        CLEAR_WEATHER_TYPE_PERSIST();
    }
}
