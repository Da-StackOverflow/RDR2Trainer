using System;
using System.Linq;
using ScriptUI;
using static Player.PlayerResources;

namespace Player
{
	public sealed class Entry : AScriptEntry
	{
		private static string SpeciesSortKey(PedInfo info)
		{
			var key = info.HashKey;
			if (key.StartsWith("MP_", StringComparison.OrdinalIgnoreCase))
			{
				key = key.Substring(3);
			}
			return key;
		}

		private static IOrderedEnumerable<PedInfo> PedInfosOfType(PedType type) =>
			PedInfos.Where(info => info.Type == type)
				.OrderBy(SpeciesSortKey, StringComparer.OrdinalIgnoreCase)
				.ThenBy(info => info.HashKey, StringComparer.OrdinalIgnoreCase)
				.ThenBy(info => info.OutfitPreset)
				.ThenBy(info => info.Name, StringComparer.OrdinalIgnoreCase);

		protected override void OnInit()
		{
			Log.Info("Player Init");
			_controller.MainMenu.AddItem(new SubMenu("玩家系统", GetOrCreatePlayerMenu));
			_controller.MainMenu.AddItem(new SubMenu("动物系统", GetOrCreateAnimalSpawnerMenu));
			_controller.MainMenu.AddItem(new SubMenu("草药系统", GetOrCreateHerbSpawnerMenu));
			_controller.MainMenu.AddItem(new SubMenu("人物系统", GetOrCreateHumanSpawnerMenu));
			// Eager-create so default-on UpdateableItems (e.g. TerritoryFreedom) tick immediately.
			GetOrCreatePlayerMenu();
			Log.Info("Player Init Finish");
		}

