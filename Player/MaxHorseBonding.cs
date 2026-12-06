using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	/// <summary>
	/// Persist bonding in Global_40.f_1095.f_1[slot].f_372 / .f_372.f_1.
	/// Horse array is size-prefixed: slot0 starts at 1095+1+1 (Halen84).
	/// </summary>
	internal sealed class MaxHorseBonding : TriggerItem
	{
		private const int PaBonding = 7;
		private const int MaxBondingLevel = 4;
		private const int HorseSlots = 7;
		private const int HorseSlotSize = 436;
		private const int HorseRuntimeSlotSize = 45;

		private const int Global40 = 40;
		private const int HorseActiveSlotOffset = 1095;
		// f_1 size at 1096, f_1[0] at 1097
		private const int HorseArrayOffset = 1095 + 1 + 1;
		private const int BondingRankOffset = 372;
		private const int BondingXpOffset = 373;

		private const int GlobalHorseRuntime = 1900383;

		public MaxHorseBonding(string caption) : base(caption)
		{
		}

		protected override unsafe void OnExecute()
		{
			int horse = ResolveHorse();
			if (horse == 0 || !DOES_ENTITY_EXIST(horse))
			{
				SetTips("没有找到可用的马匹");
				return;
			}

			ulong* g40 = GetGlobalPtr(Global40);
			if (g40 == null)
			{
				SetTips("无法写入马匹存档");
				return;
			}

			int slot = FindHorseSlot(horse, g40);
			if (slot < 0)
			{
				SetTips("不是玩家马厩里的马（无法持久化）");
				return;
			}

			int before = GET_ATTRIBUTE_RANK(horse, PaBonding);
			uint model = GET_ENTITY_MODEL(horse);
			int maxRank = GET_DEFAULT_MAX_ATTRIBUTE_RANK((int)model, PaBonding);
			if (maxRank <= 0)
			{
				maxRank = MaxBondingLevel;
			}

			int xp = GET_DEFAULT_ATTRIBUTE_POINTS_NEEDED_FOR_RANK(model, PaBonding, maxRank);
			if (xp <= 0)
			{
				xp = GET_MAX_ATTRIBUTE_POINTS(horse, PaBonding);
			}
			if (xp <= 0)
			{
				xp = 5000;
			}

			ulong* entry = &g40[HorseArrayOffset + slot * HorseSlotSize];
			entry[BondingRankOffset] = (ulong)(uint)maxRank;
			*(float*)&entry[BondingXpOffset] = xp;

			SET_ATTRIBUTE_POINTS(horse, PaBonding, xp);
			SET_ATTRIBUTE_BASE_RANK(horse, PaBonding, maxRank);
			_SET_MOUNT_BONDING_LEVEL(horse, maxRank);
			COMPENDIUM_HORSE_BONDING(horse, maxRank);

			int maxHealthRank = GET_MAX_ATTRIBUTE_RANK(horse, 0);
			if (maxHealthRank > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(horse, 0, maxHealthRank);
			}
			int maxStaminaRank = GET_MAX_ATTRIBUTE_RANK(horse, 1);
			if (maxStaminaRank > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(horse, 1, maxStaminaRank);
			}
			_SET_ATTRIBUTE_CORE_VALUE(horse, 0, 100);
			_SET_ATTRIBUTE_CORE_VALUE(horse, 1, 100);

			int after = GET_ATTRIBUTE_RANK(horse, PaBonding);
			int savedRank = (int)entry[BondingRankOffset];
			SetTips($"默契 {before}→{after} 槽{slot} 存档={savedRank}");
		}

		private static unsafe int FindHorseSlot(int horse, ulong* g40)
		{
			ulong* runtime = GetGlobalPtr(GlobalHorseRuntime);
			if (runtime != null)
			{
				for (int i = 0; i < HorseSlots; i++)
				{
					// Global_1900383[i /*45*/] ped at element 0; try both with/without size prefix.
					int ped = (int)runtime[i * HorseRuntimeSlotSize];
					if (ped != 0 && ped == horse)
					{
						return i;
					}

					ped = (int)runtime[1 + i * HorseRuntimeSlotSize];
					if (ped != 0 && ped == horse)
					{
						return i;
					}
				}
			}

			int active = (int)g40[HorseActiveSlotOffset];
			if (active >= 0 && active < HorseSlots)
			{
				return active;
			}

			return -1;
		}

		private static int ResolveHorse()
		{
			int ped = PlayerPed;
			if (IS_PED_ON_MOUNT(ped))
			{
				int mount = GET_MOUNT(ped);
				if (DOES_ENTITY_EXIST(mount))
				{
					return mount;
				}
			}

			int saddle = _GET_SADDLE_HORSE_FOR_PLAYER(PlayerId);
			if (DOES_ENTITY_EXIST(saddle))
			{
				return saddle;
			}

			int last = _GET_LAST_MOUNT(ped);
			if (DOES_ENTITY_EXIST(last))
			{
				return last;
			}

			return 0;
		}
	}
}
