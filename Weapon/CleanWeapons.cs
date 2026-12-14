using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

/// <summary>
/// Same effect as gun oil: clear removable wear/dirt/soot.
/// Permanent rust on worn weapons is left alone.
/// Only touches weapon entities already on the ped — never switches the equipped gun.
/// </summary>
[Trigger]
internal sealed partial class CleanWeapons
{
	private const int MaxAttachPoint = (int)WeaponAttachPoint.MAX_WEAPON_ATTACH_POINTS;

	[On]
	private void Execute()
	{
		int ped = PlayerPed;
		int cleaned = 0;

		for (int attach = 0; attach < MaxAttachPoint; attach++)
		{
			if (CleanEntity(GET_CURRENT_PED_WEAPON_ENTITY_INDEX(ped, attach)))
			{
				cleaned++;
			}
		}

		if (CleanObject(_GET_PED_WEAPON_OBJECT(ped, true)))
		{
			cleaned++;
		}
		if (CleanObject(_GET_WEAPON_OBJECT_FROM_PED(ped, true)))
		{
			cleaned++;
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
		if (!needsClean)
		{
			return false;
		}

		_SET_WEAPON_DEGRADATION(weaponObject, permanent);
		_SET_WEAPON_DAMAGE(weaponObject, permanent, false);
		_SET_WEAPON_DIRT(weaponObject, 0.0f, false);
		_SET_WEAPON_SOOT(weaponObject, 0.0f, false);
		return true;
	}
}
