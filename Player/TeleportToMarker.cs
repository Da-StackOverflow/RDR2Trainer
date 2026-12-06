using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class TeleportToMarker : TriggerItem
	{
		public TeleportToMarker(string title) : base(title)
		{
		}

		protected override void OnExecute()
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

			if (!TeleportGround.TryTeleport(e, coords.X, coords.Y))
			{
				SetTips("无法确定地面高度，已取消传送");
				return;
			}

			Wait(0);
			SetTips("成功传送");
		}
	}
}
