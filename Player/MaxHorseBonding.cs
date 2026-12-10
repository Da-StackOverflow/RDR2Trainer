using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	/// <summary>
	/// Same approach as MaxPlayerStats: dump PA_BONDING attribute XP via SET_ATTRIBUTE_POINTS.
	/// </summary>
	internal sealed class MaxHorseBonding : TriggerItem
	{
		private const int PaHealth = 0;
		private const int PaStamina = 1;
		private const int PaBonding = 7;
		private const int XpPerClick = 10000;

		public MaxHorseBonding(string caption) : base(caption)
		{
		}

		protected override void OnExecute()
		{
			int horse = ResolveHorse();
			if (horse == 0 || !DOES_ENTITY_EXIST(horse))
			{
				SetTips("没有找到可用的马匹");
				return;
			}

			GrantAttributeXp(horse, PaBonding);
			GrantAttributeXp(horse, PaHealth);
			GrantAttributeXp(horse, PaStamina);
			_SET_ATTRIBUTE_CORE_VALUE(horse, PaHealth, 100);
			_SET_ATTRIBUTE_CORE_VALUE(horse, PaStamina, 100);
		}

		private static void GrantAttributeXp(int ped, int attributeIndex)
		{
			int maxPoints = GET_MAX_ATTRIBUTE_POINTS(ped, attributeIndex);
			int maxRank = GET_MAX_ATTRIBUTE_RANK(ped, attributeIndex);
			if (maxPoints <= 0 && maxRank > 0)
			{
				maxPoints = GET_DEFAULT_ATTRIBUTE_POINTS_NEEDED_FOR_RANK(GET_ENTITY_MODEL(ped), attributeIndex, maxRank);
			}

			if (maxPoints > 0)
			{
				SET_ATTRIBUTE_POINTS(ped, attributeIndex, maxPoints);
				if (maxRank > 0)
				{
					SET_ATTRIBUTE_BASE_RANK(ped, attributeIndex, maxRank);
				}
				return;
			}

			ADD_ATTRIBUTE_POINTS(ped, attributeIndex, XpPerClick);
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
