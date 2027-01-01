using ScriptUI;
using static ScriptUI.Functions;
using static Weapon.WeaponResources;

namespace Weapon;

/// <summary>
/// Keep the clip topped up from remaining ammo.
/// Total ammo still decreases when shooting.
/// </summary>
[Update]
internal sealed partial class NoReload
{
	private const uint RemoveReasonUsed = 0x2188E0A3;
	private const uint RemoveReasonDebug = 0xA07362E6;

	private static readonly string[] AmmoTypes =
	{
		"AMMO_22",
		"AMMO_22_TRANQUILIZER",
		"AMMO_ARROW",
		"AMMO_ARROW_CONFUSION",
		"AMMO_ARROW_DISORIENT",
		"AMMO_ARROW_DRAIN",
		"AMMO_ARROW_DYNAMITE",
		"AMMO_ARROW_FIRE",
		"AMMO_ARROW_IMPROVED",
		"AMMO_ARROW_POISON",
		"AMMO_ARROW_SMALL_GAME",
		"AMMO_ARROW_TRACKING",
		"AMMO_ARROW_TRAIL",
		"AMMO_ARROW_WOUND",
		"AMMO_PISTOL",
		"AMMO_PISTOL_EXPRESS",
		"AMMO_PISTOL_EXPRESS_EXPLOSIVE",
		"AMMO_PISTOL_HIGH_VELOCITY",
		"AMMO_PISTOL_SPLIT_POINT",
		"AMMO_REPEATER",
		"AMMO_REPEATER_EXPRESS",
		"AMMO_REPEATER_EXPRESS_EXPLOSIVE",
		"AMMO_REPEATER_HIGH_VELOCITY",
		"AMMO_REPEATER_SPLIT_POINT",
		"AMMO_REVOLVER",
		"AMMO_REVOLVER_EXPRESS",
		"AMMO_REVOLVER_EXPRESS_EXPLOSIVE",
		"AMMO_REVOLVER_HIGH_VELOCITY",
		"AMMO_REVOLVER_SPLIT_POINT",
		"AMMO_RIFLE",
		"AMMO_RIFLE_ELEPHANT",
		"AMMO_RIFLE_EXPRESS",
		"AMMO_RIFLE_EXPRESS_EXPLOSIVE",
		"AMMO_RIFLE_HIGH_VELOCITY",
		"AMMO_RIFLE_SPLIT_POINT",
		"AMMO_SHOTGUN",
		"AMMO_SHOTGUN_BUCKSHOT_INCENDIARY",
		"AMMO_SHOTGUN_SLUG",
		"AMMO_SHOTGUN_SLUG_EXPLOSIVE",
	};

	private readonly HandState _right = new();
	private readonly HandState _left = new();
	private int _owed;

	[Ctor]
	private unsafe void Init()
	{
		int ped = PlayerPed;
		_SET_PED_INFINITE_AMMO_CLIP(ped, false);
		uint weapon = 0;
		if (GET_CURRENT_PED_WEAPON(ped, &weapon, true, 0, false) && IS_WEAPON_VALID(weapon))
		{
			SET_PED_INFINITE_AMMO(ped, false, weapon);
		}
	}

	[Off]
	private void Deactivate()
	{
		_SET_PED_INFINITE_AMMO_CLIP(PlayerPed, false);
		Reset();
	}

