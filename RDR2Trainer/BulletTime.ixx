export module BulletTime;

import "Base.h";
import Function;
import Menu;

export class BulletTime : public SwitchItem
{
public:
	BulletTime(const char* caption) : SwitchItem(caption)
	{
	}

protected:
	void OnInactive() noexcept override
	{
		PLAYER::_SET_SPECIAL_ABILITY_TYPE(PlayerID(), PLAYER::SPECIAL_ABILITY::NONE);
		PLAYER::_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID(), 0);
	}

	void OnUpdate() noexcept override
	{
		PLAYER::_SET_SPECIAL_ABILITY_TYPE(PlayerID(), PLAYER::SPECIAL_ABILITY::BULLET_TIME);
		PLAYER::_SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID(), 100);
	}
};