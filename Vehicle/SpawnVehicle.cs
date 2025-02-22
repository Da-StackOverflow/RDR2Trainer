using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed partial class SpawnVehicle : TriggerItem
	{
		public SpawnVehicle(ItemInfo info) : base(info.Name)
		{
			_info = info;
		}

		private readonly ItemInfo _info;

		protected override unsafe void OnExecute()
		{
			var model = GET_HASH_KEY(_info.HashKey);
			if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_VALID(model))
			{
				REQUEST_MODEL(model, false);
				while (!HAS_MODEL_LOADED(model))
				{
					Wait(0);
				}

				float heading = GET_ENTITY_HEADING(PlayerPed) + 5.0f;
				Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0, 0, 0);
				var veh = CREATE_VEHICLE(model, coords.X, coords.Y, coords.Z, heading, false, false, false, false);
				DECOR_SET_BOOL(veh, "wagon_block_honor", true);
				Wait(0);
				SET_VEHICLE_AS_NO_LONGER_NEEDED(&veh);
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
		}
	}
}
