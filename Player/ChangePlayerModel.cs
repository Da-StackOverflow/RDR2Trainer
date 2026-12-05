using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	internal sealed class ChangePlayerModel : TriggerItem
	{
		private readonly PedInfo _info;

		public ChangePlayerModel(PedInfo info) : base(info.Name)
		{
			_info = info;
		}

		protected override unsafe void OnExecute()
		{
			var model = GET_HASH_KEY(_info.HashKey);
			if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_VALID(model))
			{
				ulong* ptr1 = GetGlobalPtr(0x28) + 0x27;
				ulong* ptr2 = GetGlobalPtr((7 << 18) | 0x1890C) + 2;
				ulong bcp1 = *ptr1;
				ulong bcp2 = *ptr2;
				*ptr1 = *ptr2 = model;
				Wait(1000);
				SpawnPed.ApplyPedAppearance(PlayerPed, _info);
				if (GET_ENTITY_MODEL(PlayerPed) != model)
				{
					*ptr1 = bcp1;
					*ptr2 = bcp2;
				}
			}
		}
	}
}
