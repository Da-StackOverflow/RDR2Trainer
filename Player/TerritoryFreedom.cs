using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	/// <summary>
	/// Camp / interior sprint freedom only.
	/// </summary>
	internal sealed class TerritoryFreedom : UpdateableItem
	{
		private const uint InputSprint = 0x8FFC75D6;
		private const uint InputHorseSprint = 0x5AA007D7;

		public TerritoryFreedom(string title) : base(title)
		{
			IsActive = true;
		}

		protected override void OnInactive()
		{
			SET_PED_MIN_MOVE_BLEND_RATIO(PlayerPed, 0.0f);
		}

		private void ApplySprint(int ped, int pad, bool onMount)
		{
			bool sprintHeld = IS_CONTROL_PRESSED(pad, InputSprint)
				|| IS_DISABLED_CONTROL_PRESSED(pad, InputSprint)
				|| IS_CONTROL_PRESSED(pad, InputHorseSprint)
				|| IS_DISABLED_CONTROL_PRESSED(pad, InputHorseSprint);

			ENABLE_CONTROL_ACTION(pad, InputSprint, true);
			ENABLE_CONTROL_ACTION(pad, InputHorseSprint, true);

			SET_PED_MAX_MOVE_BLEND_RATIO(ped, 3.0f);
			SET_PED_MIN_MOVE_BLEND_RATIO(ped, sprintHeld ? 3.0f : 0.0f);
			if (sprintHeld)
			{
				SET_PED_MOVE_RATE_OVERRIDE(ped, 1.15f);
			}

			if (onMount)
			{
				int mount = GET_MOUNT(ped);
				if (DOES_ENTITY_EXIST(mount))
				{
					SET_PED_MAX_MOVE_BLEND_RATIO(mount, 3.0f);
					SET_PED_MIN_MOVE_BLEND_RATIO(mount, sprintHeld ? 3.0f : 0.0f);
					if (sprintHeld)
					{
						SET_PED_MOVE_RATE_OVERRIDE(mount, 1.15f);
					}
				}
			}
		}

		protected override void OnUpdate()
		{
			const int pad = 0;
			int ped = PlayerPed;
			_CLEAR_PED_DESIRED_LOCO_MOTION_TYPE(ped);
			SET_PED_CONFIG_FLAG(ped, 427, true); // ignore interior sprint clamp
			ApplySprint(ped, pad, IS_PED_ON_MOUNT(ped));
		}
	}
}
