using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed partial class HorseUnlimStamina : UpdateableItem
	{
		public HorseUnlimStamina(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			if (IS_PED_ON_MOUNT(PlayerPed))
			{
				var horse = GET_MOUNT(PlayerPed);
				_RESTORE_PED_STAMINA(horse, 100.0f);
			}
		}
	}
}
