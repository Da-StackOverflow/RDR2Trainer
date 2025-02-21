using ScriptUI;
using static ScriptUI.Functions;

namespace Other
{
	internal sealed partial class RevealMap : TriggerItem
	{
		public RevealMap(string title) : base(title)
		{
		}

		protected override void OnExecute()
		{
			SET_MINIMAP_HIDE_FOW(true);
			_REVEAL_MINIMAP_FOW(0);
		}
	}
}
