using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class EveryoneIgnored : UpdateableItem
	{
		public EveryoneIgnored(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerId, false);
		}

		protected override void OnUpdate()
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerId, true);
		}
	}
}
