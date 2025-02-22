using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class SpawnPed : TriggerItem
	{
		public SpawnPed(ItemInfo info) : base(info.Name)
		{
			_info = info;
		}

		private readonly ItemInfo _info;

		protected override unsafe void OnExecute()
		{
			uint model = GET_HASH_KEY(_info.HashKey);
			if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_VALID(model))
			{
				REQUEST_MODEL(model, false);
				while (!HAS_MODEL_LOADED(model))
				{
					Wait(10);
				}
				Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0.0f, 3.0f, -0.3f);
				var ped = CREATE_PED(model, coords.X, coords.Y, coords.Z, Random.Next(0.0f, 360.0f), false, false, false, false);
				_SET_RANDOM_OUTFIT_VARIATION(ped, true);
				SET_PED_AS_NO_LONGER_NEEDED(&ped);
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
		}
	}
}
