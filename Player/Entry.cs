using ScriptUI;
using System;
using System.Collections.Generic;
using System.Linq;
using static Player.PlayerResources;

namespace Player;

public sealed class Entry : AScriptEntry
{
    private static string SpeciesSortKey(PedInfo info)
    {
        var key = info.HashKey;
        if (key.StartsWith("MP_", StringComparison.OrdinalIgnoreCase))
        {
            key = key.Substring(3);
        }
        return key;
    }

    private static IOrderedEnumerable<PedInfo> PedInfosOfType(PedType type) =>
        PedInfos.Where(info => info.Type == type)
            .OrderBy(SpeciesSortKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(info => info.HashKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(info => info.OutfitPreset)
            .ThenBy(info => info.Name, StringComparer.OrdinalIgnoreCase);

    protected override void OnInit()
    {
        Log.Info("Player Init");
        _controller.MainMenu.AddItem(new SubMenu("玩家系统", GetOrCreatePlayerMenu));
        _controller.MainMenu.AddItem(new SubMenu("动物系统", GetOrCreateAnimalSpawnerMenu));
        _controller.MainMenu.AddItem(new SubMenu("草药系统", GetOrCreateHerbSpawnerMenu));
        _controller.MainMenu.AddItem(new SubMenu("人物系统", GetOrCreateHumanSpawnerMenu));
        Log.Info("Player Init Finish");
    }

    private List<ExecuteItem> GetOrCreatePlayerMenu()
    {
        return
        [
            new SubMenu("传送", GetOrCreatePlayerTeleportMenu),
            new Invincible("无敌"),
            new EveryoneIgnored("所有人忽视自己"),
            new UnlimStamina("无限体力"),
            new UnlimAbility("无限死亡之眼"),
            new SuperJump("超级跳"),
            new FastRun("快速奔跑"),
            new TerritoryFreedom("领地可快速跑"),
            new ClearWanted("清除赏金与通缉"),
            new NeverWanted("永远不会被通缉"),
            new ClearNegativeStatus("清除负面状态"),
            new FixPlayer("恢复玩家和坐骑状态"),
            new ReviveTarget("复活对象"),
            new Noiseless("行动无声"),
            new NoClip("穿墙"),
            new AddHonor("增加荣誉"),
            new FastHeal("快速恢复生命值"),
            new SubMenu("增加金钱", GetOrCreateAddCashMenu),
            new MaxPlayerStats("增加大量属性经验"),
            new MaxHorseBonding("增加大量马匹默契经验"),
            new SubMenu("改变模型", GetOrCreatePlayerChangeModelMenu),
            new KeepPlayerModel("锁定切换后的模型"),
        ];
    }

    private List<ExecuteItem> GetOrCreateAddCashMenu()
    {
        return
        [
            new AddCash("增加1分", 10),
            new AddCash("增加1角", 10),
            new AddCash("增加1元", 100),
            new AddCash("增加10元", 10 * 100),
            new AddCash("增加100元", 100 * 100),
            new AddCash("增加1000元", 1000 * 100),
            new AddCash("增加1万元", 10000 * 100),
            new AddCash("增加10万元", 10 * 10000 * 100),
            new AddCash("增加100万元", 100 * 10000 * 100),
            new AddCash("增加1000万元", 1000 * 10000 * 100),
        ];
    }

    private List<ExecuteItem> GetOrCreatePlayerTeleportMenu()
    {
        return
        [
            new GetPlayerCoordinate("显示当前玩家的坐标"),
            new ShowMapMarkPointValue("显示标记点坐标"),
            new TeleportToMarker("标记点"),
            new TeleportCheckpoint("传送到当前任务检查点"),
            new SubMenu("传送常用地点", GetOrCreateTeleportNormalPointMenu),
            new SubMenu("传送恐龙头骨", GetOrCreateTeleportKongLongMenu),
            new SubMenu("传送碎尸凶手", GetOrCreateTeleportMurderMenu),
            new SubMenu("石雕", GetOrCreateTeleportRockMenu),
            new SubMenu("捕梦网", GetOrCreateTeleportNightmareWebMenu),
            new SubMenu("传说动物", GetOrCreateTeleportLegendAnimalsMenu),
            new SubMenu("传说鱼", GetOrCreateTeleportLegendFishsMenu),
            new SubMenu("饰品材料", GetOrCreateTeleportLittleThingMenu),
            new SubMenu("兴趣点", GetOrCreateTeleportInterestMenu),
            new SubMenu("藏宝图", GetOrCreateTeleportTreasureMenu),
            new SubMenu("香烟卡", GetOrCreateTeleportCigaretteMenu),
            new SubMenu("帮派老巢", GetOrCreateTeleportGangsMenu),
            new SubMenu("棚屋", GetOrCreateTeleportCabinMenu),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportNormalPointMenu()
    {
        return
        [
            new Teleport("马掌望台", new(-90.81644f, -4.823212f, 95f)),
            new Teleport("科尔特", new(-1371.6590f, 2388.5073f, 307.7218f)),
            new Teleport("瓦伦丁", new(-213.152496f, 691.802979f, 112.37100f)),
            new Teleport("草莓镇", new(-1725.22143f, -418.11560f, 153.55740f)),
            new Teleport("罗兹", new(1282.707520f, -1275.7485f, 74.945099f)),
            new Teleport("圣丹尼斯", new(2336.584961f, -1106.2358f, 44.737598f)),
            new Teleport("翡翠牧场", new(1332.332642f, 300.425110f, 86.306297f)),
            new Teleport("墨西哥", new(-5311.2583f, -4612.00f, -10.63389f)),
            new Teleport("瓜玛岛", new(1315.66381f, -6815.48f, 42.377101f)),
            new Teleport("安尼斯堡", new(2898.593994f, 1239.85253f, 44.073299f)),
            new Teleport("瓦匹提印第安保留地", new(538.738525f, 2217.46557f, 240.23280f)),
            new Teleport("屠夫溪", new(2552.203613f, 835.510010f, 81.183098f)),
            new Teleport("黑水镇", new(-798.338379f, -1238.9395f, 43.537899f)),
            new Teleport("比彻之愿", new(-1653.19738f, -1448.8156f, 82.503502f)),
            new Teleport("卡利加庄园", new(1705.509888f, -1386.3237f, 42.884998f)),
            new Teleport("布雷斯韦特", new(1011.190674f, -1661.6768f, 45.918301f)),
            new Teleport("范霍恩贸易站", new(2982.234863f, 445.724915f, 51.491501f)),
            new Teleport("康沃尔煤油焦油厂", new(437.7247920f, 494.582092f, 107.67649f)),
            new Teleport("叉角羚牧场", new(-2616.57714f, 519.256775f, 144.10809f)),
            new Teleport("曼萨尼塔贸易站", new(-1977.98754f, -1545.6749f, 112.87020f)),
            new Teleport("拉格拉斯", new(2111.099121f, -662.25317f, 41.259899f)),
            new Teleport("犰狳镇", new(-3622.65527f, -2586.5795f, -15.36900f)),
            new Teleport("风滚草镇", new(-5382.39453f, -2940.1596f, 1.582700f)),
            new Teleport("麦克法兰牧场", new(-2296.26318f, -2454.4101f, 60.969898f)),
            new Teleport("本尼迪克特角", new(-5269.60400f, -3411.0588f, -23.15930f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportKongLongMenu()
    {
        return
        [
            new Teleport("恐龙头骨01", new(284.122f, -436.580f, 92.780f)),
            new Teleport("恐龙头骨02", new(441.604f, -164.388f, 120.202f)),
            new Teleport("恐龙头骨03", new(365.838f, -15.571f, 100.143f)),
            new Teleport("恐龙头骨04", new(916.972f, -240.939f, 87.068f)),
            new Teleport("恐龙头骨05", new(861.201f, -434.488f, 82.912f)),
            new Teleport("恐龙头骨06", new(1638.064f, 807.094f, 143.256f)),
            new Teleport("恐龙头骨07", new(2343.068f, 1101.177f, 101.134f)),
            new Teleport("恐龙头骨08", new(2802.934f, 729.209f, 75.360f)),
            new Teleport("恐龙头骨09", new(2788.911f, 1840.263f, 152.063f)),
            new Teleport("恐龙头骨10", new(2069.786f, 1707.018f, 164.271f)),
            new Teleport("恐龙头骨11", new(1592.356f, 2036.693f, 323.366f)),
            new Teleport("恐龙头骨12", new(1351.405f, 1451.079f, 233.185f)),
            new Teleport("恐龙头骨13", new(729.836f, 2024.498f, 258.937f)),
            new Teleport("恐龙头骨14", new(443.698f, 1618.781f, 207.087f)),
            new Teleport("恐龙头骨15", new(149.877f, 1585.234f, 171.427f)),
            new Teleport("恐龙头骨16", new(-143.228f, 1160.141f, 160.694f)),
            new Teleport("恐龙头骨17", new(-572.100f, 956.985f, 86.674f)),
            new Teleport("恐龙头骨18", new(-609.825f, 852.530f, 111.772f)),
            new Teleport("恐龙头骨19", new(-965.012f, 122.023f, 68.415f)),
            new Teleport("恐龙头骨20", new(-1518.049f, 743.239f, 126.147f)),
            new Teleport("恐龙头骨21", new(-2391.417f, 325.493f, 202.048f)),
            new Teleport("恐龙头骨22", new(-2313.567f, -14.910f, 255.391f)),
            new Teleport("恐龙头骨23", new(-3044.031f, -2286.381f, 47.098f)),
            new Teleport("恐龙头骨24", new(-2693.683f, -3193.016f, -8.250f)),
            new Teleport("恐龙头骨25", new(-3572.356f, -3605.809f, 20.898f)),
            new Teleport("恐龙头骨26", new(-4438.817f, -3664.604f, 56.507f)),
            new Teleport("恐龙头骨27", new(-4210.900f, -2884.329f, 10.848f)),
            new Teleport("恐龙头骨28", new(-4437.403f, -2217.694f, 39.040f)),
            new Teleport("恐龙头骨29", new(-5394.183f, -3053.180f, 11.515f)),
            new Teleport("恐龙头骨30", new(-5278.878f, -2692.815f, 15.377f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportRockMenu()
    {
        return
        [
            new Teleport("石雕01", new(-1638.178f, 1302.668f, 360.941f)),
            new Teleport("石雕02", new(-234.008f, 1795.186f, 197.796f)),
            new Teleport("石雕03", new(419.202f, 1639.515f, 194.730f)),
            new Teleport("石雕04", new(-229.108f, 1329.472f, 170.121f)),
            new Teleport("石雕05", new(-2585.750f, -440.023f, 142.897f)),
            new Teleport("石雕06", new(-1890.746f, -52.491f, 275.482f)),
            new Teleport("石雕07", new(-423.320f, -250.542f, 78.601f)),
            new Teleport("石雕08", new(1323.383f, 962.392f, 154.185f)),
            new Teleport("石雕09", new(2679.078f, 1699.374f, 131.434f)),
            new Teleport("石雕10", new(2468.853f, 965.333f, 79.248f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportMurderMenu()
    {
        return
        [
            new Teleport("碎尸凶手地图01", new(-165.475f, 497.630f, 106.615f)),
            new Teleport("碎尸凶手地图02", new(-1419.427f, 236.071f, 98.972f)),
            new Teleport("碎尸凶手地图03", new(1443.570f, -1952.367f, 52.906f)),
            new Teleport("碎尸凶手地老巢", new(-607.669f, 520.501f, 96.551f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportNightmareWebMenu()
    {
        return
        [
            new Teleport("捕梦网01", new(2550.196f, 1623.210f, 91.210f)),
            new Teleport("捕梦网02", new(2491.805f, 1376.899f, 105.104f)),
            new Teleport("捕梦网03", new(2657.577f, 1284.620f, 117.914f)),
            new Teleport("捕梦网04", new(2575.841f, 1162.385f, 157.272f)),
            new Teleport("捕梦网05", new(2341.621f, 845.415f, 81.845f)),
            new Teleport("捕梦网06", new(1698.296f, 719.768f, 122.863f)),
            new Teleport("捕梦网07", new(-550.434f, 556.893f, 102.973f)),
            new Teleport("捕梦网08", new(-541.444f, 256.270f, 44.008f)),
            new Teleport("捕梦网09", new(-525.031f, -277.502f, 62.238f)),
            new Teleport("捕梦网10", new(108.601f, 640.406f, 125.329f)),
            new Teleport("捕梦网11", new(-22.797f, 218.957f, 108.751f)),
            new Teleport("捕梦网12", new(716.029f, 21.782f, 152.884f)),
            new Teleport("捕梦网13", new(1266.344f, 529.329f, 88.219f)),
            new Teleport("捕梦网14", new(1986.943f, -208.964f, 50.193f)),
            new Teleport("捕梦网15", new(1625.593f, -1.785f, 86.686f)),
            new Teleport("捕梦网16", new(1563.893f, -220.677f, 82.643f)),
            new Teleport("捕梦网17", new(-942.201f, 1013.019f, 196.751f)),
            new Teleport("捕梦网18", new(-492.188f, 1356.841f, 205.624f)),
            new Teleport("捕梦网19", new(296.948f, 1793.614f, 196.075f)),
            new Teleport("捕梦网20", new(1887.239f, 1925.985f, 248.257f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportLegendAnimalsMenu()
    {
        return
        [
            new Teleport("传说海狸", new(2416.586f, 605.480f, 68.278f)),
            new Teleport("传说灰熊", new(1497.030f, 1692.737f, 140.994f)),
            new Teleport("传说大角羊", new(-917.163f, 818.100f, 123.240f)),
            new Teleport("传说野猪", new(2435.821f, -254.188f, 42.319f)),
            new Teleport("传说公鹿", new(-2540.851f, 10.567f, 170.831f)),
            new Teleport("传说郊狼", new(922.865f, -591.786f, 86.926f)),
            new Teleport("传说麋鹿", new(609.269f, 1460.449f, 190.899f)),
            new Teleport("传说狐狸", new(1310.744f, -991.527f, 69.352f)),
            new Teleport("传说驼鹿", new(2766.626f, 2291.065f, 158.555f)),
            new Teleport("传说白野牛", new(-1689.821f, 1740.955f, 236.379f)),
            new Teleport("传说狼", new(223.718f, 1796.052f, 197.921f)),
            new Teleport("传说黑豹", new(1543.004f, -1820.628f, 53.061f)),
            new Teleport("传说短吻鳄", new(2162.121f, -770.329f, 41.170f)),
            new Teleport("传说美洲狮", new(-5941.104f, -3011.755f, -2.676f)),
            new Teleport("传说叉角羚", new(-3861.282f, -3614.991f, 44.376f)),
            new Teleport("传说野牛", new(-1816.490f, -2670.308f, 65.386f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportLegendFishsMenu()
    {
        return
        [
            new Teleport("传说硬头鳟", new(2856.104f, 2328.561f, 157.299f)),
            new Teleport("传说河鲈", new(2354.116f, 922.686f, 73.787f)),
            new Teleport("传说长吻雀鳝", new(2242.516f, -705.403f, 40.251f)),
            new Teleport("传说北美狗鱼", new(3037.672f, 409.201f, 42.623f)),
            new Teleport("传说大头鲶鱼", new(3181.573f, -719.835f, 41.571f)),
            new Teleport("传说湖鲟", new(2119.616f, -1578.210f, 40.250f)),
            new Teleport("传说蓝鳃太阳鱼", new(751.265f, -1556.494f, 40.205f)),
            new Teleport("传说暗色狗鱼", new(-498.104f, -169.430f, 41.518f)),
            new Teleport("传说红鲑鱼", new(-1713.309f, 1598.284f, 235.291f)),
            new Teleport("传说小口黑鲈", new(-2363.152f, -466.615f, 140.766f)),
            new Teleport("传说岩钝鲈", new(-2577.244f, -1419.136f, 145.843f)),
            new Teleport("传说红鳍带纹鱼", new(-1812.095f, -2440.194f, 41.963f)),
            new Teleport("传说大口黑鲈", new(-3082.550f, -3375.581f, -17.035f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportLittleThingMenu()
    {
        return
        [
            new Teleport("钴化木", new(-1954.107f, 1872.228f, 247.469f)),
            new Teleport("鲍鱼壳碎片", new(1357.617f, -1248.401f, 79.946f)),
            new Teleport("鹰爪饰品", new(-1852.640f, 2313.716f, 348.812f)),
            new Teleport("猫眼饰品", new(662.208f, -1829.757f, 43.792f)),
            new Teleport("鲨鱼牙饰品", new(3586.177f, 1414.938f, 42.135f)),
            new Teleport("龟壳饰品", new(-5994.585f, -3222.430f, -20.728f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportInterestMenu()
    {
        return
        [
            new Teleport("微型教堂", new (2413.716f, -738.703f, 42.082f)),
            new Teleport("博尔格林地", new(1514.522f, -1801.751f, 54.227f)),
            new Teleport("废弃教堂", new(1592.934f, -1848.549f, 54.173f)),
            new Teleport("格雷家的秘密", new(1773.131f, -1359.915f, 45.180f)),
            new Teleport("布雷斯韦特家的秘密", new(895.424f, -1970.370f, 44.067f)),
            new Teleport("小屋里的画", new(1706.849f, -1005.482f, 43.468f)),
            new Teleport("普莱森斯", new(1727.365f, -417.906f, 47.924f)),
            new Teleport("枯萎的手臂", new(2022.809f, -1708.960f, 41.550f)),
            new Teleport("留声机", new(2308.222f, -330.502f, 41.899f)),
            new Teleport("废弃贸易站", new(2445.545f, 2101.283f, 173.388f)),
            new Teleport("火灾遗迹", new(-261.623f, 108.074f, 62.024f)),
            new Teleport("化石人", new(2150.022f, 1918.876f, 194.617f)),
            new Teleport("人造变异体", new(2783.011f, 536.230f, 71.290f)),
            new Teleport("陨石屋", new (2476.576f, 1996.980f, 168.286f)),
            new Teleport("陨石", new (2290.139f, 2081.695f, 200.571f)),
            new Teleport("石油钻井架", new (369.268f, -13.946f, 108.160f)),
            new Teleport("古墓", new (2396.226f, 1682.342f, 97.316f)),
            new Teleport("旧世界文字", new (3220.915f, 1464.034f, 53.076f)),
            new Teleport("登记岩", new (706.241f, 425.660f, 108.465f)),
            new Teleport("蛇形土丘", new (2704.793f, 434.973f, 88.189f)),
            new Teleport("洞穴壁画", new (-159.441f, 1598.859f, 178.581f)),
            new Teleport("贸易站", new (189.455f, -414.281f, 87.737f)),
            new Teleport("路标树 I", new (2134.405f, 1070.963f, 121.978f)),
            new Teleport("路标树 II", new (2151.690f, 1123.232f, 129.221f)),
            new Teleport("路标树 III", new (2209.995f, 1135.410f, 140.070f)),
            new Teleport("路标树 IV", new (2251.075f, 1197.623f, 120.731f)),
            new Teleport("扭曲树", new (944.511f, 240.706f, 126.745f)),
            new Teleport("木桶骑手", new (548.061f, 1793.277f, 129.257f)),
            new Teleport("被毁的坟墓", new (-989.248f, 1692.002f, 243.641f)),
            new Teleport("悬崖人脸", new (1261.023f, 1295.106f, 217.122f)),
            new Teleport("冰冻拓荒者", new (-1620.941f, 1353.091f, 356.258f)),
            new Teleport("猛犸象", new (-1730.587f, 2192.419f, 293.004f)),
            new Teleport("冥想僧侣", new (1026.979f, 1576.955f, 361.866f)),
            new Teleport("神秘山地小屋", new (744.770f, 1828.948f, 238.042f)),
            new Teleport("奇异雕像", new (829.697f, 1922.195f, 259.314f)),
            new Teleport("马戏团马车", new (-1759.981f, -1624.806f, 91.680f)),
            new Teleport("鲸骨", new (-2778.636f, -431.163f, 176.168f)),
            new Teleport("飞行器", new (-2566.536f, 758.068f, 153.708f)),
            new Teleport("巨人遗骸", new (-1915.120f, -29.187f, 288.342f)),
            new Teleport("隐居女人", new (-2537.824f, 1167.988f, 225.040f)),
            new Teleport("隐藏隧道", new (-2661.143f, 690.401f, 183.740f)),
            new Teleport("原住民墓葬", new (-2584.364f, -90.117f, 168.309f)),
            new Teleport("方尖碑", new (-2935.672f, -142.047f, 199.148f)),
            new Teleport("异教仪式", new (-2903.169f, -256.247f, 186.226f)),
            new Teleport("树中面孔", new (-2691.589f, -406.527f, 147.324f)),
            new Teleport("圆锥棚屋", new (-2693.371f, -1500.532f, 151.474f)),
            new Teleport("坠毁飞艇", new (-4348.087f, -2603.858f, -0.525f)),
            new Teleport("驴夫人", new (-3815.916f, -2984.511f, -5.938f)),
            new Teleport("耶稣会传教士", new (-6316.251f, -3466.564f, -10.728f)),
            new Teleport("抹香鲸骨", new (-4688.349f, -3421.291f, 17.445f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasureMenu()
    {
        return
        [
            new Teleport("奇克藏宝图", new (1444.785f, 898.291f, 122.505f)),
            new SubMenu("杰克霍尔帮藏宝图", GetOrCreateTeleportTreasure1Menu),
            new SubMenu("剧毒路线藏宝图", GetOrCreateTeleportTreasure2Menu),
            new SubMenu("撕裂地图藏宝图", GetOrCreateTeleportTreasure3Menu),
            new SubMenu("危险重重藏宝图", GetOrCreateTeleportTreasure4Menu),
            new SubMenu("财富地标藏宝图", GetOrCreateTeleportTreasure5Menu),
            new SubMenu("元素踪迹藏宝图", GetOrCreateTeleportTreasure6Menu),
            new SubMenu("亡者之财藏宝图(标准版无法开启)", GetOrCreateTeleportTreasure7Menu),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure1Menu()
    {
        return
        [
            new Teleport("第2章，陌生人任务金光闪闪", new (-576.845f, -341.669f, 82.382f)),
            new Teleport("藏宝图2", new (-367.130f, 300.770f, 89.319f)),
            new Teleport("藏宝图3", new (131.076f, 1827.725f, 200.343f)),
            new Teleport("宝藏", new (1618.122f, 1487.375f, 146.343f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure2Menu()
    {
        return
        [
            new Teleport("藏宝图1", new (-948.002f, 2170.760f, 342.088f)),
            new Teleport("藏宝图2", new (1099.132f, -648.230f, 97.844f)),
            new Teleport("藏宝图3", new (2675.585f, 424.858f, 83.263f)),
            new Teleport("宝藏1", new (2320.344f, 1048.715f, 71.105f)),
            new Teleport("宝藏2", new (2315.472f, 1052.381f, 67.380f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure3Menu()
    {
        return
        [
            new Teleport("藏宝图1", new (-2531.280f, 1174.168f, 225.961f)),
            new Teleport("藏宝图2", new (3028.539f, 1776.157f, 84.134f)),
            new Teleport("宝藏", new (-4394.985f, -2159.574f, 48.299f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure4Menu()
    {
        return
        [
            new Teleport("完成第3章主线新兴的南方,随机任务或者黑市购买", new (1417.209f, 271.712f, 89.521f)),
            new Teleport("藏宝图2", new (-1045.984f, 420.346f, 47.464f)),
            new Teleport("藏宝图3", new (-949.273f, 1633.977f, 245.493f)),
            new Teleport("宝藏", new (415.968f, 1603.575f, 185.695f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure5Menu()
    {
        return
        [
            new Teleport("藏宝图1", new (-2937.815f, -138.676f, 198.770f)),
            new Teleport("藏宝图2", new (2414.474f, -739.068f, 45.087f)),
            new Teleport("藏宝图3", new (744.646f, 1818.130f, 241.198f)),
            new Teleport("藏宝图4", new (1499.007f, -1836.010f, 57.109f)),
            new Teleport("宝藏", new (-2155.188f, 78.510f, 310.890f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure6Menu()
    {
        return
        [
            new Teleport("藏宝图1，吊着的尸体身上", new (-6325.248f, -3673.375f, -12.574f)),
            new Teleport("藏宝图2", new (-2774.463f, -3209.442f, -7.809f)),
            new Teleport("藏宝图3", new (-5216.098f, -3442.536f, -14.560f)),
            new Teleport("宝藏", new (-3309.522f, -2839.865f, -5.992f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportTreasure7Menu()
    {
        return
        [
            new Teleport("藏宝图1", new (-323.746f, -150.028f, 51.078f)),
            new Teleport("藏宝图2", new (2326.760f, -1514.528f, 42.156f)),
            new Teleport("宝藏", new (2700.545f, -1059.624f, 48.095f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCabinMenu()
    {
        return
        [
            new Teleport("多德悬崖小屋", new (-154.584f, 1487.351f, 116.167f)),
            new Teleport("巴约尔边缘", new (1710.059f, -1001.688f, 43.403f)),
            new Teleport("熊爪营地", new (-2072.731f, -1895.814f, 112.938f)),
            new Teleport("克劳森歇脚处", new (-693.130f, 1041.745f, 134.851f)),
            new Teleport("小龙虾威利斯", new (2085.625f, -1821.047f, 42.934f)),
            new Teleport("多明山脊棚屋", new (-1958.308f, 2160.009f, 327.173f)),
            new Teleport("费尔韦尔棚屋", new (1589.272f, 2194.433f, 324.187f)),
            new Teleport("哈尼的伯特利", new (1468.584f, 804.947f, 100.252f)),
            new Teleport("莱诺拉观景小屋", new (-1724.123f, -87.521f, 181.708f)),
            new Teleport("玛莎的斯温小屋", new (1980.459f, 1195.352f, 171.004f)),
            new Teleport("老哈里沼泽棚屋", new (1385.546f, -2075.536f, 52.275f)),
            new Teleport("老路高地", new (1184.027f, -101.504f, 94.475f)),
            new Teleport("奥斯曼树林", new (1887.611f, 296.257f, 76.833f)),
            new Teleport("罗巴德农场", new (1136.944f, -976.179f, 69.369f)),
            new Teleport("雪原棚屋", new (-2106.206f, 1840.886f, 255.366f)),
            new Teleport("维特回声", new (-2369.317f, 469.490f, 132.260f)),
            new Teleport("牧羊人高地小屋,尾声阶段可进入", new (-1574.532f, 209.912f, 111.443f)),
            new Teleport("山脊景观小屋,尾声第一部分后可进入", new (1803.296f, 490.798f, 109.938f)),
            new Teleport("阿吉尔高地,尾声第一部分后可进入", new (1430.452f, -1578.732f, 70.085f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigaretteMenu()
    {
        return
        [
            new SubMenu("名震黑白", GetOrCreateTeleportCigarette01Menu),
            new SubMenu("艺术大师", GetOrCreateTeleportCigarette02Menu),
            new SubMenu("美国风光", GetOrCreateTeleportCigarette03Menu),
            new SubMenu("珠玉璧人", GetOrCreateTeleportCigarette04Menu),
            new SubMenu("北美野植", GetOrCreateTeleportCigarette05Menu),
            new SubMenu("文艺群星", GetOrCreateTeleportCigarette06Menu),
            new SubMenu("北美动物", GetOrCreateTeleportCigarette07Menu),
            new SubMenu("奇妙旅途", GetOrCreateTeleportCigarette08Menu),
            new SubMenu("世界冠军", GetOrCreateTeleportCigarette09Menu),
            new SubMenu("神奇发明", GetOrCreateTeleportCigarette10Menu),
            new SubMenu("名驹鉴赏", GetOrCreateTeleportCigarette11Menu),
            new SubMenu("美国名流", GetOrCreateTeleportCigarette12Menu),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette01Menu()
    {
        return
        [
            new Teleport("弗兰克·赫克", new (-240.984f, 818.552f, 123.558f)),
            new Teleport("奥蒂斯·米勒帮", new (-16.253f, 1233.212f, 173.274f)),
            new Teleport("杰克·霍尔帮", new (-423.910f, 1733.632f, 216.558f)),
            new Teleport("屠夫兄弟", new (2557.095f, 768.169f, 78.274f)),
            new Teleport("弗拉科·埃尔南德斯", new (1289.656f, -1296.288f, 81.975f)),
            new Teleport("斯利姆·格兰特", new (1589.594f, 2195.518f, 324.086f)),
            new Teleport("兰登·里基茨", new (-3648.239f, -2633.123f, -13.823f)),
            new Teleport("黑衣美人", new (-724.589f, -1254.363f, 44.734f)),
            new Teleport("比利·米德奈特", new (-5423.154f, -2973.487f, 13.045f)),
            new Teleport("埃米特·格兰杰", new (2496.740f, -421.284f, 44.373f)),
            new Teleport("“小鬼”吉姆·卡洛威", new (2701.607f, -1060.200f, 48.095f)),
            new Teleport("巴特·洛夫", new (-2176.190f, 715.392f, 122.621f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette02Menu()
    {
        return
        [
            new Teleport("伊迪丝·科琳", new (1043.366f, -1826.597f, 48.494f)),
            new Teleport("埃尔西·露丝", new (-1819.460f, -371.881f, 166.497f)),
            new Teleport("W·G·霍伊特", new (1464.211f, 812.909f, 100.986f)),
            new Teleport("奥尔德斯·布拉姆利", new (-803.724f, -1498.016f, 63.500f)),
            new Teleport("普雷斯顿·T·斯蒂芬森", new (2920.270f, 1378.669f, 56.226f)),
            new Teleport("艾夫林·米勒", new (-973.240f, -1266.350f, 52.370f)),
            new Teleport("斯利克·赫顿", new (2828.343f, 279.733f, 51.086f)),
            new Teleport("劳伦斯·卡尔森", new (2838.302f, -1249.571f, 47.577f)),
            new Teleport("莫德·德兰西小姐", new (2311.074f, -330.262f, 44.535f)),
            new Teleport("查尔斯·夏特奈", new (-384.033f, 919.053f, 118.515f)),
            new Teleport("乔治·迪克西", new (1122.675f, 488.600f, 97.284f)),
            new Teleport("理查德·麦卡洛", new (2608.329f, -1035.338f, 44.825f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette03Menu()
    {
        return
        [
            new Teleport("纽约", new (1832.893f, -1423.261f, 43.840f)),
            new Teleport("圣丹尼斯", new (2764.637f, -1392.360f, 46.289f)),
            new Teleport("黑水镇", new (-833.269f, -1285.391f, 53.572f)),
            new Teleport("犰狳镇", new (-3740.869f, -2587.365f, -13.983f)),
            new Teleport("里奥布拉沃", new (-321.283f, -331.709f, 102.442f)),
            new Teleport("格里兹里", new (-3552.762f, -3010.675f, 11.821f)),
            new Teleport("旧金山", new (2465.630f, 276.862f, 78.341f)),
            new Teleport("高树", new (-331.425f, -366.340f, 88.099f)),
            new Teleport("瓦伦丁", new (-181.226f, 632.617f, 114.090f)),
            new Teleport("芝加哥", new (1453.690f, 288.074f, 104.515f)),
            new Teleport("罗兹", new (1302.461f, -1213.236f, 81.087f)),
            new Teleport("安尼斯堡", new (2846.729f, 1373.133f, 68.806f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette04Menu()
    {
        return
        [
            new Teleport("莱拉·丝特森", new (777.101f, 843.143f, 118.903f)),
            new Teleport("伊莎贝尔·巴洛", new (2452.328f, 2096.407f, 173.258f)),
            new Teleport("海蒂·兰特里", new (2473.154f, 1998.953f, 168.260f)),
            new Teleport("伊莎贝尔·斯坦迪什", new (2748.391f, 1321.276f, 69.941f)),
            new Teleport("莫德·恩格尔", new (498.913f, 627.297f, 111.705f)),
            new Teleport("萨迪·拉塞尔", new (-829.749f, -1348.482f, 43.594f)),
            new Teleport("杰拉尔丁·爱默生", new (-2224.209f, 738.862f, 127.744f)),
            new Teleport("艾格尼丝·盖恩", new (-1384.565f, 1153.854f, 225.047f)),
            new Teleport("詹妮·威利茨", new (2950.041f, 570.592f, 44.730f)),
            new Teleport("伊尔嘉·戈尔默", new (2734.303f, -1221.222f, 49.655f)),
            new Teleport("菲伊·德拉罗", new (-254.399f, 638.799f, 118.609f)),
            new Teleport("波林·亨德森", new (572.875f, 1689.049f, 187.630f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette05Menu()
    {
        return
        [
            new Teleport("金茶藨子", new (2261.023f, -762.529f, 42.878f)),
            new Teleport("蜂鸟鼠尾草", new (2714.343f, 711.498f, 79.044f)),
            new Teleport("夹竹桃鼠尾草", new (2730.569f, -1183.216f, 52.955f)),
            new Teleport("蓍草", new (2372.635f, -863.104f, 43.023f)),
            new Teleport("半边莲", new (2366.383f, -863.835f, 41.571f)),
            new Teleport("海榄雌木", new (1519.820f, 436.387f, 90.681f)),
            new Teleport("长叶松", new (2722.199f, 1309.380f, 73.742f)),
            new Teleport("沙漠蒲葵", new (-5621.159f, -2941.589f, 6.917f)),
            new Teleport("海岸红杉", new (-1764.437f, -436.257f, 155.223f)),
            new Teleport("金琥仙人掌", new (1825.253f, -1244.952f, 42.392f)),
            new Teleport("耀星花", new (-2370.280f, 476.881f, 132.228f)),
            new Teleport("卡罗莱纳羽扇豆", new (-5531.069f, -2950.272f, 2.651f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette06Menu()
    {
        return
        [
            new Teleport("劳伦斯·邓恩", new (1137.586f, -980.890f, 69.397f)),
            new Teleport("路易斯·杜兰德", new (2793.138f, 525.836f, 68.370f)),
            new Teleport("杰西·雷蒙德", new (-5512.467f, -2882.288f, -4.398f)),
            new Teleport("奥古斯塔·特雷姆洛", new (-2237.977f, 732.569f, 136.309f)),
            new Teleport("梅布尔·波特", new (2533.888f, -1288.445f, 49.218f)),
            new Teleport("罗宾·柯因斯基 观看五场演出，须解锁第四章“父权与梦想”", new (2553.748f, -1312.737f, 49.217f)),
            new Teleport("伊萨多·里德", new (-379.782f, 723.849f, 116.257f)),
            new Teleport("艾琳·格拉布", new (-2494.167f, -2429.905f, 60.600f)),
            new Teleport("内蒂·帕尔默", new (-349.505f, 700.492f, 117.673f)),
            new Teleport("吉姆·柯布", new (1260.802f, -403.655f, 97.608f)),
            new Teleport("米蒂·康斯托克", new (898.236f, 268.250f, 116.176f)),
            new Teleport("罗伯特·艾略特·帕琴", new (1292.542f, -1142.334f, 81.320f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette07Menu()
    {
        return
        [
            new Teleport("黑寡妇蜘蛛", new (-2369.223f, 474.321f, 132.229f)),
            new Teleport("寻血猎犬", new (1466.140f, -1722.837f, 62.242f)),
            new Teleport("蓝松鸦、雉鸡", new (2018.070f, 603.293f, 161.526f)),
            new Teleport("鲇鱼", new (2265.128f, -1217.125f, 42.219f)),
            new Teleport("珊瑚蛇", new (2249.641f, -787.212f, 44.182f)),
            new Teleport("石斑鱼", new (2091.630f, -611.000f, 41.861f)),
            new Teleport("大口黑鲈", new (344.610f, -664.402f, 42.817f)),
            new Teleport("山狮", new (2443.963f, 291.998f, 70.342f)),
            new Teleport("鹦鹉", new (1882.074f, -773.583f, 42.460f)),
            new Teleport("鳄龟", new (218.250f, 984.772f, 190.900f)),
            new Teleport("火鸡", new (2972.030f, 495.197f, 48.422f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette08Menu()
    {
        return
        [
            new Teleport("班轮", new (3021.865f, 1353.080f, 42.743f)),
            new Teleport("双桅帆船", new (3004.962f, 480.796f, 44.659f)),
            new Teleport("骆驼队", new (1345.826f, -1336.718f, 77.841f)),
            new Teleport("象车", new (-1767.166f, -370.279f, 163.131f)),
            new Teleport("羊车", new (1374.741f, 357.209f, 87.819f)),
            new Teleport("热气球", new (2797.549f, -1161.061f, 47.928f)),
            new Teleport("美国护卫舰", new (900.976f, -1792.913f, 43.080f)),
            new Teleport("水上演艺舫", new (2679.530f, -1563.567f, 45.970f)),
            new Teleport("捕鲸船", new (2843.547f, -1429.256f, 45.395f)),
            new Teleport("驿站马车", new (-1096.005f, -579.215f, 82.416f)),
            new Teleport("蒸汽机车", new (756.399f, -975.505f, 48.714f)),
            new Teleport("脚踏车", new (2481.600f, -1102.576f, 50.311f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette09Menu()
    {
        return
        [
            new Teleport("古典式摔跤手—珀西·伍德", new (2535.896f, 713.292f, 77.426f)),
            new Teleport("桌球手—艾德温·A·罗威 链球手—杰克·佩奇上尉", new (-686.541f, 1042.166f, 135.003f)),
            new Teleport("拳击手—西奥博瓦德·盖琴", new (1444.077f, 371.372f, 89.883f)),
            new Teleport("划桨手—H·T·斯洛克姆", new (2497.516f, -416.388f, 41.570f)),
            new Teleport("自行车手—R·S·哈洛顿", new (2238.742f, -148.172f, 46.960f)),
            new Teleport("走钢丝选手—E·D·尤因", new (1180.771f, -102.400f, 94.476f)),
            new Teleport("草地网球手—派西·希尔", new (2807.714f, -1064.612f, 46.495f)),
            new Teleport("举重运动员—威廉·斯莱彻", new (499.181f, 627.260f, 111.705f)),
            new Teleport("射鸽选手—艾德温·辛格利", new (2882.771f, 1386.151f, 84.014f)),
            new Teleport("溜冰手—费利克斯·霍利", new (-1020.087f, 1693.190f, 244.310f)),
            new Teleport("瓶状棍体操手—阿克塞尔·麦科马克", new (2646.813f, -1247.082f, 52.416f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette10Menu()
    {
        return
        [
            new Teleport("蒸汽机车，1814——乔治·史蒂芬森", new (1597.631f, -1841.036f, 58.516f)),
            new Teleport("相机，1814——约瑟夫·尼瑟福·尼埃普斯", new (2735.317f, -1131.868f, 54.328f)),
            new Teleport("电刑装置，1888——H·P·布朗、A·肯内利", new (-2177.477f, 722.740f, 126.201f)),
            new Teleport("打字机，1829——W·A·伯特", new (-956.090f, -1318.249f, 50.601f)),
            new Teleport("左轮手枪，1836——丹尼尔·巴克", new (2955.336f, 1318.921f, 44.754f)),
            new Teleport("电报，1837——塞缪尔·莫尔斯", new (2894.890f, 629.325f, 57.714f)),
            new Teleport("载人滑翔器，1885——查尔斯·金尼尔", new (1885.941f, -1342.608f, 42.509f)),
            new Teleport("炸药，1866——阿尔弗雷德·诺贝尔", new (1910.311f, -1863.609f, 43.128f)),
            new Teleport("圆筒留声机，1877——托马斯·爱迪生", new (-311.822f, 797.399f, 118.986f)),
            new Teleport("自动演奏钢琴，1881——爱德华·莱维奥克斯", new (2630.101f, -1232.096f, 54.192f)),
            new Teleport("电灯泡，1878——托马斯·爱迪生", new (2520.444f, 2290.718f, 176.631f)),
            new Teleport("钢笔，1884——刘易斯·沃特曼", new (1777.524f, -468.403f, 45.593f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette11Menu()
    {
        return
        [
            new Teleport("美国花马", new (1413.360f, -1285.278f, 78.220f)),
            new Teleport("阿帕卢萨马", new (2550.053f, -1573.803f, 45.969f)),
            new Teleport("安达卢西亚马", new (-626.674f, -73.517f, 82.852f)),
            new Teleport("美国标准种马、密苏里狐步马", new (1317.159f, -2279.214f, 50.518f)),
            new Teleport("北达科他马", new (1311.006f, -1354.674f, 78.027f)),
            new Teleport("阿尔登马", new (-1299.799f, 408.760f, 95.384f)),
            new Teleport("荷兰温血马", new (-820.889f, 354.517f, 98.078f)),
            new Teleport("土库曼马", new (1706.005f, 1509.517f, 147.521f)),
            new Teleport("匈牙利混种马", new (-3688.434f, -2563.482f, -13.557f)),
            new Teleport("美洲野马", new (-864.782f, 333.644f, 99.857f)),
            new Teleport("纯血马", new (1210.059f, -1282.645f, 76.409f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportCigarette12Menu()
    {
        return
        [
            new Teleport("费舍尔总统", new (1051.850f, -1119.940f, 67.883f)),
            new Teleport("哈丁总统", new (2143.856f, -630.599f, 42.580f)),
            new Teleport("莉莲·鲍威尔", new (1705.252f, -381.639f, 49.976f)),
            new Teleport("利维提克斯·康沃尔", new (-405.928f, 663.467f, 115.554f)),
            new Teleport("J·D·麦克奈特", new (1415.001f, -1400.219f, 82.148f)),
            new Teleport("路德·卡温顿", new (2274.837f, -1522.750f, 43.629f)),
            new Teleport("哈维·格里格斯", new (2367.847f, -1467.516f, 46.052f)),
            new Teleport("海丽特·比阿特丽斯·伍兹", new (2634.302f, -926.829f, 43.052f)),
            new Teleport("昆西·哈里斯将军", new (595.086f, 705.919f, 117.457f)),
            new Teleport("科尼利厄斯·帕尔默将军", new (1393.593f, -840.753f, 68.374f)),
            new Teleport("撒迪厄斯·沃克斯曼参议员", new (1621.845f, -362.641f, 75.897f)),
            new Teleport("阿尔弗雷德·麦卡利斯特总统", new (2090.754f, -1820.495f, 42.760f)),
        ];
    }

    private List<ExecuteItem> GetOrCreateTeleportGangsMenu()
    {
        return
        [
            new Teleport("六点小屋", new (-87.106f, 1239.191f, 168.173f)),
            new Teleport("谢迪贝莱", new (1815.064f, -1814.130f, 48.396f)),
            new Teleport("河狸洞窟前面", new (2360.441f, 1315.791f, 110.453f)),
            new Teleport("河狸洞窟后面", new (2282.499f, 1493.977f, 112.712f)),
            new Teleport("吊狗牧场", new (-2155.364f, 678.507f, 120.628f)),
            new Teleport("盗贼领地", new (-1413.752f, -2242.481f, 42.739f)),
            new Teleport("默瑟堡", new (-4156.626f, -3363.244f, 40.559f)),
        ];
    }

    private List<ExecuteItem> GetOrCreatePlayerChangeModelMenu(PedType type)
    {
        var items = new List<ExecuteItem>(64);
        foreach (var modelInfo in PedInfosOfType(type))
        {
            items.Add(new ChangePlayerModel(modelInfo.Name, modelInfo));
        }
        return items;
    }

    private List<ExecuteItem> GetOrCreatePlayerChangeModelAnimalMenu()
    {
        return
        [
            new SubMenu("变成马", () => GetOrCreatePlayerChangeModelMenu(PedType.Horse)),
            new SubMenu("变成狗", () => GetOrCreatePlayerChangeModelMenu(PedType.Dog)),
            new SubMenu("变成鱼", () => GetOrCreatePlayerChangeModelMenu(PedType.Fish)),
            new SubMenu("变成其他", () => GetOrCreatePlayerChangeModelMenu(PedType.OtherAnimal)),
            new SubMenu("变成传说动物", () => GetOrCreatePlayerChangeModelMenu(PedType.LegendaryAnimal)),
        ];
    }

    private List<ExecuteItem> GetOrCreatePlayerChangeModelHumanMenu()
    {
        return
        [
            new SubMenu("变成剧情人物", () => GetOrCreatePlayerChangeModelMenu(PedType.CutscenePerson)),
            new SubMenu("变成年轻男性", () => GetOrCreatePlayerChangeModelMenu(PedType.YoungMale)),
            new SubMenu("变成中年男性", () => GetOrCreatePlayerChangeModelMenu(PedType.MiddleMale)),
            new SubMenu("变成老年男性", () => GetOrCreatePlayerChangeModelMenu(PedType.OldMale)),
            new SubMenu("变成年轻女性", () => GetOrCreatePlayerChangeModelMenu(PedType.YoungFemale)),
            new SubMenu("变成中年女性", () => GetOrCreatePlayerChangeModelMenu(PedType.MiddleFemale)),
            new SubMenu("变成老年女性", () => GetOrCreatePlayerChangeModelMenu(PedType.OldFemale)),
            new SubMenu("变成其他人", () => GetOrCreatePlayerChangeModelMenu(PedType.Misc)),
        ];
    }

    private List<ExecuteItem> GetOrCreatePlayerChangeModelMenu()
    {
        return
        [
            new SubMenu("变成动物", GetOrCreatePlayerChangeModelAnimalMenu),
            new SubMenu("变成人", GetOrCreatePlayerChangeModelHumanMenu),
        ];
    }

    private List<ExecuteItem> GetOrCreatePedSpawnerMenu(PedType type)
    {
        var items = new List<ExecuteItem>(64);
        if (type == PedType.Horse)
        {
            items.Add(new SpawnHorseRandom("随机产生马匹"));
        }
        foreach (var modelInfo in PedInfosOfType(type))
        {
            items.Add(new SpawnPed(modelInfo.Name, modelInfo));
        }
        return items;
    }

    private List<ExecuteItem> GetOrCreateAnimalSpawnerMenu()
    {
        return
        [
            new SpawnAnimalRandom("随机生成动物"),
            new SubMenu("生成马", () => GetOrCreatePedSpawnerMenu(PedType.Horse)),
            new SubMenu("生成狗", () => GetOrCreatePedSpawnerMenu(PedType.Dog)),
            new SubMenu("生成鱼", () => GetOrCreatePedSpawnerMenu(PedType.Fish)),
            new SubMenu("生成其他动物", () => GetOrCreatePedSpawnerMenu(PedType.OtherAnimal)),
            new SubMenu("生成传说动物", () => GetOrCreatePedSpawnerMenu(PedType.LegendaryAnimal)),
        ];
    }

    private List<ExecuteItem> GetOrCreateHerbSpawnerMenu()
    {
        return
        [
            new SpawnHerbRandom("随机生成草药", null),
            new SubMenu("草药/花卉", () => GetOrCreateHerbCategoryMenu("草药/花卉", HerbCategory.Herb)),
            new SubMenu("浆果", () => GetOrCreateHerbCategoryMenu("浆果", HerbCategory.Berry)),
            new SubMenu("蘑菇", () => GetOrCreateHerbCategoryMenu("蘑菇", HerbCategory.Mushroom)),
            new SubMenu("兰花", () => GetOrCreateHerbCategoryMenu("兰花", HerbCategory.Orchid)),
            new SubMenu("蛋类", () => GetOrCreateHerbCategoryMenu("蛋类", HerbCategory.Egg)),
        ];
    }

    private List<ExecuteItem> GetOrCreateHerbCategoryMenu(string title, HerbCategory category)
    {
        var items = new List<ExecuteItem>(64)
        {
            new SpawnHerbRandom($"随机生成{title}", category),
        };
        foreach (var herb in HerbResources.Herbs.Where(h => h.Category == category).OrderBy(h => h.Name))
        {
            items.Add(new SpawnHerb(herb.Name, herb));
        }
        return items;
    }

    private List<ExecuteItem> GetOrCreateHumanSpawnerMenu()
    {
        return
        [
            new SpawnPedRandom("随机生成人物"),
            new SubMenu("生成剧情人物", () => GetOrCreatePedSpawnerMenu(PedType.CutscenePerson)),
            new SubMenu("生成年轻男性", () => GetOrCreatePedSpawnerMenu(PedType.YoungMale)),
            new SubMenu("生成中年男性", () => GetOrCreatePedSpawnerMenu(PedType.MiddleMale)),
            new SubMenu("生成老年男性", () => GetOrCreatePedSpawnerMenu(PedType.OldMale)),
            new SubMenu("生成年轻女性", () => GetOrCreatePedSpawnerMenu(PedType.YoungFemale)),
            new SubMenu("生成中年女性", () => GetOrCreatePedSpawnerMenu(PedType.MiddleFemale)),
            new SubMenu("生成老年女性", () => GetOrCreatePedSpawnerMenu(PedType.OldFemale)),
            new SubMenu("生成其他人物", () => GetOrCreatePedSpawnerMenu(PedType.Misc)),
        ];
    }
}
