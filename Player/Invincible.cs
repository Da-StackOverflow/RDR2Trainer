using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

/// <summary>
/// Godmode only: ignore damage, and if scripts force a kill, resurrect and refill.
/// Restricted-zone sniper / lockdown law belong in other toggles.
/// </summary>
[Update]
internal sealed partial class Invincible
{
	// bullet|flame|explosion|collision|melee|steam|smoke|headshot|projectile
	private const int AllProofs = 1 | 2 | 4 | 8 | 16 | 32 | 64 | 128 | 256;

	[Off]
	private void Deactivate()
	{
		int player = PlayerId;
		int ped = PlayerPed;
		SET_PLAYER_INVINCIBLE(player, false);
		if (DOES_ENTITY_EXIST(ped))
		{
			SET_ENTITY_INVINCIBLE(ped, false);
			SET_ENTITY_CAN_BE_DAMAGED(ped, true);
			SET_ENTITY_PROOFS(ped, 0, false);
			SET_PED_CAN_BE_INCAPACITATED(ped, true);
			SET_PED_CAN_RAGDOLL(ped, true);
		}
		ApplyMountProofs(ped, false);
	}

	[Pending]
	private void Tick()
	{
		int player = PlayerId;
		int ped = PlayerPed;
		if (!DOES_ENTITY_EXIST(ped))
		{
			return;
		}

		SET_PLAYER_INVINCIBLE(player, true);
		SET_ENTITY_INVINCIBLE(ped, true);
		SET_ENTITY_CAN_BE_DAMAGED(ped, false);
		SET_ENTITY_PROOFS(ped, AllProofs, false);
		SET_PED_CAN_BE_INCAPACITATED(ped, false);
		SET_PED_CAN_RAGDOLL(ped, false);
		ApplyMountProofs(ped, true);
		KeepAlive(ped);
	}

	private static void KeepAlive(int ped)
	{
		int max = GET_ENTITY_MAX_HEALTH(ped, false);
		if (max < 100)
		{
			max = 100;
		}

		if (IS_ENTITY_DEAD(ped) || IS_PED_DEAD_OR_DYING(ped, true) || IS_PED_FATALLY_INJURED(ped))
		{
			RESURRECT_PED(ped);
			REVIVE_INJURED_PED(ped);
			CLEAR_PED_TASKS_IMMEDIATELY(ped, false, true);
			SET_ENTITY_INVINCIBLE(ped, true);
			SET_ENTITY_CAN_BE_DAMAGED(ped, false);
		}

		if (GET_ENTITY_HEALTH(ped) < max)
		{
			SET_ENTITY_HEALTH(ped, max, 0);
		}

		_SET_ATTRIBUTE_CORE_VALUE(ped, 0, 100);
		_SET_ATTRIBUTE_CORE_VALUE(ped, 1, 100);
		_SET_ATTRIBUTE_CORE_VALUE(ped, 2, 100);
	}

	private static void ApplyMountProofs(int ped, bool on)
	{
		if (!IS_PED_ON_MOUNT(ped))
		{
			return;
		}
		int mount = GET_MOUNT(ped);
		if (!DOES_ENTITY_EXIST(mount))
		{
			return;
		}
		SET_ENTITY_INVINCIBLE(mount, on);
		SET_ENTITY_CAN_BE_DAMAGED(mount, !on);
		SET_ENTITY_PROOFS(mount, on ? AllProofs : 0, false);
		if (on)
		{
			int max = GET_ENTITY_MAX_HEALTH(mount, false);
			if (max > 0 && GET_ENTITY_HEALTH(mount) < max)
			{
				SET_ENTITY_HEALTH(mount, max, 0);
			}
		}
	}
}
