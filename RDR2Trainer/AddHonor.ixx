export module AddHonor;

import "Base.h";
import Function;
import Menu;

export class AddHonor : public TriggerItem
{
public:
	constexpr AddHonor(const char* caption) : TriggerItem(caption)
	{
	}

	void OnExecute() noexcept override
	{
		var unarmed = MISC::GET_HASH_KEY("WEAPON_UNARMED");
		WEAPON::SET_CURRENT_PED_WEAPON(PlayerPed(), unarmed, true, WEAPON::WeaponAttachPoint::FirstHand, false, false);
		var model = MISC::GET_HASH_KEY("U_M_O_VHTEXOTICSHOPKEEPER_01");
		STREAMING::REQUEST_MODEL(model, false);
		while (!STREAMING::HAS_MODEL_LOADED(model))
		{
			WaitAndDraw(10);
		}
		Vector3 coords = ENTITY::GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed(), 0.0f, 3.0f, -0.3f);
		var ped = PED::CREATE_PED(model, coords.x, coords.y, coords.z, 0.0f, false, false, false, false);
		PED::_SET_RANDOM_OUTFIT_VARIATION(ped, true);

		DECORATOR::DECOR_SET_INT(ped, "honor_override", -9999);

		TASK::TASK_COMBAT_PED(ped, PlayerPed(), 0, 0);
		STREAMING::SET_MODEL_AS_NO_LONGER_NEEDED(model);
	}
};