using ScriptUI;
using static ScriptUI.Functions;
using static Vehicle.VehicleResources;

namespace Vehicle
{
	public sealed class Entry : AScriptEntry
	{
		protected override void OnInit()
		{
			Log.Info("Vehicle Init");
			_controller.MainMenu.AddItem(new SubMenu("载具系统", GetOrCreateVehicleMenu));
			Log.Info("Vehicle Init Finish");
		}

		private static VehicleType GetVehicleTypeUsingModel(ItemInfo model)
		{
			var hash = GET_HASH_KEY(model.HashKey);
			if (IS_THIS_MODEL_A_BOAT(hash))
			{
				return VehicleType.Boat;
			}
			if (IS_THIS_MODEL_A_TRAIN(hash))
			{
				return VehicleType.TrainType;
			}
			if (model.HashKey == "gatling_gun" || model.HashKey == "gatlingMaxim02" || model.HashKey == "hotchkiss_cannon" || model.HashKey == "breach_cannon")
			{
				return VehicleType.Cannon;
			}
			if (model.HashKey == "hotAirBalloon01")
			{
				return VehicleType.Airbaloon;
			}
			return VehicleType.Wagon;
		}

		private Menu GetOrCreateVehicleSpawnerSubMenu(string title, VehicleType type)
		{
			if (!_controller.TryGetMenu(title, out Menu menu))
			{
				menu = new Menu(title);
				foreach (var model in VehicleInfos)
				{
					var modelType = GetVehicleTypeUsingModel(model);
					if (modelType != type)
					{
						continue;
					}
					switch (type)
					{
						case VehicleType.Cannon:
							menu.AddItem(new SpawnVehicle(model, new Vector3(0.0f, 3.0f, 0.0f), 0.0f, true));
							break;
						case VehicleType.Airbaloon:
							menu.AddItem(new SpawnVehicle(model, new Vector3(0.0f, 5.0f, 0.0f), 0.0f, false));
							break;
						case VehicleType.Boat:
							menu.AddItem(new SpawnVehicle(model, new Vector3(0.0f, 10.0f, 0.0f), 90.0f, false));
							break;
						case VehicleType.TrainType:
							menu.AddItem(new SpawnVehicle(model, new Vector3(0.0f, 5.0f, -1.0f), 90.0f, false));
							break;
						case VehicleType.Wagon:
							menu.AddItem(new SpawnVehicle(model, new Vector3(1.0f, 5.0f, 0.0f), 90.0f, true));
							break;
					}
				}
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateVehicleSpawnerMenu()
		{
			if (!_controller.TryGetMenu("生成载具", out Menu menu))
			{
				menu = new Menu("生成载具");
				menu.AddItem(new SubMenu("生成船", () => GetOrCreateVehicleSpawnerSubMenu("生成船", VehicleType.Boat)));
				menu.AddItem(new SubMenu("生成重型武器", () => GetOrCreateVehicleSpawnerSubMenu("生成重型武器", VehicleType.Cannon)));
				menu.AddItem(new SubMenu("生成火车", () => GetOrCreateVehicleSpawnerSubMenu("生成火车", VehicleType.TrainType)));
				menu.AddItem(new SubMenu("生成马车", () => GetOrCreateVehicleSpawnerSubMenu("生成马车", VehicleType.Wagon)));
				menu.AddItem(new SubMenu("生成热气球", () => GetOrCreateVehicleSpawnerSubMenu("生成热气球", VehicleType.Airbaloon)));
				_controller.Register(menu);
			}
			return menu;
		}

		private Menu GetOrCreateVehicleMenu()
		{
			if (!_controller.TryGetMenu("载具系统", out Menu menu))
			{
				menu = new Menu("载具系统");
				menu.AddItem(new SubMenu("生成载具", GetOrCreateVehicleSpawnerMenu));
				menu.AddItem(new HorseInvincible("马无敌"));
				menu.AddItem(new HorseUnlimStamina("马无限体力"));
				menu.AddItem(new VehicleBoost("载具加速"));
				_controller.Register(menu);
			}
			return menu;
		}
	}
}
