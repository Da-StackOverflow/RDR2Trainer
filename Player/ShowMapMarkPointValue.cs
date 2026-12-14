using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class ShowMapMarkPointValue
{
	[On]
	private void Execute()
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
		Log.Info(coords.ToTeleportString());
	}
}
