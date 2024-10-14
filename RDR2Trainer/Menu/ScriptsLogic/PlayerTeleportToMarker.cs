using static RDR2Trainer.Function;

namespace RDR2Trainer.Menu.ScriptsLogic
{
	internal class PlayerTeleportToMarker(string caption) : TriggerItem(caption)
	{
		private static readonly float[] groundCheckHeight;

		static PlayerTeleportToMarker()
		{
			groundCheckHeight = new float[100];
			for (int i = 0; i < 100; i++)
			{
				groundCheckHeight[i] = i * 25.0f;
			}
		}

		public unsafe override void OnExecute()
		{
			if (!IS_WAYPOINT_ACTIVE())
			{
				SetTips("地图没有标记点!");
				return;
			}

			Vector3 coords = GET_WAYPOINT_COORDS();

			int e = PlayerPed;
			if (IS_PED_ON_MOUNT(e))
			{
				e = GET_MOUNT(e);
			}
			else if (IS_PED_IN_ANY_VEHICLE(e, false))
			{
				e = GET_VEHICLE_PED_IS_USING(e);
			}

			if (!GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, 100.0f, &coords.Z, false))
			{

				foreach (float height in groundCheckHeight)
				{
					SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, height, false, false, true);
					WaitAndDraw(100);
					if (GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, height, &coords.Z, false))
					{
						SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, coords.Z + 1.0f, false, false, true);
						WaitAndDraw(100);
						SET_ENTITY_COORDS(e, coords.X, coords.Y, coords.Z + 0.5f, false, false, true, false);
						return;
					}
				}
			}
		}
	}
}
