using ScriptUI;

namespace Other;

[Trigger]
internal sealed partial class UnlockAllRecipes
{
	[On]
	private void Execute()
	{
		try
		{
			int named = RecipeUnlock.UnlockNamedFlags(RecipeUnlock.RecipeUnlockKeys);
			int simulated = RecipeUnlock.SimulatePamphletReads(RecipeUnlock.PamphletKeys);
			int given = RecipeUnlock.GivePamphlets(RecipeUnlock.PamphletKeys);
			bool bypass = RecipeUnlock.EnableCraftUiBypass();

			SetTips($"已解锁配方 {named}+{simulated}，小册子 {given}{(bypass ? "，篝火已放行" : "")}");
		}
		catch (System.Exception ex)
		{
			SetTips($"解锁失败: {ex.GetType().Name}");
			Log.Info(ex.ToString());
		}
	}
}
