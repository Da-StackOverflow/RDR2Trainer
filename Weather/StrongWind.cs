using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Switch]
internal sealed partial class StrongWind
{
	[On]
	private void Activate()
	{
		SET_WIND_SPEED(50.0f);
		SET_WIND_DIRECTION(GET_ENTITY_HEADING(PlayerPed));
	}

	[Off]
	private void Deactivate()
	{
		SET_WIND_SPEED(0.0f);
	}
}
