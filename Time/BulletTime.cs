using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class BulletTime
{
	private const float SlowScale = 0.2f;

	[On]
	private void Activate()
	{
		GlobalValue.SetBoolValue("Time.BulletTime", true);
		ApplyBulletTime();
		SetTips("子弹时间已开启");
	}

	[Off]
	private void Deactivate()
	{
		int player = PlayerId;
		GlobalValue.DeleteBoolValue("Time.BulletTime");
		_0x570A13A4CA2799BB(player, false);
		_0x3ACAC8832E77BC93(player, false);
		_SET_SPECIAL_ABILITY_DISABLE_TIMER(player, 0);
		_SET_SPECIAL_ABILITY_DURATION_COST(player, 1.0f);
		_SET_SPECIAL_ABILITY_TYPE(player, SPECIAL_ABILITY.DEADEYE);
		float scale = GlobalValue.GetFloatValue("Time.SlowGame", 1.0f);
		SET_TIME_SCALE(scale);
		SetTips("子弹时间已关闭");
	}

	[Pending]
	private void Tick()
	{
		ApplyBulletTime();
	}

	private void ApplyBulletTime()
	{
		int player = PlayerId;
		_SPECIAL_ABILITY_SET_DISABLED(player, false);
		_SET_SPECIAL_ABILITY_TYPE(player, SPECIAL_ABILITY.DEADEYE);
		_SPECIAL_ABILITY_RESTORE_BY_AMOUNT(player, 100.0f, 0, 0, 1);
		_SPECIAL_ABILITY_RESTORE_OUTER_RING(player, 100.0f);
		_SET_SPECIAL_ABILITY_DURATION_COST(player, 0.0f);
		_SET_SPECIAL_ABILITY_ACTIVATION_COST(player, 0.0f, 0);
		_SET_SPECIAL_ABILITY_DISABLE_TIMER(player, 1000.0f);
		_0x570A13A4CA2799BB(player, true);
		_0x3ACAC8832E77BC93(player, true);
		if (!_IS_SPECIAL_ABILITY_ACTIVE(player))
		{
			_SPECIAL_ABILITY_SET_ACTIVATE(player);
		}
		// Dead Eye is locked in the prologue, so always slow the world directly.
		SET_TIME_SCALE(SlowScale);
	}
}
