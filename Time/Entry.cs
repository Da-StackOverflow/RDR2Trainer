using ScriptUI;

namespace Time
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Time Init");
			_controller.MainMenu.AddItem(new SubMenu("时间系统", GetOrCreateTimeMenu));
			Log.Info("Time Init Finish");
		}

		private Menu GetOrCreateTimeMenu()
		{
			if (!_controller.TryGetMenu("时间系统", out Menu menu))
			{
				menu = new Menu("时间系统");
				menu.AddItem(new BulletTime("子弹时间"));
				menu.AddItem(new TimeModify("前进一小时", 1));
				menu.AddItem(new TimeModify("后退一小时", -1));
				menu.AddItem(new TimePause("时间暂停"));
				menu.AddItem(new TimeRealistic("游戏时间按现实速度流逝"));
				menu.AddItem(new TimeSystemSynced("同步为电脑时间"));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
