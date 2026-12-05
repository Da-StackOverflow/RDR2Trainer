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
				_SET_RANDOM_OUTFIT_VARIATION(ped, true);
				SET_PED_AS_NO_LONGER_NEEDED(&ped);
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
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
					if (PedInfos[index].IsOtherAnimal)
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
