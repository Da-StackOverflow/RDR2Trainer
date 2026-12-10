using ScriptUI;

namespace Other
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Other Init");
			_controller.MainMenu.AddItem(new SubMenu("其他系统", GetOrCreateOtherMenu));
			Log.Info("Other Init Finish");
		}

		private Menu GetOrCreateOtherMenu()
		{
			if (!_controller.TryGetMenu("其他系统", out Menu menu))
			{
				menu = new Menu("其他系统");
				menu.AddItem(new RevealMap("地图全部可见"));
				menu.AddItem(new UnlockAllRecipes("解锁所有配方"));
				menu.AddItem(new UnlockHerbMeatRecipes("解锁草药配方"));
				menu.AddItem(new HideHud("隐藏界面和雷达"));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
