using ScriptUI;
using static ScriptUI.Functions;
using static Weapon.WeaponResources;

namespace Weapon
{
	/// <summary>
	/// Same effect as gun oil: clear removable wear/dirt/soot.
	/// Permanent rust on worn weapons is left alone.
	/// </summary>
	internal sealed class CleanWeapons : TriggerItem
	{
		private const int MaxAttachPoint = (int)WeaponAttachPoint.MAX_WEAPON_ATTACH_POINTS;

		public CleanWeapons(string title) : base(title)
		{
		}

		protected override unsafe void OnExecute()
		{
			int ped = PlayerPed;
			uint unarmed = (uint)GET_HASH_KEY("WEAPON_UNARMED");
			uint previous = unarmed;
			GET_CURRENT_PED_WEAPON(ped, &previous, true, 0, false);

			int cleaned = 0;

			foreach (ItemInfo info in WeaponInfos)
			{
				uint hash = (uint)GET_HASH_KEY(info.HashKey);
				if (!IS_WEAPON_VALID(hash) || hash == unarmed || !HAS_PED_GOT_WEAPON(ped, hash, 0, false))
				{
					continue;
				}

				SET_CURRENT_PED_WEAPON(ped, hash, true, WeaponAttachPoint.FirstHand, false, false);
				if (CleanEntity(GET_CURRENT_PED_WEAPON_ENTITY_INDEX(ped, 0)))
				{
					cleaned++;
				}
			}

			for (int attach = 0; attach < MaxAttachPoint; attach++)
			{
				if (CleanEntity(GET_CURRENT_PED_WEAPON_ENTITY_INDEX(ped, attach)))
				{
					cleaned++;
				}
			}

			int held = _GET_PED_WEAPON_OBJECT(ped, true);
			if (held != 0 && CleanObject(held))
			{
				cleaned++;
			}

			if (previous != 0 && IS_WEAPON_VALID(previous))
			{
				SET_CURRENT_PED_WEAPON(ped, previous, true, WeaponAttachPoint.FirstHand, false, false);
			}

			SetTips(cleaned > 0 ? $"已擦拭武器（{cleaned}）" : "没有需要擦拭的武器");
		}

		private static bool CleanEntity(int entity)
		{
			if (entity == 0 || !DOES_ENTITY_EXIST(entity))
			{
				return false;
			}

			int obj = GET_OBJECT_INDEX_FROM_ENTITY_INDEX(entity);
			if (obj == 0)
			{
				obj = entity;
			}
			return CleanObject(obj);
		}

		private static bool CleanObject(int weaponObject)
		{
			if (weaponObject == 0 || !DOES_ENTITY_EXIST(weaponObject))
			{
				return false;
			}

			float permanent = GET_WEAPON_PERMANENT_DEGRADATION(weaponObject);
			float current = GET_WEAPON_DEGRADATION(weaponObject);
			float dirt = _GET_WEAPON_DIRT(weaponObject);
			float soot = _GET_WEAPON_SOOT(weaponObject);

			bool needsClean = current > permanent + 0.0001f || dirt > 0.0001f || soot > 0.0001f;
			if (!needsClean && current <= 0.0001f && permanent <= 0.0001f)
			{
				// Already fully clean; still force a full pass so visuals refresh.
			}

			_SET_WEAPON_DEGRADATION(weaponObject, permanent);
			_SET_WEAPON_DAMAGE(weaponObject, permanent, false);
			_SET_WEAPON_DIRT(weaponObject, 0.0f, false);
			_SET_WEAPON_SOOT(weaponObject, 0.0f, false);
			return true;
		}
	}
}