	[Pending]
	private unsafe void Tick()
	{
		int ped = PlayerPed;
		_SET_PED_INFINITE_AMMO_CLIP(ped, false);

		bool shooting = IS_PED_SHOOTING(ped);
		bool reloading = IS_PED_RELOADING(ped);

		uint rightWeapon = 0;
		bool hasRight = GET_CURRENT_PED_WEAPON(ped, &rightWeapon, true, 0, false)
			&& IS_WEAPON_VALID(rightWeapon)
			&& IS_WEAPON_A_GUN(rightWeapon);

		if (!hasRight)
		{
			Reset();
			return;
		}

		if (_right.Weapon != 0 && _right.Weapon != rightWeapon)
		{
			_owed = 0;
		}

		int spent = CountSpent(ped, 0, rightWeapon, _right, shooting, reloading);
		uint leftWeapon = 0;
		if (GET_CURRENT_PED_WEAPON(ped, &leftWeapon, true, 1, false)
			&& IS_WEAPON_VALID(leftWeapon)
			&& IS_WEAPON_A_GUN(leftWeapon)
			&& leftWeapon != rightWeapon)
		{
			spent += CountSpent(ped, 1, leftWeapon, _left, shooting, reloading);
		}
		else
		{
			_left.Reset();
		}

		if (spent > 0)
		{
			_owed += spent;
		}

		int total = ReadTotal(ped, rightWeapon);
		if (!shooting && !reloading && _owed > 0)
		{
			int expected = _right.Total - _owed;
			if (expected < 0)
			{
				expected = 0;
			}
			if (total > expected)
			{
				ForceTotal(ped, rightWeapon, expected);
				total = ReadTotal(ped, rightWeapon);
			}
			_owed = 0;
			_right.Total = total;
		}

		if (!shooting && !reloading)
		{
			RefillHand(ped, 0, rightWeapon, total);
			if (_left.Weapon != 0)
			{
				RefillHand(ped, 1, _left.Weapon, ReadTotal(ped, _left.Weapon));
			}

			total = ReadTotal(ped, rightWeapon);
			int keep = _right.Total;
			if (keep < 0)
			{
				keep = 0;
			}
			if (total > keep)
			{
				ForceTotal(ped, rightWeapon, keep);
				total = ReadTotal(ped, rightWeapon);
				RefillHand(ped, 0, rightWeapon, total);
			}
		}

		_right.Clip = ReadClip(ped, rightWeapon);
		if (!shooting)
		{
			_right.Total = total;
		}
		_right.SawShot = shooting;
		if (_left.Weapon != 0)
		{
			_left.Clip = ReadClip(ped, _left.Weapon);
			_left.SawShot = shooting;
		}
	}

	private static unsafe int CountSpent(int ped, int attachPoint, uint weapon, HandState state, bool shooting, bool reloading)
	{
		int clip = ReadClip(ped, weapon);
		int total = ReadTotal(ped, weapon);

		if (state.Weapon != weapon)
		{
			state.Weapon = weapon;
			state.Clip = clip;
			state.Total = total;
			state.SawShot = shooting;
			return 0;
		}

		int spent = 0;
		if (!reloading && state.Clip > clip)
		{
			spent = state.Clip - clip;
		}
		else if (!reloading && shooting && !state.SawShot && state.Total > 0 && attachPoint == 0)
		{
			spent = 1;
		}

		state.Clip = clip;
		return spent;
	}

	private static void RefillHand(int ped, int attachPoint, uint weapon, int total)
	{
		int maxClip = GET_MAX_AMMO_IN_CLIP(ped, weapon, true);
		if (maxClip <= 0 || total <= 0)
		{
			return;
		}

		int clip = ReadClip(ped, weapon);
		int desired = total < maxClip ? total : maxClip;
		if (clip < desired)
		{
			SET_AMMO_IN_CLIP(ped, weapon, desired);
		}
	}

	private static unsafe int ReadClip(int ped, uint weapon)
	{
		int clip = 0;
		GET_AMMO_IN_CLIP(ped, &clip, weapon);
		return clip;
	}

	private static int ReadTotal(int ped, uint weapon)
	{
		int total = GET_AMMO_IN_PED_WEAPON(ped, weapon);
		uint ammoType = GET_PED_AMMO_TYPE_FROM_WEAPON(ped, weapon);
		if (ammoType != 0)
		{
			int byType = GET_PED_AMMO_BY_TYPE(ped, ammoType);
			if (byType > total)
			{
				total = byType;
			}
		}
		return total;
	}

