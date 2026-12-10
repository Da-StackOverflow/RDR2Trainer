using ScriptUI;
using static ScriptUI.Functions;
using static Weapon.WeaponResources;

namespace Weapon
{
	/// <summary>
	/// Fill default + every special ammo type (express / HV / split / explosive / arrows / thrown, etc.).
	/// </summary>
	internal sealed class FillAmmo : TriggerItem
	{
		private const uint AddReasonDefault = 0x2CD419DC;
		private const int FillAmount = 200;

		// femga/rdr3_discoveries weapons/ammo_types.lua — includes all special variants.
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
			"AMMO_BOLAS",
			"AMMO_BOLAS_HAWKMOTH",
			"AMMO_BOLAS_INTERTWINED",
			"AMMO_BOLAS_IRONSPIKED",
			"AMMO_CANNON",
			"AMMO_DYNAMITE",
			"AMMO_DYNAMITE_VOLATILE",
			"AMMO_HATCHET",
			"AMMO_HATCHET_ANCIENT",
			"AMMO_HATCHET_CLEAVER",
			"AMMO_HATCHET_DOUBLE_BIT",
			"AMMO_HATCHET_DOUBLE_BIT_RUSTED",
			"AMMO_HATCHET_HEWING",
			"AMMO_HATCHET_HUNTER",
			"AMMO_HATCHET_HUNTER_RUSTED",
			"AMMO_HATCHET_VIKING",
			"AMMO_LASSO",
			"AMMO_LASSO_REINFORCED",
			"AMMO_MOLOTOV",
			"AMMO_MOLOTOV_VOLATILE",
			"AMMO_MOONSHINEJUG",
			"AMMO_MOONSHINEJUG_MP",
			"AMMO_PISTOL",
			"AMMO_PISTOL_EXPRESS",
			"AMMO_PISTOL_EXPRESS_EXPLOSIVE",
			"AMMO_PISTOL_HIGH_VELOCITY",
			"AMMO_PISTOL_SPLIT_POINT",
			"AMMO_POISONBOTTLE",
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
			"AMMO_THROWING_KNIVES",
			"AMMO_THROWING_KNIVES_CONFUSE",
			"AMMO_THROWING_KNIVES_DISORIENT",
			"AMMO_THROWING_KNIVES_DRAIN",
			"AMMO_THROWING_KNIVES_IMPROVED",
			"AMMO_THROWING_KNIVES_JAVIER",
			"AMMO_THROWING_KNIVES_POISON",
			"AMMO_THROWING_KNIVES_TRAIL",
			"AMMO_THROWING_KNIVES_WOUND",
			"AMMO_THROWN_ITEM",
			"AMMO_TOMAHAWK",
			"AMMO_TOMAHAWK_ANCIENT",
			"AMMO_TOMAHAWK_HOMING",
			"AMMO_TOMAHAWK_IMPROVED",
			"AMMO_TURRET",
		};

		public FillAmmo(string title) : base(title)
		{
		}

		protected override unsafe void OnExecute()
		{
			int ped = PlayerPed;
			int player = PlayerId;
			int weaponsFilled = 0;

			foreach (ItemInfo info in WeaponInfos)
			{
				uint hash = (uint)GET_HASH_KEY(info.HashKey);
				if (!IS_WEAPON_VALID(hash) || !HAS_PED_GOT_WEAPON(ped, hash, 0, false))
				{
					continue;
				}

				if (!IS_WEAPON_A_GUN(hash) && !IS_WEAPON_BOW(hash) && !_IS_WEAPON_THROWABLE(hash))
				{
					continue;
				}

				FillWeaponDefault(ped, hash);
				EnableAllAmmoForWeapon(ped, hash);
				weaponsFilled++;
			}

			int ammoTypesFilled = FillAllAmmoTypes(ped, player);

			uint cur = 0;
			if (GET_CURRENT_PED_WEAPON(ped, &cur, true, 0, false) && IS_WEAPON_VALID(cur))
			{
				FillWeaponDefault(ped, cur);
				EnableAllAmmoForWeapon(ped, cur);
				_REFILL_AMMO_IN_CURRENT_PED_WEAPON(ped);
			}

			SetTips($"已加满弹药");
		}

		private static int FillAllAmmoTypes(int ped, int player)
		{
			int count = 0;
			foreach (string name in AmmoTypes)
			{
				uint ammoType = (uint)GET_HASH_KEY(name);
				if (ammoType == 0)
				{
					continue;
				}

				_SET_PLAYER_MAX_AMMO_OVERRIDE_FOR_AMMO_TYPE(player, ammoType, FillAmount);
				_ADD_AMMO_TO_PED_BY_TYPE(ped, ammoType, FillAmount, AddReasonDefault);
				SET_PED_AMMO_BY_TYPE(ped, ammoType, FillAmount);
				count++;
			}
			return count;
		}

		private static void EnableAllAmmoForWeapon(int ped, uint weaponHash)
		{
			_ENABLE_AMMO_TYPE_FOR_PED(ped, weaponHash);
			_0x404514D231DB27A0((uint)ped, weaponHash);

			foreach (string name in AmmoTypes)
			{
				uint ammoType = (uint)GET_HASH_KEY(name);
				if (ammoType == 0)
				{
					continue;
				}
				_ENABLE_AMMO_TYPE_FOR_PED_WEAPON(ped, weaponHash, ammoType);
			}
		}

		private static unsafe void FillWeaponDefault(int ped, uint weaponHash)
		{
			int maxAmmo = 0;
			if (GET_MAX_AMMO(ped, &maxAmmo, weaponHash) && maxAmmo > 0)
			{
				SET_PED_AMMO(ped, weaponHash, maxAmmo);
				_ADD_AMMO_TO_PED(ped, weaponHash, maxAmmo, AddReasonDefault);
			}
			else
			{
				_ADD_AMMO_TO_PED(ped, weaponHash, FillAmount, AddReasonDefault);
				SET_PED_AMMO(ped, weaponHash, FillAmount);
			}

			int maxClip = GET_MAX_AMMO_IN_CLIP(ped, weaponHash, true);
			if (maxClip > 0)
			{
				SET_AMMO_IN_CLIP(ped, weaponHash, maxClip);
			}

			uint ammoType = (uint)_GET_AMMO_TYPE_FOR_WEAPON(weaponHash);
			if (ammoType != 0)
			{
				int amount = maxAmmo > 0 ? maxAmmo : FillAmount;
				_SET_PLAYER_MAX_AMMO_OVERRIDE_FOR_AMMO_TYPE(PlayerId, ammoType, amount);
				SET_PED_AMMO_BY_TYPE(ped, ammoType, amount);
				_ADD_AMMO_TO_PED_BY_TYPE(ped, ammoType, amount, AddReasonDefault);
			}
		}
	}
}
