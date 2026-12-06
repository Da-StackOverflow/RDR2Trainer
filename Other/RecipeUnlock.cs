using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Other
{
	/// <summary>
	/// Unlocks pamphlet-gated craft recipes via RECIPE_*_01 flags and
	/// Global_1911914.f_1579 craft-UI bypass (same check as Learn All Recipes).
	/// Campfire meat cooking does not use these unlocks.
	/// </summary>
	internal static class RecipeUnlock
	{
		private const int FieldStride = 2;
		private const int AcquireCostFields = 64;
		private const int MaxUnlocks = 10;
		private const int GuidWords = 26;
		private const int TagCategoryPamphletGroup = 1697966752;

		private const int CraftUiGlobal = 1911914;
		private const int CraftAllRecipesOffset = 1579;
		private const int CraftRefreshOffset = 1580;

		internal static readonly string[] PamphletKeys =
		[
			"DOCUMENT_PAMPHLET_COVER_SCENT",
			"DOCUMENT_PAMPHLET_DYNAMITE_ARROW",
			"DOCUMENT_PAMPHLET_FIRE_ARROW",
			"DOCUMENT_PAMPHLET_IMPROVED_ARROW",
			"DOCUMENT_PAMPHLET_POISON_ARROW",
			"DOCUMENT_PAMPHLET_SML_GM_ARROW",
			"DOCUMENT_PAMPHLET_VOLATILE_DYNAMITE",
			"DOCUMENT_PAMPHLET_MOLOTOV",
			"DOCUMENT_PAMPHLET_VOLATILE_MOLOTOV",
			"DOCUMENT_PAMPHLET_HOMING_TOMAHAWK",
			"DOCUMENT_PAMPHLET_IMPROVED_THROW_KNIFE",
			"DOCUMENT_PAMPHLET_IMPROVED_TOMAHAWK",
			"DOCUMENT_PAMPHLET_POISON_THROWING_KNIFE",
			"DOCUMENT_PAMPHLET_SPLIT_POINT_AMMO",
			"DOCUMENT_PAMPHLET_EXPRESS_EXPLOSIVE_AMMO",
			"DOCUMENT_PAMPHLET_INCENDIARY_BUCKSHOT",
			"DOCUMENT_PAMPHLET_SLUG_EXPLOSIVE",
			"DOCUMENT_PAMPHLET_HORSE_OINTMENT",
			"DOCUMENT_PAMPHLET_SUPER_MEAL",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_MEDICINE",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_REVIVER",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_STIMULANT",
			"DOCUMENT_PAMPHLET_SPECIAL_MEDICINE",
			"DOCUMENT_PAMPHLET_SPECIAL_RESTORATIVE",
			"DOCUMENT_PAMPHLET_SPECIAL_SNAKE_OIL",
			"DOCUMENT_PAMPHLET_SPECIAL_TONIC",
			"DOCUMENT_PAMPHLET_POTENT_HERBIVORE_BAIT",
			"DOCUMENT_PAMPHLET_POTENT_PREDATOR_BAIT",
		];

		internal static readonly string[] RecipeUnlockKeys =
		[
			"RECIPE_DYNAMITE_ARROW_01",
			"RECIPE_DYNAMITE_ARROW_02",
			"RECIPE_EXPRESS_EXPLOSIVE_AMMO_PISTOL_01",
			"RECIPE_EXPRESS_EXPLOSIVE_AMMO_REPEATER_01",
			"RECIPE_EXPRESS_EXPLOSIVE_AMMO_REVOLVER_01",
			"RECIPE_EXPRESS_EXPLOSIVE_AMMO_RIFLE_01",
			"RECIPE_FIRE_ARROW_01",
			"RECIPE_FIRE_BOTTLE_01",
			"RECIPE_FIRE_BOTTLE_02",
			"RECIPE_FIRE_BOTTLE_03",
			"RECIPE_HORSE_OINTMENT_01",
			"RECIPE_IMPROVED_ARROW_01",
			"RECIPE_IMPROVED_THROWING_KNIFE_01",
			"RECIPE_IMPROVED_THROWING_KNIFE_02",
			"RECIPE_POISON_ARROW_01",
			"RECIPE_POISON_THROWING_KNIFE_01",
			"RECIPE_POTENT_HERBIVORE_BAIT_01",
			"RECIPE_POTENT_HORSE_REVIVER_01",
			"RECIPE_POTENT_HORSE_STIMULANT_01",
			"RECIPE_POTENT_MEDICINE_01",
			"RECIPE_POTENT_PREDATOR_BAIT_01",
			"RECIPE_POTENT_RESTORATIVE_01",
			"RECIPE_POTENT_SNAKE_OIL_01",
			"RECIPE_POTENT_TONIC_01",
			"RECIPE_SHOTGUN_BUCKSHOT_INCENDIARY_01",
			"RECIPE_SHOTGUN_SLUG_EXPLOSIVE_01",
			"RECIPE_SMALL_GAME_ARROW_01",
			"RECIPE_SPECIAL_HORSE_MEDICINE_01",
			"RECIPE_SPECIAL_HORSE_REVIVER_01",
			"RECIPE_SPECIAL_HORSE_STIMULANT_01",
			"RECIPE_SPECIAL_MEDICINE_01",
			"RECIPE_SPECIAL_RESTORATIVE_01",
			"RECIPE_SPECIAL_SNAKE_OIL_01",
			"RECIPE_SPECIAL_TONIC_01",
			"RECIPE_SPLIT_POINT_AMMO_PISTOL_01",
			"RECIPE_SPLIT_POINT_AMMO_REPEATER_01",
			"RECIPE_SPLIT_POINT_AMMO_REVOLVER_01",
			"RECIPE_SPLIT_POINT_AMMO_RIFLE_01",
			"RECIPE_SUPER_MEAL_01",
			"RECIPE_TRACKING_ARROW_01",
			"RECIPE_VOLATILE_DYNAMITE_01",
			"RECIPE_VOLATILE_FIRE_BOTTLE_01",
		];

		internal static readonly string[] HerbRecipeUnlockKeys =
		[
			"RECIPE_HORSE_OINTMENT_01",
			"RECIPE_SUPER_MEAL_01",
			"RECIPE_POTENT_HERBIVORE_BAIT_01",
			"RECIPE_POTENT_PREDATOR_BAIT_01",
			"RECIPE_POTENT_HORSE_REVIVER_01",
			"RECIPE_POTENT_HORSE_STIMULANT_01",
			"RECIPE_POTENT_MEDICINE_01",
			"RECIPE_POTENT_RESTORATIVE_01",
			"RECIPE_POTENT_SNAKE_OIL_01",
			"RECIPE_POTENT_TONIC_01",
			"RECIPE_SPECIAL_HORSE_MEDICINE_01",
			"RECIPE_SPECIAL_HORSE_REVIVER_01",
			"RECIPE_SPECIAL_HORSE_STIMULANT_01",
			"RECIPE_SPECIAL_MEDICINE_01",
			"RECIPE_SPECIAL_RESTORATIVE_01",
			"RECIPE_SPECIAL_SNAKE_OIL_01",
			"RECIPE_SPECIAL_TONIC_01",
		];

		internal static readonly string[] HerbPamphletKeys =
		[
			"DOCUMENT_PAMPHLET_COVER_SCENT",
			"DOCUMENT_PAMPHLET_HORSE_OINTMENT",
			"DOCUMENT_PAMPHLET_SUPER_MEAL",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_MEDICINE",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_REVIVER",
			"DOCUMENT_PAMPHLET_SPECIAL_HORSE_STIMULANT",
			"DOCUMENT_PAMPHLET_SPECIAL_MEDICINE",
			"DOCUMENT_PAMPHLET_SPECIAL_RESTORATIVE",
			"DOCUMENT_PAMPHLET_SPECIAL_SNAKE_OIL",
			"DOCUMENT_PAMPHLET_SPECIAL_TONIC",
			"DOCUMENT_PAMPHLET_POTENT_HERBIVORE_BAIT",
			"DOCUMENT_PAMPHLET_POTENT_PREDATOR_BAIT",
		];

		internal static unsafe bool EnableCraftUiBypass()
		{
			try
			{
				ulong* craft = GetGlobalPtr(CraftUiGlobal);
				if (craft == null)
				{
					return false;
				}

				craft[CraftAllRecipesOffset] = 1;
				craft[CraftRefreshOffset] = 1;
				return true;
			}
			catch
			{
				return false;
			}
		}

		internal static int UnlockNamedFlags(string[] keys)
		{
			int count = 0;
			foreach (string key in keys)
			{
				uint hash = GET_HASH_KEY(key);
				if (hash == 0)
				{
					continue;
				}

				SetUnlocked(hash);
				if (UNLOCK_IS_UNLOCKED(hash))
				{
					count++;
				}
			}

			return count;
		}

		internal static unsafe int SimulatePamphletReads(string[] pamphlets)
		{
			uint costTypeCraft = GET_HASH_KEY("COST_TYPE_CRAFT");
			int unlocked = 0;

			foreach (string key in pamphlets)
			{
				uint pamphlet = GET_HASH_KEY(key);
				if (pamphlet == 0 || !_ITEMDATABASE_IS_KEY_VALID(pamphlet, 0))
				{
					continue;
				}

				unlocked += UnlockAllCostsForItem(pamphlet, costTypeCraft);

				uint groupTag = GetItemTagByCategory(pamphlet, unchecked((uint)TagCategoryPamphletGroup));
				if (groupTag == 0)
				{
					continue;
				}

				unlocked += UnlockLinkedCraftables(pamphlet, groupTag, costTypeCraft);
			}

			return unlocked;
		}

		internal static unsafe int GivePamphlets(string[] pamphlets)
		{
			int given = 0;
			foreach (string key in pamphlets)
			{
				uint item = GET_HASH_KEY(key);
				if (item == 0 || !_ITEMDATABASE_IS_KEY_VALID(item, 0))
				{
					continue;
				}

				if (TryGiveItem(item))
				{
					given++;
				}
			}

			return given;
		}

		private static unsafe int UnlockLinkedCraftables(uint pamphlet, uint groupTag, uint costTypeCraft)
		{
			uint* filter = stackalloc uint[10 * FieldStride];
			for (int i = 0; i < 10 * FieldStride; i++)
			{
				filter[i] = unchecked((uint)-1);
			}

			filter[6 * FieldStride] = unchecked((uint)-1);
			filter[7 * FieldStride] = 0;
			filter[8 * FieldStride] = groupTag;

			int size = 0;
			int collection = _ITEMDATABASE_CREATE_ITEM_COLLECTION(filter, &size, 0);
			if (collection < 0)
			{
				return 0;
			}

			int unlocked = 0;
			int count = _ITEMDATABASE_GET_COLLECTION_SIZE(collection);
			for (int i = 0; i < count; i++)
			{
				uint linked = 0;
				if (!_ITEMDATABASE_GET_COMPONENT_ITEM(collection, i, &linked) || linked == 0 || linked == pamphlet)
				{
					continue;
				}

				unlocked += UnlockAllCostsForItem(linked, costTypeCraft);
			}

			_ITEMDATABASE_RELEASE_ITEM_COLLECTION(collection);
			return unlocked;
		}

		private static unsafe uint GetItemTagByCategory(uint item, uint category)
		{
			uint* tags = stackalloc uint[20 * 2 * FieldStride];
			for (int i = 0; i < 20 * 2 * FieldStride; i++)
			{
				tags[i] = 0;
			}

			int tagCount = 0;
			if (!_ITEMDATABASE_FILLOUT_TAG_DATA(item, tags, &tagCount, 20) || tagCount <= 0)
			{
				return 0;
			}

			if (tagCount > 20)
			{
				tagCount = 20;
			}

			for (int i = 0; i < tagCount; i++)
			{
				uint tag = tags[(i * 2 + 0) * FieldStride];
				uint cat = tags[(i * 2 + 1) * FieldStride];
				if (cat == category)
				{
					return tag;
				}
			}

			return 0;
		}

		private static unsafe int UnlockAllCostsForItem(uint item, uint costTypeCraft)
		{
			int unlocked = 0;
			int costCount = _ITEMDATABASE_GET_ACQUIRE_COSTS_COUNT(item);
			if (costCount <= 0)
			{
				return 0;
			}

			uint* buf = stackalloc uint[AcquireCostFields * FieldStride];
			uint grill = GET_HASH_KEY("COST_CRAFTING_GRILL");
			uint knife = GET_HASH_KEY("COST_CRAFTING_KNIFE");

			for (int i = 0; i < costCount; i++)
			{
				ClearAcquireCost(buf);
				if (!_ITEMDATABASE_GET_ACQUIRE_COST(item, i, buf))
				{
					continue;
				}

				uint costHash = buf[0 * FieldStride];
				uint costType = buf[2 * FieldStride];
				if (costHash == 0)
				{
					continue;
				}

				if (costType != costTypeCraft && costHash != grill && costHash != knife)
				{
					continue;
				}

				ClearAcquireCost(buf);
				if (!_ITEMDATABASE_FILLOUT_ACQUIRE_COST(item, costHash, buf))
				{
					continue;
				}

				int unlockCount = (int)buf[35 * FieldStride];
				if (unlockCount < 0)
				{
					unlockCount = 0;
				}
				if (unlockCount > MaxUnlocks)
				{
					unlockCount = MaxUnlocks;
				}

				for (int u = 0; u < unlockCount; u++)
				{
					uint unlockHash = buf[(36 + u) * FieldStride];
					if (unlockHash == 0)
					{
						continue;
					}

					SetUnlocked(unlockHash);
					unlocked++;
				}
			}

			return unlocked;
		}

		private static unsafe bool TryGiveItem(uint item)
		{
			uint character = GET_HASH_KEY("CHARACTER");
			uint slotNone = GET_HASH_KEY("SLOTID_NONE");
			uint slotSatchel = GET_HASH_KEY("SLOTID_SATCHEL");
			uint addReason = GET_HASH_KEY("ADD_REASON_DEFAULT");

			uint* inventoryGuid = stackalloc uint[GuidWords];
			uint* itemGuid = stackalloc uint[GuidWords];
			ZeroGuid(inventoryGuid);
			ZeroGuid(itemGuid);

			if (!INVENTORY_GET_GUID_FROM_ITEMID(1, null, character, slotNone, inventoryGuid))
			{
				return false;
			}
			if (!_INVENTORY_IS_GUID_VALID(inventoryGuid))
			{
				return false;
			}

			uint slotId = slotSatchel;
			uint defaultSlot = _GET_DEFAULT_ITEM_SLOT_INFO(item, character);
			if (defaultSlot != 0)
			{
				slotId = defaultSlot;
			}

			return _INVENTORY_ADD_ITEM_WITH_GUID(1, itemGuid, inventoryGuid, item, slotId, 1, addReason);
		}

		internal static void SetUnlocked(uint hash)
		{
			UNLOCK_SET_UNLOCKED(hash, true);
			UNLOCK_SET_VISIBLE(hash, true);
			_UNLOCK_SET_NEW(hash, false);
		}

		private static unsafe void ClearAcquireCost(uint* buf)
		{
			int words = AcquireCostFields * FieldStride;
			for (int i = 0; i < words; i++)
			{
				buf[i] = 0;
			}

			buf[4 * FieldStride] = 15;
			buf[36 * FieldStride] = 10;
		}

		private static unsafe void ZeroGuid(uint* guid)
		{
			for (int i = 0; i < GuidWords; i++)
			{
				guid[i] = 0;
			}
		}
	}
}
