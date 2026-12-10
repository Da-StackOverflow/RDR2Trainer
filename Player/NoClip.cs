using System;
using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	/// <summary>
	/// Camera-relative freemove with collision off (WASD / 空格升 / Ctrl降 / Shift加速).
	/// </summary>
	internal sealed class NoClip : UpdateableItem
	{
		private const uint InputMoveLr = 0x4D8FB4C1;   // INPUT_MOVE_LR
		private const uint InputMoveUd = 0xFDA83190;   // INPUT_MOVE_UD
		private const uint InputJump = 0xD9D0E1C0;     // INPUT_JUMP
		private const uint InputDuck = 0xDB096B85;     // INPUT_DUCK
		private const uint InputSprint = 0x8FFC75D6;   // INPUT_SPRINT

		private const float Deg2Rad = (float)(Math.PI / 180.0);
		private const float BaseSpeed = 0.005f;
		private const float SprintMul = 3.5f;

		public NoClip(string title) : base(title)
		{
		}

		protected override void OnActive()
		{
			SetTips("穿墙：WASD移动 空格上升 Ctrl下降 Shift加速");
		}

		protected override void OnInactive()
		{
			int entity = ResolveMoveEntity();
			if (entity == 0 || !DOES_ENTITY_EXIST(entity))
			{
				return;
			}

			SET_ENTITY_COLLISION(entity, true, true);
			SET_ENTITY_HAS_GRAVITY(entity, true);
			if (IS_ENTITY_A_PED(entity))
			{
				SET_PED_GRAVITY(entity, true);
				SET_PED_CAN_RAGDOLL(entity, true);
			}
			FREEZE_ENTITY_POSITION(entity, false);
		}

		protected override void OnUpdate()
		{
			int entity = ResolveMoveEntity();
			if (entity == 0 || !DOES_ENTITY_EXIST(entity))
			{
				return;
			}

			SET_ENTITY_COLLISION(entity, false, false);
			SET_ENTITY_HAS_GRAVITY(entity, false);
			if (IS_ENTITY_A_PED(entity))
			{
				SET_PED_GRAVITY(entity, false);
				SET_PED_CAN_RAGDOLL(entity, false);
			}
			FREEZE_ENTITY_POSITION(entity, true);

			const int pad = 0;
			float lr = GET_CONTROL_NORMAL(pad, InputMoveLr);
			float ud = GET_CONTROL_NORMAL(pad, InputMoveUd);
			bool up = IS_CONTROL_PRESSED(pad, InputJump) || IS_DISABLED_CONTROL_PRESSED(pad, InputJump);
			bool down = IS_CONTROL_PRESSED(pad, InputDuck) || IS_DISABLED_CONTROL_PRESSED(pad, InputDuck);
			bool sprint = IS_CONTROL_PRESSED(pad, InputSprint) || IS_DISABLED_CONTROL_PRESSED(pad, InputSprint);

			if (Math.Abs(lr) < 0.08f && Math.Abs(ud) < 0.08f && !up && !down)
			{
				SET_ENTITY_VELOCITY(entity, 0.0f, 0.0f, 0.0f);
				return;
			}

			Vector3 camRot = GET_GAMEPLAY_CAM_ROT(2);
			float pitch = camRot.X * Deg2Rad;
			float yaw = camRot.Z * Deg2Rad;
			float cosPitch = (float)Math.Cos(pitch);
			float sinPitch = (float)Math.Sin(pitch);
			float cosYaw = (float)Math.Cos(yaw);
			float sinYaw = (float)Math.Sin(yaw);

			// Camera forward / right (Z-up).
			float fx = -sinYaw * cosPitch;
			float fy = cosYaw * cosPitch;
			float fz = sinPitch;
			float rx = cosYaw;
			float ry = sinYaw;

			float speed = sprint ? BaseSpeed * SprintMul : BaseSpeed;
			// Move UD: stick forward is typically negative on MOVE_UD.
			float mx = (fx * -ud + rx * lr) * speed;
			float my = (fy * -ud + ry * lr) * speed;
			float mz = (fz * -ud) * speed;
			if (up)
			{
				mz += speed;
			}
			if (down)
			{
				mz -= speed;
			}

			Vector3 pos = GET_ENTITY_COORDS(entity, true, true);
			SET_ENTITY_COORDS_NO_OFFSET(entity, pos.X + mx, pos.Y + my, pos.Z + mz, false, false, false);
			SET_ENTITY_VELOCITY(entity, 0.0f, 0.0f, 0.0f);
			SET_ENTITY_HEADING(entity, camRot.Z);
		}

		private static int ResolveMoveEntity()
		{
			int ped = PlayerPed;
			if (IS_PED_ON_MOUNT(ped))
			{
				int mount = GET_MOUNT(ped);
				if (DOES_ENTITY_EXIST(mount))
				{
					return mount;
				}
			}

			if (IS_PED_IN_ANY_VEHICLE(ped, false))
			{
				int veh = GET_VEHICLE_PED_IS_IN(ped, false);
				if (DOES_ENTITY_EXIST(veh))
				{
					return veh;
				}
			}

			return ped;
		}
	}
}
