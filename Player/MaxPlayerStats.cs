using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	/// <summary>
	/// Persist health/stamina/deadeye XP in Global_40.f_11095.f_11[i].
	/// Script arrays store size at f_11, so f_11[0] is at offset 11095+12
	/// (Halen84: GetHealthExperience = 40+11095+12).
	/// </summary>
	internal sealed class MaxPlayerStats : TriggerItem
	{
		private const int PaHealth = 0;
		private const int PaStamina = 1;
		private const int PaSpecialAbility = 2;

		private const int Global40 = 40;
		// f_11 size at +11, elements start at +12
		private const int AttrXp0 = 11095 + 12;

		public MaxPlayerStats(string caption) : base(caption)
		{
		}

		protected override unsafe void OnExecute()
		{
			int ped = PlayerPed;
			if (ped == 0 || !DOES_ENTITY_EXIST(ped))
			{
				SetTips("玩家无效");
				return;
			}

			ulong* g40 = GetGlobalPtr(Global40);
			if (g40 == null)
			{
				SetTips("无法写入存档属性");
				return;
			}

			int before = GET_ATTRIBUTE_RANK(ped, PaHealth);
			int filled = 0;
			filled += MaxAttribute(ped, g40, PaHealth);
			filled += MaxAttribute(ped, g40, PaStamina);
			filled += MaxAttribute(ped, g40, PaSpecialAbility);
			int after = GET_ATTRIBUTE_RANK(ped, PaHealth);
			float saved = *(float*)&g40[AttrXp0];

			SetTips($"属性×{filled} 生命等级 {before}→{after} 存档XP={saved:0}");
		}

		private static unsafe int MaxAttribute(int ped, ulong* g40, int attributeIndex)
		{
			int maxPoints = GET_MAX_ATTRIBUTE_POINTS(ped, attributeIndex);
			int maxRank = GET_MAX_ATTRIBUTE_RANK(ped, attributeIndex);
			if (maxPoints <= 0 && maxRank > 0)
			{
				maxPoints = GET_DEFAULT_ATTRIBUTE_POINTS_NEEDED_FOR_RANK(GET_ENTITY_MODEL(ped), attributeIndex, maxRank);
			}
			if (maxPoints <= 0)
			{
				return 0;
			}

			// short_update func_2273 / func_535: global float → SET_ATTRIBUTE_POINTS
			*(float*)&g40[AttrXp0 + attributeIndex] = maxPoints;
			SET_ATTRIBUTE_POINTS(ped, attributeIndex, maxPoints);
			if (maxRank > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(ped, attributeIndex, maxRank);
			}
			_SET_ATTRIBUTE_CORE_VALUE(ped, attributeIndex, 100);
			return 1;
		}
	}
}
