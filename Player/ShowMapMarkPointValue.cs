using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class ShowMapMarkPointValue : TriggerItem
	{
		public ShowMapMarkPointValue(string title) : base(title)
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
			if (!TeleportGround.TryResolve(coords.X, coords.Y, out coords.Z))
			{
				SetTips("无法确定标记点地面高度");
				return;
			}

			SetTips(coords.ToString(), 10000);
			Log.Info(coords.ToString());
		}
	}
}
