using ScriptUI;

namespace Weapon
{
	public sealed partial class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Weapon Init");
			_controller.MainMenu.AddItem(new SubMenu("武器系统", GetOrCreateWeaponMenu));
			Log.Info("Weapon Init Finish");
		}

		private Menu GetOrCreateWeaponMenu()
		{
			if(!_controller.TryGetMenu("武器系统", out Menu menu))
			{
				menu = new Menu("武器系统");
				menu.AddItem(new GetWeapon("获取武器", new ItemInfo("", "")));
			}
			return menu;
		}
	}
}
