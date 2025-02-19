using ScriptUI;

namespace Player
{
	public sealed partial class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Player Init");
			_controller.MainMenu.AddItem(new SubMenu("玩家系统", GetOrCreatePlayerMenu));
			Log.Info("Player Init Finish");
		}

		private Menu GetOrCreatePlayerMenu()
		{
			if(!_controller.TryGetMenu("玩家系统", out Menu menu))
			{
				menu = new Menu("玩家系统");
				menu.AddItem(new AddCash("增加金钱$100", 100 * 100));
				menu.AddItem(new AddCash("增加金钱$10000", 10000 * 100));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
