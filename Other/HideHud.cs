using ScriptUI;
using static ScriptUI.Functions;

namespace Other
{
	internal sealed partial class HideHud : UpdateableItem
	{
		public HideHud(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			HIDE_HUD_AND_RADAR_THIS_FRAME();
		}
	}
}