		private Menu GetOrCreatePlayerMenu()
		{
			if (!_controller.TryGetMenu("玩家系统", out Menu menu))
			{
				menu = new Menu("玩家系统");
				menu.AddItem(new SubMenu("传送", GetOrCreatePlayerTeleportMenu));
				menu.AddItem(new SubMenu("改变模型", GetOrCreatePlayerChangeModelMenu));
				menu.AddItem(new KeepPlayerModel("锁定切换后的模型"));
				menu.AddItem(new FastHeal("快速恢复生命值"));
				menu.AddItem(new Invincible("无敌"));
				menu.AddItem(new UnlimStamina("无限体力"));
				menu.AddItem(new UnlimAbility("无限死亡之眼"));
				menu.AddItem(new SuperJump("超级跳"));
				menu.AddItem(new NoClip("穿墙"));
				menu.AddItem(new TerritoryFreedom("领地可快速跑"));
				menu.AddItem(new ClearWanted("清除赏金与通缉"));
				menu.AddItem(new NeverWanted("永远不会被通缉"));
				menu.AddItem(new MaxPlayerStats("增加大量属性经验"));
				menu.AddItem(new MaxHorseBonding("增加大量马匹默契经验"));
				menu.AddItem(new ClearNegativeStatus("清除负面状态"));
				menu.AddItem(new FixPlayer("恢复玩家和坐骑状态"));
				menu.AddItem(new AddCash("增加金钱1块钱", 1 * 100));
				menu.AddItem(new AddCash("增加金钱10块钱", 10 * 100));
				menu.AddItem(new AddCash("增加金钱100块钱", 100 * 100));
				menu.AddItem(new AddCash("增加金钱1000块钱", 1000 * 100));
				menu.AddItem(new AddCash("增加金钱10000块钱", 10000 * 100));
				menu.AddItem(new EveryoneIgnored("所有人忽视自己"));
				menu.AddItem(new Noiseless("行动无声"));
				menu.AddItem(new AddHonor("增加荣誉"));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePlayerTeleportMenu()
		{
			if (!_controller.TryGetMenu("传送", out Menu menu))
			{
				menu = new Menu("传送");
				menu.AddItem(new ShowMapMarkPointValue("显示标记点值"));
				menu.AddItem(new TeleportToMarker("标记点"));
				menu.AddItem(new TeleportCheckpoint("传送到当前任务检查点"));
				menu.AddItem(new Teleport("马掌望台", new Vector3(-90.81644f, -4.823212f, 95f)));
				menu.AddItem(new Teleport("科尔特", new Vector3(-1371.6590f, 2388.5073f, 307.7218f)));
				menu.AddItem(new Teleport("瓦伦丁", new Vector3(-213.152496f, 691.802979f, 112.37100f)));
				menu.AddItem(new Teleport("草莓镇", new Vector3(-1725.22143f, -418.11560f, 153.55740f)));
				menu.AddItem(new Teleport("罗兹", new Vector3(1282.707520f, -1275.7485f, 74.945099f)));
				menu.AddItem(new Teleport("圣丹尼斯", new Vector3(2336.584961f, -1106.2358f, 44.737598f)));
				menu.AddItem(new Teleport("翡翠牧场", new Vector3(1332.332642f, 300.425110f, 86.306297f)));
				menu.AddItem(new Teleport("墨西哥", new Vector3(-5311.2583f, -4612.00f, -10.63389f)));
				menu.AddItem(new Teleport("瓜玛岛", new Vector3(1315.66381f, -6815.48f, 42.377101f)));
				menu.AddItem(new Teleport("安尼斯堡", new Vector3(2898.593994f, 1239.85253f, 44.073299f)));
				menu.AddItem(new Teleport("瓦匹提印第安保留地", new Vector3(538.738525f, 2217.46557f, 240.23280f)));
				menu.AddItem(new Teleport("屠夫溪", new Vector3(2552.203613f, 835.510010f, 81.183098f)));
				menu.AddItem(new Teleport("黑水镇", new Vector3(-798.338379f, -1238.9395f, 43.537899f)));
				menu.AddItem(new Teleport("比彻之愿", new Vector3(-1653.19738f, -1448.8156f, 82.503502f)));
				menu.AddItem(new Teleport("卡利加庄园", new Vector3(1705.509888f, -1386.3237f, 42.884998f)));
				menu.AddItem(new Teleport("布雷斯韦特", new Vector3(1011.190674f, -1661.6768f, 45.918301f)));
				menu.AddItem(new Teleport("范霍恩贸易站", new Vector3(2982.234863f, 445.724915f, 51.491501f)));
				menu.AddItem(new Teleport("康沃尔煤油焦油厂", new Vector3(437.7247920f, 494.582092f, 107.67649f)));
				menu.AddItem(new Teleport("叉角羚牧场", new Vector3(-2616.57714f, 519.256775f, 144.10809f)));
				menu.AddItem(new Teleport("曼萨尼塔贸易站", new Vector3(-1977.98754f, -1545.6749f, 112.87020f)));
				menu.AddItem(new Teleport("拉格拉斯", new Vector3(2111.099121f, -662.25317f, 41.259899f)));
				menu.AddItem(new Teleport("犰狳镇", new Vector3(-3622.65527f, -2586.5795f, -15.36900f)));
				menu.AddItem(new Teleport("风滚草镇", new Vector3(-5382.39453f, -2940.1596f, 1.582700f)));
				menu.AddItem(new Teleport("麦克法兰牧场", new Vector3(-2296.26318f, -2454.4101f, 60.969898f)));
				menu.AddItem(new Teleport("本尼迪克特角", new Vector3(-5269.60400f, -3411.0588f, -23.15930f)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePlayerChangeModelMenu(string title, PedType type)
		{
			if (!_controller.TryGetMenu(title, out Menu menu))
			{
				menu = new Menu(title);
				foreach (var modelInfo in PedInfosOfType(type))
				{
					menu.AddItem(new ChangePlayerModel(modelInfo));
				}
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePlayerChangeModelAnimalMenu()
		{
			if (!_controller.TryGetMenu("变成动物", out Menu menu))
			{
				menu = new Menu("变成动物");
				menu.AddItem(new SubMenu("变成马", () => GetOrCreatePlayerChangeModelMenu("变成马", PedType.Horse)));
				menu.AddItem(new SubMenu("变成狗", () => GetOrCreatePlayerChangeModelMenu("变成狗", PedType.Dog)));
				menu.AddItem(new SubMenu("变成鱼", () => GetOrCreatePlayerChangeModelMenu("变成鱼", PedType.Fish)));
				menu.AddItem(new SubMenu("变成其他", () => GetOrCreatePlayerChangeModelMenu("变成其他", PedType.OtherAnimal)));
				menu.AddItem(new SubMenu("变成传说动物", () => GetOrCreatePlayerChangeModelMenu("变成传说动物", PedType.LegendaryAnimal)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePlayerChangeModelHumanMenu()
		{
			if (!_controller.TryGetMenu("变成人", out Menu menu))
			{
				menu = new Menu("变成人");
				menu.AddItem(new SubMenu("变成剧情人物", () => GetOrCreatePlayerChangeModelMenu("变成剧情人物", PedType.CutscenePerson)));
				menu.AddItem(new SubMenu("变成年轻男性", () => GetOrCreatePlayerChangeModelMenu("变成年轻男性", PedType.YoungMale)));
				menu.AddItem(new SubMenu("变成中年男性", () => GetOrCreatePlayerChangeModelMenu("变成中年男性", PedType.MiddleMale)));
				menu.AddItem(new SubMenu("变成老年男性", () => GetOrCreatePlayerChangeModelMenu("变成老年男性", PedType.OldMale)));
				menu.AddItem(new SubMenu("变成年轻女性", () => GetOrCreatePlayerChangeModelMenu("变成年轻女性", PedType.YoungFemale)));
				menu.AddItem(new SubMenu("变成中年女性", () => GetOrCreatePlayerChangeModelMenu("变成中年女性", PedType.MiddleFemale)));
				menu.AddItem(new SubMenu("变成老年女性", () => GetOrCreatePlayerChangeModelMenu("变成老年女性", PedType.OldFemale)));
				menu.AddItem(new SubMenu("变成其他人", () => GetOrCreatePlayerChangeModelMenu("变成其他人", PedType.Misc)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePlayerChangeModelMenu()
		{
			if (!_controller.TryGetMenu("改变自己模型", out Menu menu))
			{
				menu = new Menu("改变自己模型");
				menu.AddItem(new SubMenu("变成动物", GetOrCreatePlayerChangeModelAnimalMenu));
				menu.AddItem(new SubMenu("变成人", GetOrCreatePlayerChangeModelHumanMenu));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreatePedSpawnerMenu(string title, PedType type)
		{
			if (!_controller.TryGetMenu(title, out Menu menu))
			{
				menu = new Menu(title);
				if (type == PedType.Horse)
				{
					menu.AddItem(new SpawnHorseRandom("随机产生马匹"));
				}
				foreach (var modelInfo in PedInfosOfType(type))
				{
					menu.AddItem(new SpawnPed(modelInfo));
				}
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateAnimalSpawnerMenu()
		{
			if (!_controller.TryGetMenu("生成动物", out Menu menu))
			{
				menu = new Menu("生成动物");
				menu.AddItem(new SpawnAnimalRandom("随机生成动物"));
				menu.AddItem(new SubMenu("生成马", () => GetOrCreatePedSpawnerMenu("生成马", PedType.Horse)));
				menu.AddItem(new SubMenu("生成狗", () => GetOrCreatePedSpawnerMenu("生成狗", PedType.Dog)));
				menu.AddItem(new SubMenu("生成鱼", () => GetOrCreatePedSpawnerMenu("生成鱼", PedType.Fish)));
				menu.AddItem(new SubMenu("生成其他动物", () => GetOrCreatePedSpawnerMenu("生成其他动物", PedType.OtherAnimal)));
				menu.AddItem(new SubMenu("生成传说动物", () => GetOrCreatePedSpawnerMenu("生成传说动物", PedType.LegendaryAnimal)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateHerbSpawnerMenu()
		{
			if (!_controller.TryGetMenu("草药系统", out Menu menu))
			{
				menu = new Menu("草药系统");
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

		private Menu GetOrCreateHumanSpawnerMenu()
		{
			if (!_controller.TryGetMenu("生成人物", out Menu menu))
			{
				menu = new Menu("生成人物");
				menu.AddItem(new SpawnPedRandom("随机生成人物"));
				menu.AddItem(new SubMenu("生成剧情人物", () => GetOrCreatePedSpawnerMenu("生成剧情人物", PedType.CutscenePerson)));
				menu.AddItem(new SubMenu("生成年轻男性", () => GetOrCreatePedSpawnerMenu("生成年轻男性", PedType.YoungMale)));
				menu.AddItem(new SubMenu("生成中年男性", () => GetOrCreatePedSpawnerMenu("生成中年男性", PedType.MiddleMale)));
				menu.AddItem(new SubMenu("生成老年男性", () => GetOrCreatePedSpawnerMenu("生成老年男性", PedType.OldMale)));
				menu.AddItem(new SubMenu("生成年轻女性", () => GetOrCreatePedSpawnerMenu("生成年轻女性", PedType.YoungFemale)));
				menu.AddItem(new SubMenu("生成中年女性", () => GetOrCreatePedSpawnerMenu("生成中年女性", PedType.MiddleFemale)));
				menu.AddItem(new SubMenu("生成老年女性", () => GetOrCreatePedSpawnerMenu("生成老年女性", PedType.OldFemale)));
				menu.AddItem(new SubMenu("生成其他人物", () => GetOrCreatePedSpawnerMenu("生成其他人物", PedType.Misc)));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
