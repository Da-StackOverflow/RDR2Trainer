using ScriptUI;
using System.Collections.Generic;

namespace Time;

public sealed class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Time Init");
		_controller.MainMenu.AddItem(new SubMenu("时间系统", GetOrCreateTimeMenu));
		Log.Info("Time Init Finish");
	}

	private List<ExecuteItem> GetOrCreateTimeMenu()
	{
		return
		[
			new BulletTime("子弹时间"),
			new SubMenu("放慢游戏速度", GetOrCreateSlowGameMenu),
			new TimeModify("前进一小时", 1),
			new TimeModify("后退一小时", -1),
			new TimePause("时间暂停"),
			new TimeRealistic("游戏时间按现实速度流逝"),
			new TimeSystemSynced("同步为电脑时间"),
		];
	}

	private List<ExecuteItem> GetOrCreateSlowGameMenu()
	{
		return
		[
			new SlowGame("放慢2倍", 0.5f),
			new SlowGame("放慢3倍", 0.3333f),
			new SlowGame("放慢4倍", 0.25f),
			new SlowGame("放慢5倍", 0.2f),
			new SlowGame("放慢10倍", 0.1f),
		];
	}
}
