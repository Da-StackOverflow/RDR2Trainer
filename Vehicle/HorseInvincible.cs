using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Update]
internal sealed partial class HorseInvincible
{
	[Pending]
	private void Tick()
	{
		if (IS_PED_ON_MOUNT(PlayerPed))
		{
			var horse = GET_MOUNT(PlayerPed);
			SET_ENTITY_INVINCIBLE(horse, true);
		}
	}

	[Off]
	private void Deactivate()
	{
		if (IS_PED_ON_MOUNT(PlayerPed))
		{
			var horse = GET_MOUNT(PlayerPed);
			SET_ENTITY_INVINCIBLE(horse, false);
		}
	}
}
