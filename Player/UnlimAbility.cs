using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class UnlimAbility : UpdateableItem
	{
		public UnlimAbility(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			_SPECIAL_ABILITY_START_RESTORE(PlayerID, -1, false);
		}
	}
}
