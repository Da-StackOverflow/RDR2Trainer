using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class AddCash : TriggerItem
	{
		private readonly int _value;

		public AddCash(string caption, int value) : base(caption)
		{
			_value = value;
		}
		protected override void OnExecute()
		{
			_MONEY_INCREMENT_CASH_BALANCE(_value, 0x2cd419dc);
		}
	}
}
