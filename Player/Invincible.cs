using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class Invincible : UpdateableItem
	{
		public Invincible(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_PLAYER_INVINCIBLE(PlayerId, false);
		}

		protected override void OnUpdate()
		{
			SET_PLAYER_INVINCIBLE(PlayerId, true);
		}
	}
}
