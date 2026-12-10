using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	/// <summary>
	/// Clear bounty + wanted/search. Avoid REMOVE_BLIP / databinding / wild Global writes —
	/// wrong handles were deleting shop map icons every frame.
	/// </summary>
	internal sealed class ClearWanted : UpdateableItem
	{
		private const int Global40 = 40;
		private const int LawStateCount = 6;
		private const int LawStateStride = 12;
		private const int LawStateSizeOffset = 358;
		private const int LawStateDataOffset = 358 + 1;

		private const int LawData = 1934266;
		// short_update: wanted search-radius blip handle
		private const int LawWantedRadiusBlip = 151;
		private const int LawUiState = 78 + 59;
		private const int LawUiSubState = 78 + 60;
		private const int LawUiSetState = 78 + 62;

		private const int ClearHoldFrames = 90;
		private int _clearFrames;
		private int _diagFrames;

		public ClearWanted(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			_clearFrames = 0;
			_diagFrames = 0;
			// Undo any leftover "can remove any blip" from older builds.
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);
			SetTips("正在清除赏金/通缉…");
		}

		protected override void OnInactive()
		{
			SET_WANTED_LEVEL_MULTIPLIER(1.0f);
			_SET_LAW_DISABLED(false);
			_ENABLE_DISPATCH_LAW(true);
			_ENABLE_DISPATCH_LAW_2(true);
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);
		}

		protected override unsafe void OnUpdate()
		{
			int player = PlayerId;
			ApplyClear(player);

			int bounty = GET_BOUNTY(player);
			bool searching = _0xF46108C50A22B029();
			bool incident = IS_LAW_INCIDENT_ACTIVE(player);

			_diagFrames++;
			if ((_diagFrames % 45) == 1)
			{
				int size = -1;
				int saved = -1;
				ulong* g40 = GetGlobalPtr(Global40);
				if (g40 != null)
				{
					size = (int)g40[LawStateSizeOffset];
					saved = SumSavedBounty(g40, size);
				}
			}

			if (bounty <= 0 && !searching && !incident)
			{
				_clearFrames++;
				if (_clearFrames >= ClearHoldFrames)
				{
					IsActive = false;
					OnInactive();
					SetTips("赏金与通缉已清除");
				}
			}
			else
			{
				_clearFrames = 0;
			}
		}

		private static unsafe void ApplyClear(int player)
		{
			_SET_LAW_DISABLED(false);
			_ENABLE_DISPATCH_LAW(true);
			_ENABLE_DISPATCH_LAW_2(true);
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);

			if (_0xF46108C50A22B029())
			{
				_0x29CD4896ECB66C12();
			}

			_SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
			_0xBD944A3D36E992DE();
			CLEAR_WANTED_SCORE(player);
			SET_WANTED_SCORE(player, 0);
			_0x07E8B8B20570271C(player);
			RESET_WANTED_FOR_NEW_INCIDENT(player);
			CLEAR_PLAYER_PAST_CRIMES(player);
			SET_WANTED_LEVEL_MULTIPLIER(0.0f);

			CLEAR_BOUNTY(player);
			SET_BOUNTY(player, 0);

			ulong* law = GetGlobalPtr(LawData);
			if (law != null)
			{
				law[LawUiSetState] = unchecked((ulong)(int)-1);
				law[LawUiState] = 0;
				law[LawUiSubState] = 0;
				RemoveWantedRadiusBlip(law);
			}

			ulong* g40 = GetGlobalPtr(Global40);
			if (g40 != null)
			{
				int size = (int)g40[LawStateSizeOffset];
				if (size == LawStateCount)
				{
					// Size-prefixed: wipe bounty + last-known search circle.
					for (int i = 0; i < LawStateCount; i++)
					{
						ulong* slot = &g40[LawStateDataOffset + i * LawStateStride];
						slot[0] = 0;
						*(float*)&slot[1] = 0.0f;
						*(float*)&slot[2] = 0.0f;
						*(float*)&slot[3] = 0.0f;
						*(float*)&slot[4] = 0.0f;
					}
				}
				else
				{
					for (int i = 0; i < LawStateCount; i++)
					{
						ulong* slot = &g40[LawStateSizeOffset + i * LawStateStride];
						slot[0] = 0;
						*(float*)&slot[1] = 0.0f;
						*(float*)&slot[2] = 0.0f;
						*(float*)&slot[3] = 0.0f;
						*(float*)&slot[4] = 0.0f;
					}
				}
			}

			CLEAR_BOUNTY(player);
			SET_BOUNTY(player, 0);
			_SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
			CLEAR_WANTED_SCORE(player);
			if (_0xF46108C50A22B029())
			{
				_0x29CD4896ECB66C12();
			}
		}

		private static unsafe void RemoveWantedRadiusBlip(ulong* law)
		{
			// Only touch Global_1934266.f_151 (wanted radius). Enable cross-script
			// remove for this one call, then lock it again so shops stay safe.
			int blip = (int)law[LawWantedRadiusBlip];
			if (blip == 0 || !DOES_BLIP_EXIST(blip))
			{
				law[LawWantedRadiusBlip] = 0;
				return;
			}

			SET_BLIP_SCALE(blip, 0.0f);
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(true);
			REMOVE_BLIP(&blip);
			SET_THIS_SCRIPT_CAN_REMOVE_BLIPS_CREATED_BY_ANY_SCRIPT(false);
			law[LawWantedRadiusBlip] = 0;
		}

		private static unsafe int SumSavedBounty(ulong* g40, int size)
		{
			int sum = 0;
			if (size == LawStateCount)
			{
				for (int i = 0; i < LawStateCount; i++)
				{
					sum += (int)g40[LawStateDataOffset + i * LawStateStride];
				}
			}
			else
			{
				for (int i = 0; i < LawStateCount; i++)
				{
					sum += (int)g40[LawStateSizeOffset + i * LawStateStride];
				}
			}
			return sum;
		}
	}
}
