using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Trigger]
internal sealed partial class SpawnVehicle
{
	[Arg]
	private readonly ItemInfo _info;

	[Arg]
	private readonly Vector3 _offset;

	[Arg]
	private readonly float _headingOffset;

	[Arg]
	private readonly bool _resetHeading;

	[On]
	private unsafe void Execute()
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
