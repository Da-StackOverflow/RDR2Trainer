using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed partial class HorseInvincible : UpdateableItem
	{
		public HorseInvincible(string title) : base(title)
		{
		}

		protected override void OnUpdate()
		{
			if (IS_PED_ON_MOUNT(PlayerPed))
			{
				var horse = GET_MOUNT(PlayerPed);
				SET_ENTITY_INVINCIBLE(horse, true);
			}
		}

		protected override void OnInactive()
		{
			if (IS_PED_ON_MOUNT(PlayerPed))
			{
				var horse = GET_MOUNT(PlayerPed);
				SET_ENTITY_INVINCIBLE(horse, false);
			}
		}
	}
}
