using ScriptUI;

namespace Other;

/// <summary>
/// Unlocks herb / horse / bait craft recipes.
/// Meat cooking (including seasoning) needs no RECIPE unlock.
/// </summary>
[Trigger]
internal sealed partial class UnlockHerbMeatRecipes
{
	[On]
	private void Execute()
	{
		try
		{
			int named = RecipeUnlock.UnlockNamedFlags(RecipeUnlock.HerbRecipeUnlockKeys);
			int simulated = RecipeUnlock.SimulatePamphletReads(RecipeUnlock.HerbPamphletKeys);
			int given = RecipeUnlock.GivePamphlets(RecipeUnlock.HerbPamphletKeys);
			bool bypass = RecipeUnlock.EnableCraftUiBypass();

			SetTips($"已解锁草药配方 {named}+{simulated}，小册子 {given}{(bypass ? "，篝火已放行" : "")}（肉类无需解锁）");
		}
		catch (System.Exception ex)
		{
			SetTips($"解锁失败: {ex.GetType().Name}");
			Log.Info(ex.ToString());
		}
	}
}
