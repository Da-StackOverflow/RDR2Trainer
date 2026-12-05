using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class UnlimStamina : UpdateableItem
	{
		public UnlimStamina(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			RESTORE_PLAYER_STAMINA(PlayerId, 100.0f);
		}
	}
}
