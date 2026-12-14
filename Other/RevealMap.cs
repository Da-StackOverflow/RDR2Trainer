using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Trigger]
internal sealed partial class RevealMap
{
	[On]
	private void Execute()
	{
		SET_MINIMAP_HIDE_FOW(true);
		_REVEAL_MINIMAP_FOW(0);
	}
}
