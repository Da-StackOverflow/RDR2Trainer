using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon
{
	internal sealed partial class PowerfullMelee : UpdateableItem
	{
		public PowerfullMelee(string title) : base(title)
		{
		}

		protected override void OnInactive()
		{
			SET_PLAYER_MELEE_WEAPON_DAMAGE_MODIFIER(PlayerId, 1.0f);
		}

		protected override void OnUpdate()
		{
			SET_PLAYER_MELEE_WEAPON_DAMAGE_MODIFIER(PlayerId, 100.0f);
		}
	}
}
