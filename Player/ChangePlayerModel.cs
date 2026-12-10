using System;
using ScriptUI;
using static ScriptUI.Functions;
using static ScriptUI.Native;

namespace Player
{
	/// <summary>
	/// Story mode will push Arthur/John back unless model globals stay patched.
	/// SET_PLAYER_MODEL also rebuilds the ped and empties cores — save/restore them.
	/// </summary>
	internal static class PlayerModelOverride
	{
		internal const int PaHealth = 0;
		internal const int PaStamina = 1;
		internal const int PaDeadeye = 2;

		internal const int GlobalPlayerPed = 0x23;
		internal const int GlobalModelA = 0x28;
		internal const int GlobalModelAOffset = 0x27;
		internal const int GlobalModelB = (7 << 18) | 0x1890C; // 0x1D890C
		internal const int GlobalModelBAlt = 0x1D890E; // Havana / ChaosMod
		internal const int GlobalModelBOffset = 2;
		internal const int LoadTimeoutFrames = 300;

		internal static uint DesiredModel;
		internal static PedInfo DesiredInfo;
		internal static bool HasOverride;

		internal static int CoreHealth = 100;
		internal static int CoreStamina = 100;
		internal static int CoreDeadeye = 100;
		internal static int AttrHealth;
		internal static int AttrStamina;
		internal static int AttrDeadeye;
		internal static int RankHealth;
		internal static int RankStamina;
		internal static int RankDeadeye;
		internal static int EntityHealth;

		internal static KeepPlayerModel Keeper;

		internal static void CaptureStats(int ped)
		{
			CoreHealth = _GET_ATTRIBUTE_CORE_VALUE(ped, PaHealth);
			CoreStamina = _GET_ATTRIBUTE_CORE_VALUE(ped, PaStamina);
			CoreDeadeye = _GET_ATTRIBUTE_CORE_VALUE(ped, PaDeadeye);
			AttrHealth = GET_ATTRIBUTE_POINTS(ped, PaHealth);
			AttrStamina = GET_ATTRIBUTE_POINTS(ped, PaStamina);
			AttrDeadeye = GET_ATTRIBUTE_POINTS(ped, PaDeadeye);
			RankHealth = GET_ATTRIBUTE_BASE_RANK(ped, PaHealth);
			RankStamina = GET_ATTRIBUTE_BASE_RANK(ped, PaStamina);
			RankDeadeye = GET_ATTRIBUTE_BASE_RANK(ped, PaDeadeye);
			EntityHealth = GET_ENTITY_HEALTH(ped);
			if (EntityHealth < 1)
			{
				EntityHealth = GET_ENTITY_MAX_HEALTH(ped, false);
			}
		}

		internal static void RestoreStats(int ped, int player)
		{
			if (ped == 0 || !DOES_ENTITY_EXIST(ped))
			{
				return;
			}

			if (RankHealth > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(ped, PaHealth, RankHealth);
			}
			if (RankStamina > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(ped, PaStamina, RankStamina);
			}
			if (RankDeadeye > 0)
			{
				SET_ATTRIBUTE_BASE_RANK(ped, PaDeadeye, RankDeadeye);
			}

			if (AttrHealth > 0)
			{
				SET_ATTRIBUTE_POINTS(ped, PaHealth, AttrHealth);
			}
			if (AttrStamina > 0)
			{
				SET_ATTRIBUTE_POINTS(ped, PaStamina, AttrStamina);
			}
			if (AttrDeadeye > 0)
			{
				SET_ATTRIBUTE_POINTS(ped, PaDeadeye, AttrDeadeye);
			}

			int coreH = CoreHealth > 0 ? CoreHealth : 100;
			int coreS = CoreStamina > 0 ? CoreStamina : 100;
			int coreD = CoreDeadeye > 0 ? CoreDeadeye : 100;
			_SET_ATTRIBUTE_CORE_VALUE(ped, PaHealth, coreH);
			_SET_ATTRIBUTE_CORE_VALUE(ped, PaStamina, coreS);
			_SET_ATTRIBUTE_CORE_VALUE(ped, PaDeadeye, coreD);

			int maxHealth = GET_ENTITY_MAX_HEALTH(ped, false);
			int health = EntityHealth > 0 ? EntityHealth : maxHealth;
			if (maxHealth > 0 && health > maxHealth)
			{
				health = maxHealth;
			}
			SET_ENTITY_HEALTH(ped, health, 0);
			RESTORE_PLAYER_STAMINA(player, 1.0f);
			_RESTORE_PED_STAMINA(ped, 100.0f);
			_SPECIAL_ABILITY_RESTORE_BY_AMOUNT(player, 100.0f, 0, 0, 0);
			_SPECIAL_ABILITY_RESTORE_OUTER_RING(player, 100.0f);
			_SET_USED_ITEM_EFFECT(100.0f, 100.0f, 100.0f, coreH, coreS, coreD);
		}

