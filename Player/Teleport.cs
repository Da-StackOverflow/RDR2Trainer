using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed partial class Teleport : TriggerItem
	{
		private readonly Vector3 _pos;
		public Teleport(string title, Vector3 pos) : base(title)
		{
			_pos = pos;
		}

		protected override void OnExecute()
		{
			var e = PlayerPed;
			if (IS_PED_ON_MOUNT(e))
			{
				e = GET_MOUNT(e);
			}
			else if (IS_PED_IN_ANY_VEHICLE(e, false))
			{
				e = GET_VEHICLE_PED_IS_USING(e);
			}

			SET_ENTITY_COORDS(e, _pos.X, _pos.Y, _pos.Z, false, false, false, false);
		}
	}
}
