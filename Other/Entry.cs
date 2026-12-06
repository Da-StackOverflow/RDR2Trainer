using System.Linq;
using ScriptUI;

namespace Other
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Other Init");
			_controller.MainMenu.AddItem(new SubMenu("其他系统", GetOrCreateOtherMenu));
			_controller.MainMenu.AddItem(new SubMenu("生成草药", GetOrCreateHerbSpawnerMenu));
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

		private Menu GetOrCreateHerbSpawnerMenu()
		{
			if (!_controller.TryGetMenu("生成草药", out Menu menu))
			{
				menu = new Menu("生成草药");
				menu.AddItem(new SpawnHerbRandom("随机生成草药"));
				menu.AddItem(new SubMenu("草药/花卉", () => GetOrCreateHerbCategoryMenu("草药/花卉", HerbCategory.Herb)));
				menu.AddItem(new SubMenu("浆果", () => GetOrCreateHerbCategoryMenu("浆果", HerbCategory.Berry)));
				menu.AddItem(new SubMenu("蘑菇", () => GetOrCreateHerbCategoryMenu("蘑菇", HerbCategory.Mushroom)));
				menu.AddItem(new SubMenu("兰花", () => GetOrCreateHerbCategoryMenu("兰花", HerbCategory.Orchid)));
				menu.AddItem(new SubMenu("蛋类", () => GetOrCreateHerbCategoryMenu("蛋类", HerbCategory.Egg)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateHerbCategoryMenu(string title, HerbCategory category)
		{
			if (!_controller.TryGetMenu(title, out Menu menu))
			{
				menu = new Menu(title);
				menu.AddItem(new SpawnHerbRandom($"随机生成{title}", category));
				foreach (var herb in HerbResources.Herbs.Where(h => h.Category == category).OrderBy(h => h.Name))
				{
					menu.AddItem(new SpawnHerb(herb));
				}
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
