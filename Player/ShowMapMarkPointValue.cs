using ScriptUI;
using static ScriptUI.Functions;
using static Player.PlayerResources;

namespace Player
{
	internal sealed class ShowMapMarkPointValue : TriggerItem
	{
		public ShowMapMarkPointValue(string title) : base(title)
		{
		}

		protected override unsafe void OnExecute()
		{
			if (!IS_WAYPOINT_ACTIVE())
			{
				SetTips("地图没有标记点!");
				return;
			}

			Vector3 coords = _GET_WAYPOINT_COORDS();

			int e = PlayerPed;
			if (IS_PED_ON_MOUNT(e))
			{
				e = GET_MOUNT(e);
			}
			else if (IS_PED_IN_ANY_VEHICLE(e, false))
			{
				e = GET_VEHICLE_PED_IS_USING(e);
			}

			Vector3 preCoords = GET_ENTITY_COORDS(e, true, true);
			bool groundFound = false;

			foreach (float height in GroundCheckHeight)
			{
				SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, height, false, false, true);
				Wait(100);
				if (GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, height, &coords.Z, false))
				{
					groundFound = true;
					break;
				}
			}

			if (!groundFound)
			{
				coords.Z = 1000.0f;
			}

			SetTips(coords.ToString(), 10000);
			SET_ENTITY_COORDS_NO_OFFSET(e, preCoords.X, preCoords.Y, preCoords.Z, false, false, true);
		}
	}
}
