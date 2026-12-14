using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal partial class GetPlayerCoordinate
{
	[On]
	private void Execute()
	{
		var e = PlayerPed;
		if (IS_PED_ON_MOUNT(e))
		{
			e = GET_MOUNT(e);
		}
		else if (IS_PED_IN_ANY_VEHICLE(e, false))
		{
			e = GET_VEHICLE_PED_IS_USING(e);
		}

		var vec = GET_ENTITY_COORDS(e, true, true);
		SetTips($"当前坐标: {vec}", 10000);
		Log.Info(vec.ToTeleportString());
	}
}
