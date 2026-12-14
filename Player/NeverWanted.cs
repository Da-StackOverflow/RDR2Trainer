using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player;

/// <summary>
/// No wanted / bounty pursuit, plus suppress region lockdown law (Blackwater pinks etc.).
/// </summary>
[Update]
internal sealed partial class NeverWanted
{
	private const uint ScriptWestElizPinks = 0xA225A950;
	private const uint ScriptTownLockdown = 0xECC40C0A;

	private int _frame;

	[Off]
	private void Deactivate()
	{
		_ENABLE_DISPATCH_LAW(true);
		_ENABLE_DISPATCH_LAW_2(true);
		_SET_LAW_DISABLED(false);
		SET_WANTED_LEVEL_MULTIPLIER(1.0f);
		SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);
	}

	[Pending]
	private void Tick()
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

		// Suppress lockdown lawmen guarding (must be every frame).
		_0xE94B5E938619712E();

		_frame++;
		if ((_frame % 30) == 0)
		{
			TerminateHostileRegionScripts();
		}
	}

	private static void TerminateHostileRegionScripts()
	{
		if (GET_NUMBER_OF_THREADS_RUNNING_THE_SCRIPT_WITH_THIS_HASH(ScriptWestElizPinks) <= 0
			&& GET_NUMBER_OF_THREADS_RUNNING_THE_SCRIPT_WITH_THIS_HASH(ScriptTownLockdown) <= 0)
		{
			return;
		}

		SCRIPT_THREAD_ITERATOR_RESET();
		int tid;
		while ((tid = SCRIPT_THREAD_ITERATOR_GET_NEXT_THREAD_ID()) != 0)
		{
			uint hash = (uint)_GET_HASH_OF_THREAD(tid);
			if (hash == ScriptWestElizPinks || hash == ScriptTownLockdown)
			{
				TERMINATE_THREAD(tid);
			}
		}
	}
}