		internal static unsafe void SyncStoryGlobals(uint model, int ped)
		{
			ulong* globalPed = GetGlobalPtr(GlobalPlayerPed);
			if (globalPed != null)
			{
				*globalPed = (ulong)(uint)ped;
			}

			ulong* baseA = GetGlobalPtr(GlobalModelA);
			if (baseA != null)
			{
				*(baseA + GlobalModelAOffset) = model;
			}

			ulong* baseB = GetGlobalPtr(GlobalModelB);
			if (baseB != null)
			{
				*(baseB + GlobalModelBOffset) = model;
			}

			ulong* baseBAlt = GetGlobalPtr(GlobalModelBAlt);
			if (baseBAlt != null)
			{
				*(baseBAlt + GlobalModelBOffset) = model;
			}
		}

		internal static void SetupAnimalCombat(int ped)
		{
			if (ped == 0 || !DOES_ENTITY_EXIST(ped))
			{
				return;
			}

			_SET_ANIMAL_IS_WILD(ped, false);
			SET_PED_CONFIG_FLAG(ped, 43, true); // no ladder (crashes)
			SET_PED_CONFIG_FLAG(ped, 26, false); // allow melee
			SET_PED_CAN_BE_TARGETTED(ped, false);

			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 9, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 10, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 12, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 13, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 14, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 32, true);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 28, false);
			SET_ANIMAL_TUNING_BOOL_PARAM(ped, 30, false);

