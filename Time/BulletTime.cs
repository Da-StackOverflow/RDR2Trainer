using ScriptUI;
using static ScriptUI.Functions;

namespace Time
{
	internal sealed class BulletTime : UpdateableItem
	{
		public BulletTime(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			_SET_SPECIAL_ABILITY_TYPE(PlayerId, SPECIAL_ABILITY.NONE);
			_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerId, 0);
		}

		protected override void OnUpdate()
		{
			_SET_SPECIAL_ABILITY_TYPE(PlayerId, SPECIAL_ABILITY.BULLET_TIME);
			_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerId, 100);
		}
	}
}
