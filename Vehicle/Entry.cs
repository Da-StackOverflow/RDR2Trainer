using ScriptUI;
using System.Collections.Generic;
using static ScriptUI.Functions;
using static Vehicle.VehicleResources;

namespace Vehicle;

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

	private List<ExecuteItem> GetOrCreateVehicleSpawnerSubMenu(VehicleType type)
	{
		var items = new List<ExecuteItem>(VehicleInfos.Length);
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
					items.Add(new SpawnVehicle(model.Name, model, new Vector3(0.0f, 3.0f, 0.0f), 0.0f, true));
					break;
				case VehicleType.Airbaloon:
					items.Add(new SpawnVehicle(model.Name, model, new Vector3(0.0f, 5.0f, 0.0f), 0.0f, false));
					break;
				case VehicleType.Boat:
					items.Add(new SpawnVehicle(model.Name, model, new Vector3(0.0f, 10.0f, 0.0f), 90.0f, false));
					break;
				case VehicleType.TrainType:
					items.Add(new SpawnVehicle(model.Name, model, new Vector3(0.0f, 5.0f, -1.0f), 90.0f, false));
					break;
				case VehicleType.Wagon:
					items.Add(new SpawnVehicle(model.Name, model, new Vector3(1.0f, 5.0f, 0.0f), 90.0f, true));
					break;
			}
		}
		return items;
	}

	private List<ExecuteItem> GetOrCreateVehicleSpawnerMenu()
	{
		return
		[
			new SubMenu("生成船", () => GetOrCreateVehicleSpawnerSubMenu(VehicleType.Boat)),
			new SubMenu("生成重型武器", () => GetOrCreateVehicleSpawnerSubMenu(VehicleType.Cannon)),
			new SubMenu("生成火车", () => GetOrCreateVehicleSpawnerSubMenu(VehicleType.TrainType)),
			new SubMenu("生成马车", () => GetOrCreateVehicleSpawnerSubMenu(VehicleType.Wagon)),
			new SubMenu("生成热气球", () => GetOrCreateVehicleSpawnerSubMenu(VehicleType.Airbaloon)),
		];
	}

	private List<ExecuteItem> GetOrCreateVehicleMenu()
	{
		return
		[
			new SubMenu("生成载具", GetOrCreateVehicleSpawnerMenu),
			new HorseInvincible("马无敌"),
			new HorseUnlimStamina("马无限体力"),
			new VehicleBoost("载具加速"),
		];
	}
}
