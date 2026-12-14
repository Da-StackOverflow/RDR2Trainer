using ScriptUI;
using System.Collections.Generic;

namespace Other;

public sealed class Entry : AScriptEntry
{
    protected override void OnInit()
    {
        Log.Info("Other Init");
        _controller.MainMenu.AddItem(new SubMenu("其他系统", GetOrCreateOtherMenu));
        Log.Info("Other Init Finish");
    }

    private List<ExecuteItem> GetOrCreateOtherMenu()
    {
        return 
        [
            new RevealMap("地图全部可见"),
            new UnlockAllRecipes("解锁所有配方"),
            new UnlockHerbMeatRecipes("解锁草药配方"),
            new HideHud("隐藏界面和雷达")
        ];
    }
}
