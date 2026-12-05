using ScriptUI;
using static ScriptUI.Functions;
using static Player.PlayerResources;

namespace Player
{
	internal class SpawnPed : TriggerItem
	{
		private readonly PedInfo _info;

		public SpawnPed(string title) : base(title)
		{
		}

		public SpawnPed(PedInfo info) : base(info.Name)
		{
			_info = info;
		}

		protected virtual PedInfo Info => _info;

		protected override unsafe void OnExecute()
		{
			var pedInfo = Info;
			uint model = GET_HASH_KEY(pedInfo.HashKey);
			if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_VALID(model))
			{
				REQUEST_MODEL(model, false);
				while (!HAS_MODEL_LOADED(model))
				{
					Wait(10);
				}
				Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0.0f, 3.0f, -0.3f);
				var ped = CREATE_PED(model, coords.X, coords.Y, coords.Z, Random.Next(0, 360), false, false, false, false);
				if (DOES_ENTITY_EXIST(ped))
				{
					ApplyPedAppearance(ped, pedInfo);
					PLACE_ENTITY_ON_GROUND_PROPERLY(ped, true);
					SET_ENTITY_VISIBLE(ped, true);
					RESET_ENTITY_ALPHA(ped);
					Wait(50);
					SET_PED_AS_NO_LONGER_NEEDED(&ped);
				}
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
		}

		internal static void ApplyPedAppearance(int ped, PedInfo pedInfo)
		{
			// Always seed a base outfit first — bare CREATE_PED peds are invisible.
			_SET_RANDOM_OUTFIT_VARIATION(ped, true);
			if (pedInfo.OutfitHash != 0)
			{
				uint model = GET_HASH_KEY(pedInfo.HashKey);
				int request = _REQUEST_META_PED_OUTFIT(model, pedInfo.OutfitHash);
				int guard = 0;
				while (!_HAS_META_PED_OUTFIT_LOADED(request) && guard++ < 100)
				{
					Wait(10);
				}
				if (_IS_META_PED_OUTFIT_REQUEST_VALID(request) && _HAS_META_PED_OUTFIT_LOADED(request))
				{
					_APPLY_PED_META_PED_OUTFIT(request, ped, true, true);
				}
				else
				{
					_EQUIP_META_PED_OUTFIT(ped, pedInfo.OutfitHash);
				}
				_RELEASE_META_PED_OUTFIT_REQUEST(request);
			}
			else if (pedInfo.OutfitPreset >= 0)
			{
				int preset = pedInfo.OutfitPreset;
				int count = GET_NUM_META_PED_OUTFITS(ped);
				if (count > 0 && preset >= count)
				{
					preset = count - 1;
				}
				_EQUIP_META_PED_OUTFIT_PRESET(ped, preset, false);
			}
			_UPDATE_PED_VARIATION(ped, false, true, true, true, false);
		}
	}

	internal sealed class SpawnHorseRandom : SpawnPed
	{
		public SpawnHorseRandom(string title) : base(title)
		{
		}

		protected override PedInfo Info
		{
			get
			{
				while (true)
				{
					var index = Random.Next(0, PedInfos.Length);
					if (PedInfos[index].IsHorse)
					{
						SetTips(PedInfos[index].Name);
						return PedInfos[index];
					}
				}
			}
		}
	}

	internal sealed class SpawnAnimalRandom : SpawnPed
	{
		public SpawnAnimalRandom(string title) : base(title)
		{
		}

		protected override PedInfo Info
		{
			get
			{
				while (true)
				{
					var index = Random.Next(0, PedInfos.Length);
					if (PedInfos[index].IsOtherAnimal || PedInfos[index].IsLegendaryAnimal)
					{
						SetTips(PedInfos[index].Name);
						return PedInfos[index];
					}
				}
			}
		}
	}

	internal sealed class SpawnPedRandom : SpawnPed
	{
		public SpawnPedRandom(string title) : base(title)
		{
		}

		protected override PedInfo Info
		{
			get
			{
				while (true)
				{
					var index = Random.Next(0, PedInfos.Length);
					if (PedInfos[index].IsPerson)
					{
						SetTips(PedInfos[index].Name);
						return PedInfos[index];
					}
				}
			}
		}
	}
}
