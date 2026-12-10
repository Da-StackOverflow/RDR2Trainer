using System.Collections.Generic;
using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class SpawnHerb : TriggerItem
	{
		private const int MaxTrackedComposites = 16;
		private const float SpawnForward = 5.0f;
		private const int LoadTimeoutFrames = 300;
		// R* inventory GUID buffers are treated as large opaque blobs in scripts (8*13 bytes).
		private const int GuidWords = 26;

		private static readonly Queue<int> SpawnedComposites = new();

		private readonly HerbInfo _info;

		public SpawnHerb(HerbInfo info) : base(info.Name)
		{
			_info = info;
		}

		protected override void OnExecute()
		{
			Spawn(_info, out string tips);
			SetTips(tips);
		}

		internal static unsafe bool Spawn(HerbInfo info, out string tips)
		{
			Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0.0f, SpawnForward, 0.0f);
			REQUEST_COLLISION_AT_COORD(coords.X, coords.Y, coords.Z);
			float groundZ = coords.Z;
			if (GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, coords.Z + 20.0f, &groundZ, false))
			{
				coords.Z = groundZ;
			}

			// Local composite only — never teleport / never load a distant scene
			// (that unloads collision under the player and drops them out of the map).
			if (TrySpawnComposite(info, coords, out _))
			{
				// Trainer composites don't run the world pickup scripts that feed
				// Herbalist challenges — register the pick explicitly.
				RegisterHerbPicked(info, coords);
				tips = $"已生成 {info.Name}";
				return true;
			}

			if (TryGiveConsumable(info))
			{
				Vector3 playerCoords = GET_ENTITY_COORDS(PlayerPed, true, true);
				RegisterHerbPicked(info, playerCoords);
				tips = $"已放入背包 {info.Name}";
				return true;
			}

			tips = "草药资源加载失败";
			return false;
		}

		/// <summary>
		/// Credits a herb pick the same way R* pickup scripts do:
		///   _STAT_ID_INCREMENT_INT({ BaseId: PICK, PermutationId: HERB_* }, 1)
		/// That PICK/HERB_* pair is what Herbalist 1/6/9 actually read.
		/// COMPENDIUM / CHAL_ADD alone do not advance those ranks.
		/// </summary>
		private static unsafe void RegisterHerbPicked(HerbInfo info, Vector3 coords)
		{
			if (string.IsNullOrEmpty(info.HerbTypeKey))
			{
				return;
			}

			uint herbType = GET_HASH_KEY(info.HerbTypeKey);
			if (herbType == 0)
			{
				return;
			}

			// StatId = { alignas(8) Hash BaseId; alignas(8) Hash PermutationId; } → 16 bytes
			uint* pickStat = stackalloc uint[4];
			pickStat[0] = GET_HASH_KEY("PICK");
			pickStat[1] = 0;
			pickStat[2] = herbType;
			pickStat[3] = 0;
			_STAT_ID_INCREMENT_INT(pickStat, 1);

			uint* totalStat = stackalloc uint[4];
			totalStat[0] = GET_HASH_KEY("herbs_picked_total");
			totalStat[1] = 0;
			totalStat[2] = 0;
			totalStat[3] = 0;
			_STAT_ID_INCREMENT_INT(totalStat, 1);

			if (info.Category == HerbCategory.Mushroom)
			{
				uint* mushStat = stackalloc uint[4];
				mushStat[0] = GET_HASH_KEY("herbs_picked_mushrooms");
				mushStat[1] = 0;
				mushStat[2] = 0;
				mushStat[3] = 0;
				_STAT_ID_INCREMENT_INT(mushStat, 1);
			}

			COMPENDIUM_HERB_PICKED(herbType, coords.X, coords.Y, coords.Z);
			_TELEMETRY_HERB_PICKED(herbType);
		}

		private static bool TrySpawnComposite(HerbInfo info, Vector3 coords, out int compositeId)
		{
			compositeId = 0;
			foreach (uint asset in CandidateAssets(info))
			{
				if (asset == 0)
				{
					continue;
				}

				if (!TryLoadComposite(asset))
				{
					continue;
				}

				if (!TryCreateComposite(asset, coords, out compositeId))
				{
					continue;
				}

				Track(compositeId);
				return true;
			}
			return false;
		}

		private static IEnumerable<uint> CandidateAssets(HerbInfo info)
		{
			var ordered = new List<uint>();
			var seen = new HashSet<uint>();

			void Offer(uint hash)
			{
				if (hash != 0 && seen.Add(hash))
				{
					ordered.Add(hash);
				}
			}

			if (info.KnownHash != 0)
			{
				Offer(info.KnownHash);
			}

			string key = info.CompositeKey;
			Offer(GET_HASH_KEY(key));

			const string interactableSuffix = "_INTERACTABLE_DEF";
			if (key.EndsWith(interactableSuffix))
			{
				Offer(GET_HASH_KEY(key.Substring(0, key.Length - interactableSuffix.Length) + "_DEF"));
			}
			else if (key.EndsWith("_DEF"))
			{
				Offer(GET_HASH_KEY(key.Insert(key.Length - "_DEF".Length, "_INTERACTABLE")));
			}

			return ordered;
		}

		private static bool TryLoadComposite(uint asset)
		{
			_REQUEST_HERB_COMPOSITE_ASSET(asset);
			int guard = 0;
			while (guard++ < LoadTimeoutFrames)
			{
				if (ARE_COMPOSITE_LOOTABLE_ENTITY_DEF_ASSETS_LOADED(asset))
				{
					return true;
				}
				_REQUEST_HERB_COMPOSITE_ASSET(asset);
				Wait(0);
			}
			return false;
		}

		private static unsafe bool TryCreateComposite(uint asset, Vector3 coords, out int compositeId)
		{
			uint outSlot = 0;
			compositeId = _CREATE_HERB_COMPOSITES(asset, coords.X, coords.Y, coords.Z, 0.0f, 0, &outSlot, -1);
			return compositeId != 0 && compositeId != -1;
		}

		private static unsafe bool TryGiveConsumable(HerbInfo info)
		{
			if (string.IsNullOrEmpty(info.ConsumableKey))
			{
				return false;
			}

			uint item = GET_HASH_KEY(info.ConsumableKey);
			if (item == 0 || !_ITEMDATABASE_IS_KEY_VALID(item, 0))
			{
				return false;
			}

			uint character = GET_HASH_KEY("CHARACTER");
			uint slotNone = GET_HASH_KEY("SLOTID_NONE");
			uint slotSatchel = GET_HASH_KEY("SLOTID_SATCHEL");
			uint addReason = GET_HASH_KEY("ADD_REASON_DEFAULT");

			uint* inventoryGuid = stackalloc uint[GuidWords];
			uint* itemGuid = stackalloc uint[GuidWords];
			ZeroGuid(inventoryGuid);
			ZeroGuid(itemGuid);

			// wild-satchel: GetCharacterInventoryGuid() =
			//   INVENTORY_GET_GUID_FROM_ITEMID(1, 0, CHARACTER, SLOTID_NONE, out)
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

		private static unsafe void ZeroGuid(uint* guid)
		{
			for (int i = 0; i < GuidWords; i++)
			{
				guid[i] = 0;
			}
		}

		private static void Track(int compositeId)
		{
			SpawnedComposites.Enqueue(compositeId);
			while (SpawnedComposites.Count > MaxTrackedComposites)
			{
				int old = SpawnedComposites.Dequeue();
				if (old != 0 && old != -1)
				{
					_DELETE_PATCH_OBJECTS_FROM_HERB_COMPOSITES(old, false);
				}
			}
		}
	}

	internal sealed class SpawnHerbRandom : TriggerItem
	{
		private readonly HerbCategory? _category;

		public SpawnHerbRandom(string title, HerbCategory? category = null) : base(title)
		{
			_category = category;
		}

		protected override void OnExecute()
		{
			var list = HerbResources.Herbs;
			HerbInfo pick;
			int guard = 0;
			do
			{
				pick = list[Random.Next(0, list.Length)];
			}
			while (_category is HerbCategory cat && pick.Category != cat && ++guard < 200);

			if (_category is HerbCategory required && pick.Category != required)
			{
				SetTips("没有可用草药");
				return;
			}

			SpawnHerb.Spawn(pick, out string tips);
			SetTips(tips);
		}
	}
}
