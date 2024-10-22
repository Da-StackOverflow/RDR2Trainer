using static RDR2Trainer.Function;

namespace RDR2Trainer.Menu.ScriptsLogic
{
	internal class BulletTime(string caption) : SwitchItem(caption)
	{
		protected override void OnInactive() 
		{
			SET_SPECIAL_ABILITY_TYPE(PlayerID, SPECIAL_ABILITY.NONE);
			SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID, 0);
		}

		protected override void OnUpdate()
		{
			SET_SPECIAL_ABILITY_TYPE(PlayerID, SPECIAL_ABILITY.BULLET_TIME);
			SET_SPECIAL_ABILITY_DISABLE_TIMER(PlayerID, 100);
		}
	}
}
