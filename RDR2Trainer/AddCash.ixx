export module AddCash;

import "Base.h";
import Function;
import Menu;

export class AddCash : public TriggerItem
{
private:
	int _value;
public:
	constexpr AddCash(const char* caption, int value) : TriggerItem(caption), _value(value)
	{
	}

	void OnExecute() noexcept override
	{
		MONEY::_MONEY_INCREMENT_CASH_BALANCE(_value, 0x2cd419dc);
	}
};