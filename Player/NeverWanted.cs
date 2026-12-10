using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	internal sealed class NeverWanted : UpdateableItem
	{
		public NeverWanted(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			_ENABLE_DISPATCH_LAW(true);
			_ENABLE_DISPATCH_LAW_2(true);
			_SET_LAW_DISABLED(false);
			SET_WANTED_LEVEL_MULTIPLIER(1.0f);
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);
		}

		protected override void OnUpdate()
		{
			int player = PlayerId;
			if (_0xF46108C50A22B029())
			{
				_0x29CD4896ECB66C12();
			}
			_SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
			CLEAR_WANTED_SCORE(player);
			SET_WANTED_SCORE(player, 0);
			SET_WANTED_LEVEL_MULTIPLIER(0.0f);
			_SET_LAW_DISABLED(true);
			_ENABLE_DISPATCH_LAW(false);
			_ENABLE_DISPATCH_LAW_2(false);
		}
	}
}
