namespace Player
{
	internal enum HerbCategory
	{
		Herb,
		Berry,
		Mushroom,
		Orchid,
		Egg,
	}

	internal readonly struct HerbInfo
	{
		public readonly string Name;
		/// <summary>Story-mode COMPOSITE_LOOTABLE_*_DEF (femga composites_list).</summary>
		public readonly string CompositeKey;
		public readonly HerbCategory Category;
		public readonly uint KnownHash;
		/// <summary>Offline consumable item key, e.g. CONSUMABLE_HERB_YARROW.</summary>
		public readonly string ConsumableKey;
		/// <summary>eHerbType name for COMPENDIUM_HERB_PICKED / Herbalist challenges.</summary>
		public readonly string HerbTypeKey;

		public HerbInfo(
			string name,
			string compositeKey,
			HerbCategory category,
			uint knownHash = 0,
			string consumableKey = null,
			string herbTypeKey = null)
		{
			Name = name;
			CompositeKey = compositeKey;
			Category = category;
			KnownHash = knownHash;
			ConsumableKey = consumableKey;
			HerbTypeKey = herbTypeKey;
		}
	}

	internal static class HerbResources
	{
		/// <summary>
		/// Offline/story composites that load reliably. New-Austin-only / stream-fail entries removed.
		/// </summary>
		public static readonly HerbInfo[] Herbs =
		[
			// Herbs / flowers / roots
			new("阿拉斯加参", "COMPOSITE_LOOTABLE_ALASKAN_GINSENG_ROOT_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_ALASKAN_GINSENG",
				herbTypeKey: "HERB_ALASKAN_GINSENG"),
			new("美洲参", "COMPOSITE_LOOTABLE_AMERICAN_GINSENG_ROOT_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_AMERICAN_GINSENG",
				herbTypeKey: "HERB_AMERICAN_GINSENG"),
			new("牛蒡根", "COMPOSITE_LOOTABLE_BURDOCK_ROOT_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_BURDOCK_ROOT",
				herbTypeKey: "HERB_BURDOCK_ROOT"),
			new("香蒲", "COMPOSITE_LOOTABLE_COMMON_BULRUSH_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_COMMON_BULRUSH",
				herbTypeKey: "HERB_COMMON_BULRUSH"),
			new("匍匐百里香", "COMPOSITE_LOOTABLE_CREEPING_THYME_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_CREEPING_THYME",
				herbTypeKey: "HERB_CREEPING_THYME"),
			new("鸦蒜", "COMPOSITE_LOOTABLE_CROWS_GARLIC_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_CROWS_GARLIC",
				herbTypeKey: "HERB_CROWS_GARLIC"),
			new("沙漠鼠尾草", "COMPOSITE_LOOTABLE_DESERT_SAGE_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_DESERT_SAGE",
				herbTypeKey: "HERB_DESERT_SAGE"),
			new("英国肉豆蔻衣", "COMPOSITE_LOOTABLE_ENGLISH_MACE_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_ENGLISH_MACE",
				herbTypeKey: "HERB_ENGLISH_MACE"),
			new("金藨子", "COMPOSITE_LOOTABLE_GOLDEN_CURRANT_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_GOLDEN_CURRANT",
				herbTypeKey: "HERB_GOLDEN_CURRANT"),
			new("蜂鸟鼠尾草", "COMPOSITE_LOOTABLE_HUMMINGBIRD_SAGE_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_HUMMINGBIRD_SAGE",
				herbTypeKey: "HERB_HUMMINGBIRD_SAGE"),
			// Prefer interactable DEF — non-interactable can stream the wrong plant (半边莲).
			new("半边莲", "COMPOSITE_LOOTABLE_INDIAN_TOBACCO_INTERACTABLE_DEF", HerbCategory.Herb,
				knownHash: 0xF8489D4C,
				consumableKey: "CONSUMABLE_HERB_INDIAN_TOBACCO",
				herbTypeKey: "HERB_INDIAN_TOBACCO"),
			new("乳草", "COMPOSITE_LOOTABLE_MILKWEED_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_MILKWEED",
				herbTypeKey: "HERB_MILKWEED"),
			new("夹竹桃鼠尾草", "COMPOSITE_LOOTABLE_OLEANDER_SAGE_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_OLEANDER_SAGE",
				herbTypeKey: "HERB_OLEANDER_SAGE"),
			new("牛至", "COMPOSITE_LOOTABLE_OREGANO_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_OREGANO",
				herbTypeKey: "HERB_OREGANO"),
			new("草原罂粟", "COMPOSITE_LOOTABLE_PRAIRIE_POPPY_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_PRAIRIE_POPPY",
				herbTypeKey: "HERB_PRAIRIE_POPPY"),
			new("红鼠尾草", "COMPOSITE_LOOTABLE_RED_SAGE_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_RED_SAGE",
				herbTypeKey: "HERB_RED_SAGE"),
			new("盐灌木", "COMPOSITE_LOOTABLE_SALTBUSH_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_SALTBUSH",
				herbTypeKey: "HERB_SALTBUSH"),
			new("紫雪花", "COMPOSITE_LOOTABLE_VIOLET_SNOWDROP_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_VIOLET_SNOWDROP",
				herbTypeKey: "HERB_VIOLET_SNOWDROP"),
			new("野生胡萝卜", "COMPOSITE_LOOTABLE_WILD_CARROT_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_WILD_CARROTS",
				herbTypeKey: "HERB_WILD_CARROTS"),
			new("野生小白菊", "COMPOSITE_LOOTABLE_WILD_FEVERFEW_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_WILD_FEVERFEW",
				herbTypeKey: "HERB_WILD_FEVERFEW"),
			new("野生薄荷", "COMPOSITE_LOOTABLE_WILD_MINT_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_WILD_MINT",
				herbTypeKey: "HERB_WILD_MINT"),
			new("蓍草", "COMPOSITE_LOOTABLE_YARROW_DEF", HerbCategory.Herb,
				consumableKey: "CONSUMABLE_HERB_YARROW",
				herbTypeKey: "HERB_YARROW"),

			// Berries
			new("黑莓", "COMPOSITE_LOOTABLE_BLACK_BERRY_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_BLACK_BERRY",
				herbTypeKey: "HERB_BLACK_BERRY"),
			new("黑藨子", "COMPOSITE_LOOTABLE_BLACK_CURRANT_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_BLACK_CURRANT",
				herbTypeKey: "HERB_BLACK_CURRANT"),
			new("常绿越橘", "COMPOSITE_LOOTABLE_EVERGREEN_HUCKLEBERRY_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_EVERGREEN_HUCKLEBERRY",
				herbTypeKey: "HERB_EVERGREEN_HUCKLEBERRY"),
			new("红树莓", "COMPOSITE_LOOTABLE_RED_RASPBERRY_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_RED_RASPBERRY",
				herbTypeKey: "HERB_RED_RASPBERRY"),
			new("冬青浆果", "COMPOSITE_LOOTABLE_WINTERGREEN_BERRY_DEF", HerbCategory.Berry,
				consumableKey: "CONSUMABLE_HERB_WINTERGREEN_BERRY",
				herbTypeKey: "HERB_WINTERGREEN_BERRY"),

			// Mushrooms
			new("牛肝菌", "COMPOSITE_LOOTABLE_BAY_BOLETE_DEF", HerbCategory.Mushroom,
				consumableKey: "CONSUMABLE_HERB_BAY_BOLETE",
				herbTypeKey: "HERB_BAY_BOLETE"),
			new("鸡油菌", "COMPOSITE_LOOTABLE_CHANTERELLES_DEF", HerbCategory.Mushroom,
				consumableKey: "CONSUMABLE_HERB_CHANTERELLES",
				herbTypeKey: "HERB_CHANTERELLES"),
			new("高大环柄菇", "COMPOSITE_LOOTABLE_PARASOL_MUSHROOM_DEF", HerbCategory.Mushroom,
				consumableKey: "CONSUMABLE_HERB_PARASOL_MUSHROOM",
				herbTypeKey: "HERB_PARASOL_MUSHROOM"),
			new("羊头菌", "COMPOSITE_LOOTABLE_RAMS_HEAD_DEF", HerbCategory.Mushroom,
				consumableKey: "CONSUMABLE_HERB_RAMS_HEAD",
				herbTypeKey: "HERB_RAMS_HEAD"),

			// Orchids
			new("阿库纳之星兰", "COMPOSITE_LOOTABLE_ORCHID_ACUNA_STAR_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_ACUNAS_STAR_ORCHID"),
			new("雪茄兰", "COMPOSITE_LOOTABLE_ORCHID_CIGAR_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_CIGAR_ORCHID"),
			new("蚌壳兰", "COMPOSITE_LOOTABLE_ORCHID_CLAM_SHELL_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_CLAMSHELL_ORCHID"),
			new("龙口兰", "COMPOSITE_LOOTABLE_ORCHID_DRAGONS_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_DRAGONS_MOUTH_ORCHID"),
			new("幽灵兰", "COMPOSITE_LOOTABLE_ORCHID_GHOST_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_GHOST_ORCHID"),
			new("夜之贵妇兰", "COMPOSITE_LOOTABLE_ORCHID_LADY_NIGHT_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_LADY_OF_NIGHT_ORCHID"),
			new("拖鞋兰", "COMPOSITE_LOOTABLE_ORCHID_LADY_SLIPPER_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_LADY_SLIPPER_ORCHID"),
			new("印第安拖鞋兰", "COMPOSITE_LOOTABLE_ORCHID_MOCCASIN_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_MOCCASIN_FLOWER_ORCHID"),
			new("夜香兰", "COMPOSITE_LOOTABLE_ORCHID_NIGHT_SCENTED_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_NIGHT_SCENTED_ORCHID"),
			new("皇后兰", "COMPOSITE_LOOTABLE_ORCHID_QUEENS_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_QUEENS_ORCHID"),
			new("鼠尾兰", "COMPOSITE_LOOTABLE_ORCHID_RAT_TAIL_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_RAT_TAIL_ORCHID"),
			new("麻雀兰", "COMPOSITE_LOOTABLE_ORCHID_SPARROWS_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_SPARROWS_EGG_ORCHID"),
			new("蜘蛛兰", "COMPOSITE_LOOTABLE_ORCHID_SPIDER_DEF", HerbCategory.Orchid,
				herbTypeKey: "HERB_SPIDER_ORCHID"),
			new("香子兰", "COMPOSITE_LOOTABLE_ORCHID_VANILLA_DEF", HerbCategory.Orchid,
				consumableKey: "CONSUMABLE_HERB_VANILLA_FLOWER",
				herbTypeKey: "HERB_VANILLA_FLOWER"),

			// Eggs
			new("鸭蛋×5", "COMPOSITE_LOOTABLE_DUCK_EGG_5_DEF", HerbCategory.Egg),
			new("鳄鱼蛋×3", "COMPOSITE_LOOTABLE_GATOR_EGG_3_DEF", HerbCategory.Egg),
			new("鳄鱼蛋×4", "COMPOSITE_LOOTABLE_GATOR_EGG_4_DEF", HerbCategory.Egg),
			new("鳄鱼蛋×5", "COMPOSITE_LOOTABLE_GATOR_EGG_5_DEF", HerbCategory.Egg),
			new("鹅蛋×4", "COMPOSITE_LOOTABLE_GOOSE_EGG_4_DEF", HerbCategory.Egg),
			new("潜鸟蛋×3", "COMPOSITE_LOOTABLE_LOON_EGG_3_DEF", HerbCategory.Egg),
			new("秃鹫蛋", "COMPOSITE_LOOTABLE_VULTURE_EGG_DEF", HerbCategory.Egg),
			new("秃鹫蛋变种", "COMPOSITE_LOOTABLE_VULTURE_EGG_VARIATION_01_DEF", HerbCategory.Egg),
		];
	}
}
