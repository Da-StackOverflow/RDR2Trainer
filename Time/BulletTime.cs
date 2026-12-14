using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class BulletTime
{
	[Off]
	private void Deactivate()
	{
		_SET_SPECIAL_ABILITY_TYPE(PlayerId, SPECIAL_ABILITY.NONE);
		_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerId, 0);
	}

	[Pending]
	private void Tick()
	{
		_SET_SPECIAL_ABILITY_TYPE(PlayerId, SPECIAL_ABILITY.BULLET_TIME);
		_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerId, 100);
	}
}
