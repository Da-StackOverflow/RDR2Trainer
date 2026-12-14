using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class AddCash
{
	[Arg]
	private readonly int _value;

	[On]
	private void Execute()
	{
		_MONEY_INCREMENT_CASH_BALANCE(_value, 0x2cd419dc);
	}
}
