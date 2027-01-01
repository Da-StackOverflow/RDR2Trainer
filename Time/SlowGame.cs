using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class SlowGame
{
	[Arg]
	private readonly float _timeScale;

	[On]
	private void Activate()
	{
		SET_TIME_SCALE(_timeScale);
		GlobalValue.SetFloatValue("Time.SlowGame", _timeScale);
	}

	[Off]
	private void Deactivate()
	{
		GlobalValue.DeleteFloatValue("Time.SlowGame");
		if (!GlobalValue.GetBoolValue("Time.BulletTime"))
		{
			SET_TIME_SCALE(1.0f);
		}
	}

	[Pending]
	private void Tick()
	{
		var scale = GlobalValue.GetFloatValue("Time.SlowGame", 1.0f);
		if (scale != _timeScale)
		{
			IsActive = false;
			return;
		}
		if (!GlobalValue.GetBoolValue("Time.BulletTime"))
		{
			SET_TIME_SCALE(_timeScale);
		}
	}
}
