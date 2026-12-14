using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Update]
internal sealed partial class HorseUnlimStamina
{
	[Pending]
	private void Tick()
	{
		if (IS_PED_ON_MOUNT(PlayerPed))
		{
			var horse = GET_MOUNT(PlayerPed);
			_RESTORE_PED_STAMINA(horse, 100.0f);
		}
	}
}
