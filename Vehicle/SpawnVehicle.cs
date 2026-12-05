using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed class SpawnVehicle : TriggerItem
	{
		private readonly ItemInfo _info;
		private readonly Vector3 _offset;
		private readonly float _headingOffset;
		private readonly bool _resetHeading;

		public SpawnVehicle(ItemInfo info, Vector3 offset, float headingOffset, bool resetHeading) : base(info.Name)
		{
			_info = info;
			_offset = offset;
			_headingOffset = headingOffset;
			_resetHeading = resetHeading;
		}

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

				float heading = GET_ENTITY_HEADING(PlayerPed) + 5.0f + _headingOffset;
				Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, _offset.X, _offset.Y, _offset.Z);
				var veh = CREATE_VEHICLE(model, coords.X, coords.Y, coords.Z, heading, false, false, false, false);
				DECOR_SET_BOOL(veh, "wagon_block_honor", true);

				if (_resetHeading)
				{
					SET_ENTITY_HEADING(veh, heading);
				}

				Wait(0);
				SET_VEHICLE_AS_NO_LONGER_NEEDED(&veh);
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
		}
	}
}
