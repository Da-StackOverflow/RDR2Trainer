using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class BulletTime : SwitchItem
	{
		public BulletTime(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			_SET_SPECIAL_ABILITY_TYPE(PlayerID, SPECIAL_ABILITY.NONE);
			_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID, 0);
		}

		protected override void OnInactive()
		{
			_SET_SPECIAL_ABILITY_TYPE(PlayerID, SPECIAL_ABILITY.BULLET_TIME);
			_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID, 100);
		}
	}
}
