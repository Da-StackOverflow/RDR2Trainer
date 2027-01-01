using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player;

/// <summary>
/// Revive the looked-at / aimed / nearest dead ped, horse, or animal.
/// </summary>
[Trigger]
internal sealed partial class ReviveTarget
{
	private const float NearbyRange = 25.0f;
	private const int MaxPeds = 256;

	[On]
	private unsafe void Execute()
	{
		int playerPed = PlayerPed;
		if (playerPed == 0 || !DOES_ENTITY_EXIST(playerPed))
		{
			SetTips("玩家无效");
			return;
		}

		int target = FindTarget(playerPed);
		if (target == 0 || !DOES_ENTITY_EXIST(target))
		{
			SetTips("没有找到可复活的对象");
			return;
		}

		if (target == playerPed)
		{
			SetTips("请用「恢复玩家和坐骑状态」处理自己");
			return;
		}

		if (IS_ENTITY_A_PED(target))
		{
			bool wasDead = IsDeadOrDying(target);
			RevivePed(target);
			SetTips(wasDead ? "对象已复活" : "对象已恢复");
			return;
		}

		if (IS_ENTITY_A_VEHICLE(target))
		{
			SET_VEHICLE_FIXED(target);
			int max = GET_ENTITY_MAX_HEALTH(target, false);
			if (max > 0)
			{
				SET_ENTITY_HEALTH(target, max, 0);
			}
			SET_VEHICLE_ENGINE_HEALTH(target, 1000.0f);
			SetTips("载具已修复");
			return;
		}

		SetTips("当前对象无法复活");
	}

	private static unsafe int FindTarget(int playerPed)
	{
		int player = PlayerId;
		int entity = 0;

		if (GET_PLAYER_INTERACTION_TARGET_ENTITY(player, &entity, false, false) && IsUsableTarget(entity, playerPed))
		{
			return entity;
		}

		entity = 0;
		if (GET_PLAYER_TARGET_ENTITY(player, &entity) && IsUsableTarget(entity, playerPed))
		{
			return entity;
		}

		entity = 0;
		if (GET_ENTITY_PLAYER_IS_FREE_AIMING_AT(player, &entity) && IsUsableTarget(entity, playerPed))
		{
			return entity;
		}

		int melee = GET_MELEE_TARGET_FOR_PED(playerPed);
		if (IsUsableTarget(melee, playerPed))
		{
			return melee;
		}

		int nearestDead = FindNearestDeadPed(playerPed);
		if (nearestDead != 0)
		{
			return nearestDead;
		}

		int horse = GET_MOUNT_OWNED_BY_PLAYER(player);
		if (IsUsableTarget(horse, playerPed) && IsDeadOrDying(horse))
		{
			return horse;
		}

		return 0;
	}

	private static bool IsUsableTarget(int entity, int playerPed)
	{
		return entity != 0
			&& entity != playerPed
			&& DOES_ENTITY_EXIST(entity)
			&& (IS_ENTITY_A_PED(entity) || IS_ENTITY_A_VEHICLE(entity));
	}

	private static bool IsDeadOrDying(int ped)
	{
		return IS_ENTITY_DEAD(ped) || IS_PED_DEAD_OR_DYING(ped, true) || IS_PED_FATALLY_INJURED(ped);
	}

	private static unsafe int FindNearestDeadPed(int playerPed)
	{
		int* peds = stackalloc int[MaxPeds];
		int count = WorldGetAllPeds(peds, MaxPeds);
		Vector3 origin = GET_ENTITY_COORDS(playerPed, true, true);

		int best = 0;
		float bestDist = NearbyRange;
		for (int i = 0; i < count; i++)
		{
			int ped = peds[i];
			if (ped == 0 || ped == playerPed || !DOES_ENTITY_EXIST(ped) || !IsDeadOrDying(ped))
			{
				continue;
			}

			Vector3 pos = GET_ENTITY_COORDS(ped, false, true);
			float dist = VDIST(origin.X, origin.Y, origin.Z, pos.X, pos.Y, pos.Z);
			if (dist < bestDist)
			{
				bestDist = dist;
				best = ped;
			}
		}
		return best;
	}

	private static void RevivePed(int ped)
	{
		Vector3 pos = GET_ENTITY_COORDS(ped, false, true);
		float heading = GET_ENTITY_HEADING(ped);
		bool dead = IsDeadOrDying(ped);

		if (dead)
		{
			RESURRECT_PED(ped);
			REVIVE_INJURED_PED(ped);
			SET_ENTITY_COORDS_NO_OFFSET(ped, pos.X, pos.Y, pos.Z, false, false, false);
			SET_ENTITY_HEADING(ped, heading);
			CLEAR_PED_TASKS_IMMEDIATELY(ped, false, true);
			PLACE_ENTITY_ON_GROUND_PROPERLY(ped, true);
		}
		else
		{
			REVIVE_INJURED_PED(ped);
		}

		if (IS_PED_HOGTIED(ped))
		{
			UNHOGTIE_PED(ped, 0, 0, "", "", 0.0f);
		}

		int max = GET_ENTITY_MAX_HEALTH(ped, false);
		if (max < 1)
		{
			max = 100;
		}
		SET_ENTITY_HEALTH(ped, max, 0);
		_SET_ATTRIBUTE_CORE_VALUE(ped, 0, 100);
		_SET_ATTRIBUTE_CORE_VALUE(ped, 1, 100);
		_SET_ATTRIBUTE_CORE_VALUE(ped, 2, 100);
		_RESTORE_PED_STAMINA(ped, 100.0f);
		CLEAR_PED_BLOOD_DAMAGE(ped);
		CLEAR_PED_WETNESS(ped);
		SET_PED_CAN_RAGDOLL(ped, true);
	}
}