			SET_PED_COMBAT_ATTRIBUTES(ped, 5, true);
			SET_PED_COMBAT_ATTRIBUTES(ped, 46, true);
			SET_PED_COMBAT_ATTRIBUTES(ped, 50, true);
		}
	}

	/// <summary>
	/// Animal bite profiles (kibook/redm-fixanimals). Most animal peds have no player attack;
	/// play species melee clip + apply damage/knockback ourselves.
	/// </summary>
	internal static class AnimalAttackProfiles
	{
		internal readonly struct Profile
		{
			public readonly string AnimDict;
			public readonly string AnimName;
			public readonly float Radius;
			public readonly float Force;
			public readonly int Damage;

			public Profile(string dict, string name, float radius, float force, int damage)
			{
				AnimDict = dict;
				AnimName = name;
				Radius = radius;
				Force = force;
				Damage = damage;
			}
		}

		private static readonly Profile DefaultProfile = new(
			"creatures_mammal@wolf@melee@attacks@streamed_core",
			"attack",
			3.5f,
			3.0f,
			30);

		private static readonly (uint Model, Profile Profile)[] Table =
		[
			(Hash("A_C_ALLIGATOR_01"), new("creatures_reptile@alligator@melee@streamed_core", "attack", 2.5f, 2.0f, 25)),
			(Hash("A_C_ALLIGATOR_02"), new("amb_creatures_reptile@gator_giant@nip_attack", "nip", 3.0f, 2.0f, 25)),
			(Hash("A_C_ALLIGATOR_03"), new("creatures_reptile@alligator@melee@streamed_core", "attack", 3.0f, 3.0f, 30)),
			(Hash("A_C_BADGER_01"), new("creatures_mammal@badger@melee", "nip_attack", 2.0f, 1.0f, 15)),
			(Hash("A_C_BEAR_01"), new("creatures_mammal@bear@melee@streamed_core", "attack", 3.0f, 5.0f, 35)),
			(Hash("A_C_BEARBLACK_01"), new("creatures_mammal@bear@melee@streamed_core", "attack", 3.0f, 5.0f, 35)),
			(Hash("A_C_BEAVER_01"), new("creatures_mammal@beaver@melee", "nip_attack", 2.0f, 1.0f, 15)),
			(Hash("A_C_BOAR_01"), new("creatures_mammal@boar@melee@streamed_core", "attack", 2.5f, 3.0f, 25)),
			(Hash("A_C_COUGAR_01"), new("creatures_mammal@cougar@melee@streamed_core", "attack", 2.5f, 3.0f, 25)),
			(Hash("A_C_PANTHER_01"), new("creatures_mammal@cougar@melee@streamed_core", "attack", 2.5f, 3.0f, 25)),
			(Hash("A_C_COYOTE_01"), new("creatures_mammal@coyote@melee@streamed_core", "attack", 2.5f, 2.0f, 25)),
			(Hash("A_C_DOGAMERICANFOXHOUND_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGAUSTRALIANSHEPHERD_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGBLUETICKCOONHOUND_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGCATAHOULACUR_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGCHESBAYRETRIEVER_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGCOLLIE_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGHOBO_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGHOUND_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGHUSKY_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGLAB_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGLION_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGPOODLE_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGRUFUS_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_DOGSTREET_01"), new("creatures_mammal@dog_pers@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_FOX_01"), new("creatures_mammal@fox@melee@streamed_core", "attack", 2.5f, 2.0f, 20)),
			(Hash("A_C_MUSKRAT_01"), new("creatures_mammal@muskrat@melee", "nip_attack", 2.0f, 1.0f, 15)),
			(Hash("A_C_RACCOON_01"), new("creatures_mammal@raccoon@melee", "nip_attack", 2.0f, 1.0f, 15)),
			(Hash("A_C_WOLF"), new("creatures_mammal@wolf@melee@attacks@streamed_core", "attack", 3.0f, 3.0f, 30)),
			(Hash("A_C_WOLF_MEDIUM"), new("creatures_mammal@wolf_medium@melee@attacks@streamed_core", "attack", 3.0f, 3.0f, 25)),
			(Hash("A_C_WOLF_SMALL"), new("creatures_mammal@wolf_small@melee@attacks@streamed_core", "attack", 3.0f, 3.0f, 20)),
			(Hash("A_C_LIONMANGY_01"), new("creatures_mammal@wolf@melee@attacks@streamed_core", "attack", 3.0f, 3.0f, 30)),
		];

		private static uint Hash(string name) => (uint)GET_HASH_KEY(name);

		internal static Profile Resolve(uint model)
		{
			for (int i = 0; i < Table.Length; i++)
			{
				if (Table[i].Model == model)
				{
					return Table[i].Profile;
				}
			}
			return DefaultProfile;
		}
	}

	internal sealed class ChangePlayerModel : TriggerItem
	{
		private readonly PedInfo _info;

		public ChangePlayerModel(PedInfo info) : base(info.Name)
		{
			_info = info;
		}

		protected override void OnExecute()
		{
			uint model = (uint)GET_HASH_KEY(_info.HashKey);
			if (!IS_MODEL_IN_CDIMAGE(model) || !IS_MODEL_VALID(model))
			{
				SetTips("模型无效");
				return;
			}

			int player = PlayerId;
			PlayerModelOverride.CaptureStats(PlayerPed);

			REQUEST_MODEL(model, false);
			int guard = 0;
			while (!HAS_MODEL_LOADED(model) && guard++ < PlayerModelOverride.LoadTimeoutFrames)
			{
				REQUEST_MODEL(model, false);
				Wait(0);
			}
			if (!HAS_MODEL_LOADED(model))
			{
				SetTips("模型加载失败");
				return;
			}

			SET_PLAYER_MODEL(player, model, true);

			int ped = PLAYER_PED_ID();
			PlayerModelOverride.SyncStoryGlobals(model, ped);
			Wait(50);
			ped = PLAYER_PED_ID();
			PlayerModelOverride.SyncStoryGlobals(model, ped);

			if (GET_ENTITY_MODEL(ped) != model)
			{
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
				SetTips("切换模型失败");
				return;
			}

			SpawnPed.ApplyPedAppearance(ped, _info);
			PlayerModelOverride.RestoreStats(ped, player);
			if (_info.IsAnimal)
			{
				PlayerModelOverride.SetupAnimalCombat(ped);
			}
			SET_MODEL_AS_NO_LONGER_NEEDED(model);

			PlayerModelOverride.DesiredModel = model;
			PlayerModelOverride.DesiredInfo = _info;
			PlayerModelOverride.HasOverride = true;
			if (PlayerModelOverride.Keeper != null && !PlayerModelOverride.Keeper.IsEnabled)
			{
				PlayerModelOverride.Keeper.Enable();
			}

			SetTips(_info.IsAnimal
				? $"已变成 {_info.Name}（靠近目标按鼠标左键攻击）"
				: $"已变成 {_info.Name}");
		}
	}

	/// <summary>
	/// Keeps story scripts from reverting the chosen model, tops cores back up,
	/// and restores animal attack controls (post-2020 horse scheme stripped them).
	/// </summary>
	internal sealed class KeepPlayerModel : UpdateableItem
	{
		// Hashes from femga/rdr3_discoveries (AutoCock uses the same INPUT_ATTACK).
		private const uint InputAttack = 0x07CE1E61;      // INPUT_ATTACK — LMB / RT
		private const uint InputAttack2 = 0x0283C582;     // INPUT_ATTACK2
		private const uint InputHorseAttack = 0x60C81CDE; // INPUT_HORSE_ATTACK — OnMount LMB
		private const uint InputMeleeAttack = 0xB2F377E1; // INPUT_MELEE_ATTACK
		private const uint InputHorseMelee = 0x1E4E9798;  // INPUT_HORSE_MELEE
		private const int AttackCooldownMs = 1200;
		private const int AnimLoadTimeout = 40;
		private const int VkLButton = 0x01;
		private const int VkF = 0x46;

		private int _coreFrames;
		private int _nextAttackMs;
		private int _combatSetupPed;
		private bool _attackBusy;
		private bool _lmbWasDown;
		private bool _fWasDown;

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		public KeepPlayerModel(string title) : base(title)
		{
			PlayerModelOverride.Keeper = this;
			IsActive = true;
		}

		internal bool IsEnabled => IsActive;

		internal void Enable()
		{
			if (!IsActive)
			{
				IsActive = true;
				OnActive();
			}
		}

		protected override void OnInactive()
		{
			PlayerModelOverride.HasOverride = false;
			PlayerModelOverride.DesiredModel = 0;
			_combatSetupPed = 0;
			_SET_CONTROL_CONTEXT(0, 0);
			_SET_CONTROL_CONTEXT(2, 0);
			_SET_CONTROL_CONTEXT(3, 0);
			SetTips("已停止锁定模型（游戏可能把你换回主角）");
		}

		protected override unsafe void OnUpdate()
		{
			if (!PlayerModelOverride.HasOverride || PlayerModelOverride.DesiredModel == 0)
			{
				return;
			}

			uint model = PlayerModelOverride.DesiredModel;
			int player = PLAYER_ID();
			int ped = PLAYER_PED_ID();
			PlayerModelOverride.SyncStoryGlobals(model, ped);

			if (GET_ENTITY_MODEL(ped) != model)
			{
				REQUEST_MODEL(model, false);
				if (HAS_MODEL_LOADED(model))
				{
					SET_PLAYER_MODEL(player, model, true);
					ped = PLAYER_PED_ID();
					PlayerModelOverride.SyncStoryGlobals(model, ped);
					if (GET_ENTITY_MODEL(ped) == model)
					{
						SpawnPed.ApplyPedAppearance(ped, PlayerModelOverride.DesiredInfo);
						PlayerModelOverride.RestoreStats(ped, player);
						_combatSetupPed = 0;
						if (IsAnimalPed(ped))
						{
							PlayerModelOverride.SetupAnimalCombat(ped);
							_combatSetupPed = ped;
						}
					}
					SET_MODEL_AS_NO_LONGER_NEEDED(model);
				}
				else
				{
					REQUEST_MODEL(model, false);
				}
			}
			else
			{
				_coreFrames++;
				if ((_coreFrames % 30) == 0)
				{
					EnsureCores(ped, player);
				}
			}

			// Always run while animal — do not skip on model re-apply frames.
			ped = PLAYER_PED_ID();
			if (IsAnimalPed(ped))
			{
				UpdateAnimalControls(ped);
			}
		}

		private static bool IsAnimalPed(int ped)
		{
			if (PlayerModelOverride.DesiredInfo.IsAnimal)
			{
				return true;
			}
			return ped != 0 && DOES_ENTITY_EXIST(ped) && !IS_PED_HUMAN(ped);
		}

		private void UpdateAnimalControls(int ped)
		{
			// SP: OnMount lives on control type 3 (femga). Type 0 is the main set;
			// type 2 is what RedM fixanimals used. Force all so attack bindings resolve.
			uint onMount = (uint)GET_HASH_KEY("OnMount");
			_SET_CONTROL_CONTEXT(0, onMount);
			_SET_CONTROL_CONTEXT(2, onMount);
			_SET_CONTROL_CONTEXT(3, onMount);
			_DISABLE_ON_FOOT_FIRST_PERSON_VIEW_THIS_UPDATE_2();
			SET_PED_CONFIG_FLAG(ped, 43, true);

			if (_combatSetupPed != ped)
			{
				PlayerModelOverride.SetupAnimalCombat(ped);
				_combatSetupPed = ped;
			}

			ENABLE_CONTROL_ACTION(0, InputAttack, true);
			ENABLE_CONTROL_ACTION(0, InputAttack2, true);
			ENABLE_CONTROL_ACTION(0, InputHorseAttack, true);
			ENABLE_CONTROL_ACTION(0, InputMeleeAttack, true);
			ENABLE_CONTROL_ACTION(0, InputHorseMelee, true);

			bool attack = IsAttackPressed();
			if (!attack || _attackBusy)
			{
				return;
			}

			int now = GET_GAME_TIMER();
			if (now < _nextAttackMs)
			{
				return;
			}
			if (IS_PED_DEAD_OR_DYING(ped, true) || IS_PED_RAGDOLL(ped))
			{
				return;
			}

			_attackBusy = true;
			try
			{
				if (TryAnimalAttack(ped))
				{
					_nextAttackMs = GET_GAME_TIMER() + AttackCooldownMs;
				}
			}
			finally
			{
				_attackBusy = false;
			}
		}

		private bool IsAttackPressed()
		{
			if (IsJustPressed(InputAttack)
				|| IsJustPressed(InputAttack2)
				|| IsJustPressed(InputHorseAttack)
				|| IsJustPressed(InputMeleeAttack)
				|| IsJustPressed(InputHorseMelee))
			{
				return true;
			}

			// Raw Win32 edge — game control contexts often swallow LMB on animal peds.
			bool lmb = (GetAsyncKeyState(VkLButton) & 0x8000) != 0;
			bool fKey = (GetAsyncKeyState(VkF) & 0x8000) != 0
				|| Input.IsKeyDown(KeyCode.F);
			bool pressed = (lmb && !_lmbWasDown) || (fKey && !_fWasDown);
			_lmbWasDown = lmb;
			_fWasDown = fKey;
			return pressed;
		}

		private static bool IsJustPressed(uint control)
		{
			return IS_CONTROL_JUST_PRESSED(0, control)
				|| IS_DISABLED_CONTROL_JUST_PRESSED(0, control)
				|| IS_CONTROL_JUST_PRESSED(2, control)
				|| IS_DISABLED_CONTROL_JUST_PRESSED(2, control);
		}

		private bool TryAnimalAttack(int ped)
		{
			uint model = (uint)GET_ENTITY_MODEL(ped);
			AnimalAttackProfiles.Profile profile = AnimalAttackProfiles.Resolve(model);
			float radius = profile.Radius < 4.0f ? 4.0f : profile.Radius;
			int target = FindNearestAttackTarget(ped, radius);
			if (target == 0)
			{
				return false;
			}

			FaceEntity(ped, target);
			PlayAttackAnim(ped, profile.AnimDict, profile.AnimName);
			TASK_COMBAT_ANIMAL_CHARGE_PED(ped, target, true, 1, 1, 1, 0);

			APPLY_DAMAGE_TO_PED(target, profile.Damage, true, -1, ped);
			if (profile.Force > 0.0f)
			{
				SET_PED_TO_RAGDOLL(target, 1000, 1000, 0, false, false, "");
				Vector3 forward = GET_ENTITY_FORWARD_VECTOR(ped);
				SET_ENTITY_VELOCITY(
					target,
					forward.X * profile.Force,
					forward.Y * profile.Force,
					forward.Z * profile.Force + 1.2f);
			}
			return true;
		}

		private static void FaceEntity(int entity, int target)
		{
			Vector3 a = GET_ENTITY_COORDS(entity, true, true);
			Vector3 b = GET_ENTITY_COORDS(target, true, true);
			SET_ENTITY_HEADING(entity, GET_HEADING_FROM_VECTOR_2D(b.X - a.X, b.Y - a.Y));
		}

		private static void PlayAttackAnim(int ped, string dict, string name)
		{
			if (string.IsNullOrEmpty(dict) || string.IsNullOrEmpty(name) || !DOES_ANIM_DICT_EXIST(dict))
			{
				return;
			}

			REQUEST_ANIM_DICT(dict);
			int guard = 0;
			while (!HAS_ANIM_DICT_LOADED(dict) && guard++ < AnimLoadTimeout)
			{
				REQUEST_ANIM_DICT(dict);
				Wait(0);
			}
			if (!HAS_ANIM_DICT_LOADED(dict))
			{
				return;
			}

			TASK_PLAY_ANIM(ped, dict, name, 4.0f, 4.0f, -1, 0, 0.0f, false, 0, false, "", false);
			REMOVE_ANIM_DICT(dict);
		}

		private unsafe int FindNearestAttackTarget(int self, float radius)
		{
			Vector3 origin = GET_ENTITY_COORDS(self, true, true);
			int best = 0;
			float bestDist = radius;

			int itemSet = CREATE_ITEMSET(true);
			if (IS_ITEMSET_VALID(itemSet))
			{
				int size = _GET_ENTITIES_NEAR_POINT(origin.X, origin.Y, origin.Z, radius, itemSet, 1);
				for (int i = 0; i < size; i++)
				{
					int other = GET_INDEXED_ITEM_IN_ITEMSET(i, itemSet);
					if (!IsValidAttackTarget(self, other))
					{
						continue;
					}

					Vector3 c = GET_ENTITY_COORDS(other, true, true);
					float dist = Distance(origin, c);
					if (dist <= bestDist)
					{
						bestDist = dist;
						best = other;
					}
				}
				DESTROY_ITEMSET(itemSet);
			}

			if (best != 0)
			{
				return best;
			}

			// Fallback if itemset returns nothing.
			int closest = 0;
			if (GET_CLOSEST_PED(origin.X, origin.Y, origin.Z, radius, true, true, &closest, false, false, true, -1)
				&& IsValidAttackTarget(self, closest))
			{
				return closest;
			}
			return 0;
		}

		private static bool IsValidAttackTarget(int self, int other)
		{
			return other != 0
				&& other != self
				&& DOES_ENTITY_EXIST(other)
				&& IS_ENTITY_A_PED(other)
				&& !IS_PED_DEAD_OR_DYING(other, true);
		}

		private static float Distance(Vector3 a, Vector3 b)
		{
			float dx = a.X - b.X;
			float dy = a.Y - b.Y;
			float dz = a.Z - b.Z;
			return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
		}

		private static void EnsureCores(int ped, int player)
		{
			int h = _GET_ATTRIBUTE_CORE_VALUE(ped, PlayerModelOverride.PaHealth);
			int s = _GET_ATTRIBUTE_CORE_VALUE(ped, PlayerModelOverride.PaStamina);
			int d = _GET_ATTRIBUTE_CORE_VALUE(ped, PlayerModelOverride.PaDeadeye);
			if (h < PlayerModelOverride.CoreHealth
				|| s < PlayerModelOverride.CoreStamina
				|| d < PlayerModelOverride.CoreDeadeye)
			{
				PlayerModelOverride.RestoreStats(ped, player);
			}
		}
	}
}
