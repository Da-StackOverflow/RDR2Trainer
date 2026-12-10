using ScriptUI;
using static Weapon.WeaponResources;

namespace Weapon
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Weapon Init");
			_controller.MainMenu.AddItem(new SubMenu("武器系统", GetOrCreateWeaponMenu));
			Log.Info("Weapon Init Finish");
		}

		private Menu GetOrCreateGetWeaponMenu()
		{
			if (!_controller.TryGetMenu("获得武器", out Menu menu))
			{
				menu = new Menu("获得武器");
				foreach (var info in WeaponInfos)
				{
					menu.AddItem(new GetWeapon(info.Name, info));
				}
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateWeaponMenu()
		{
			if (!_controller.TryGetMenu("武器系统", out Menu menu))
			{
				menu = new Menu("武器系统");
				menu.AddItem(new SubMenu("获得武器", GetOrCreateGetWeaponMenu));
				menu.AddItem(new DropCurrentWeapon("丢弃当前武器"));
				menu.AddItem(new FillAmmo("加满弹药"));
				menu.AddItem(new CleanWeapons("擦拭武器耐久"));
				menu.AddItem(new PowerfullGuns("武器伤害大幅提高"));
				menu.AddItem(new PowerfullMelee("近战武器伤害增加"));
				menu.AddItem(new NoReload("不用装子弹"));
				menu.AddItem(new AutoCock("开火后自动上膛"));
				menu.AddItem(new TransportGuns("马上机枪", true, true));
				menu.AddItem(new TransportGuns("马上火炮", true, false));
				menu.AddItem(new TransportGuns("载具机枪", false, true));
				menu.AddItem(new TransportGuns("载具火炮", false, false));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