	private static unsafe void ForceTotal(int ped, uint weapon, int desired)
	{
		if (desired < 0)
		{
			desired = 0;
		}

		int current = ReadTotal(ped, weapon);
		if (current <= desired)
		{
			return;
		}

		_REMOVE_AMMO_FROM_PED(ped, weapon, current - desired, RemoveReasonUsed);
		current = ReadTotal(ped, weapon);
		if (current <= desired)
		{
			return;
		}

		uint ammoType = GET_PED_AMMO_TYPE_FROM_WEAPON(ped, weapon);
		if (ammoType != 0)
		{
			_REMOVE_AMMO_FROM_PED_BY_TYPE(ped, ammoType, current - desired, RemoveReasonUsed);
			current = ReadTotal(ped, weapon);
			if (current <= desired)
			{
				return;
			}
		}

		_REMOVE_AMMO_FROM_PED(ped, weapon, -1, RemoveReasonDebug);
		if (ammoType != 0)
		{
			_REMOVE_AMMO_FROM_PED_BY_TYPE(ped, ammoType, -1, RemoveReasonDebug);
		}
		current = ReadTotal(ped, weapon);
		if (current <= desired)
		{
			if (desired > 0)
			{
				SET_PED_AMMO(ped, weapon, desired);
				if (ammoType != 0)
				{
					SET_PED_AMMO_BY_TYPE(ped, ammoType, desired);
				}
			}
			return;
		}

		// SET_PED_AMMO only raises ammo. Clear the ped, restore other types, then raise this type to the lower value.
		int typeCount = AmmoTypes.Length;
		uint[] types = new uint[typeCount];
		int[] amounts = new int[typeCount];
		for (int i = 0; i < typeCount; i++)
		{
			types[i] = (uint)GET_HASH_KEY(AmmoTypes[i]);
			amounts[i] = types[i] == 0 ? 0 : GET_PED_AMMO_BY_TYPE(ped, types[i]);
		}

		_REMOVE_ALL_PED_AMMO(ped);

		for (int i = 0; i < typeCount; i++)
		{
			if (types[i] == 0 || types[i] == ammoType || amounts[i] <= 0)
			{
				continue;
			}
			SET_PED_AMMO_BY_TYPE(ped, types[i], amounts[i]);
		}

		if (desired > 0)
		{
			SET_PED_AMMO(ped, weapon, desired);
			if (ammoType != 0)
			{
				SET_PED_AMMO_BY_TYPE(ped, ammoType, desired);
			}
		}

		RestoreOtherWeaponClips(ped, weapon);
	}

	private static unsafe void RestoreOtherWeaponClips(int ped, uint keepWeapon)
	{
		foreach (ItemInfo info in WeaponInfos)
		{
			uint hash = (uint)GET_HASH_KEY(info.HashKey);
			if (hash == 0 || hash == keepWeapon || !IS_WEAPON_A_GUN(hash) || !HAS_PED_GOT_WEAPON(ped, hash, 0, false))
			{
				continue;
			}

			int total = GET_AMMO_IN_PED_WEAPON(ped, hash);
			int maxClip = GET_MAX_AMMO_IN_CLIP(ped, hash, true);
			if (total <= 0 || maxClip <= 0)
			{
				continue;
			}

			int clip = 0;
			GET_AMMO_IN_CLIP(ped, &clip, hash);
			int desired = total < maxClip ? total : maxClip;
			if (clip < desired)
			{
				SET_AMMO_IN_CLIP(ped, hash, desired);
			}
		}
	}

	private void Reset()
	{
		_right.Reset();
		_left.Reset();
		_owed = 0;
	}

	private sealed class HandState
	{
		public uint Weapon;
		public int Clip;
		public int Total;
		public bool SawShot;

		public void Reset()
		{
			Weapon = 0;
			Clip = 0;
			Total = 0;
			SawShot = false;
		}
	}
}
