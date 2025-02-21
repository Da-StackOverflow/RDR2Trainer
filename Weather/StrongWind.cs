using ScriptUI;
using static ScriptUI.Functions;

namespace Weather
{
	internal sealed partial class StrongWind : SwitchItem
	{
		public StrongWind(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			SET_WIND_SPEED(50.0f);
			SET_WIND_DIRECTION(GET_ENTITY_HEADING(PlayerPed));
		}

		protected override void OnInactive()
		{
			SET_WIND_SPEED(0.0f);
		}
	}
}
