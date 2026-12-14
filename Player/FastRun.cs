using System;
using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

/// <summary>
/// RDR2 ignores SET_PED_MOVE_RATE_OVERRIDE above ~1.15, and locomotion
/// overrides SET_ENTITY_VELOCITY on the player ped. Noticeable fast-run
/// therefore needs a small per-frame coord push while anim rate stays capped.
/// </summary>
[Update]
internal sealed partial class FastRun
{
	private const uint InputMoveLr = 0x4D8FB4C1;
	private const uint InputMoveUd = 0xFDA83190;
	private const float Deg2Rad = (float)(Math.PI / 180.0);
	// Strictly under the engine reject threshold (>1.15 does nothing).
	private const float RateCap = 1.14f;
	private const float BoostWalk = 15f;
	private const float BoostRun = 25f;
	private const float BoostSprint = 15f;

	[On]
	private void Activate()
	{
		SetTips("快速奔跑已开启");
	}

	[Off]
	private void Deactivate()
	{
		int ped = PlayerPed;
		if (!DOES_ENTITY_EXIST(ped))
		{
			return;
		}

		SET_PED_MOVE_RATE_OVERRIDE(ped, 1.0f);
		SET_PED_MIN_MOVE_BLEND_RATIO(ped, 0.0f);
		if (IS_PED_ON_MOUNT(ped))
		{
			int mount = GET_MOUNT(ped);
			if (DOES_ENTITY_EXIST(mount))
			{
				SET_PED_MOVE_RATE_OVERRIDE(mount, 1.0f);
				SET_PED_MIN_MOVE_BLEND_RATIO(mount, 0.0f);
			}
		}
	}

	[Pending]
	private void Tick()
	{
		int ped = PlayerPed;
		if (!DOES_ENTITY_EXIST(ped)
			|| IS_PED_RAGDOLL(ped)
			|| IS_PED_DEAD_OR_DYING(ped, true)
			|| IS_PED_IN_ANY_VEHICLE(ped, false))
		{
			return;
		}

		int movePed = ped;
		if (IS_PED_ON_MOUNT(ped))
		{
			int mount = GET_MOUNT(ped);
			if (!DOES_ENTITY_EXIST(mount))
			{
				return;
			}
			movePed = mount;
		}
		else if (!IS_PED_ON_FOOT(ped))
		{
			return;
		}

		_CLEAR_PED_DESIRED_LOCO_MOTION_TYPE(ped);
		SET_PED_CONFIG_FLAG(ped, 427, true);

		float lr = GET_CONTROL_NORMAL(0, InputMoveLr);
		float ud = GET_CONTROL_NORMAL(0, InputMoveUd);
		bool stickMove = Math.Abs(lr) > 0.15f || Math.Abs(ud) > 0.15f;
		bool locoMove = IS_PED_SPRINTING(ped) || IS_PED_RUNNING(ped) || IS_PED_WALKING(ped)
			|| IS_PED_SPRINTING(movePed) || IS_PED_RUNNING(movePed) || IS_PED_WALKING(movePed);
		if (!stickMove && !locoMove)
		{
			return;
		}

		SET_PED_MAX_MOVE_BLEND_RATIO(movePed, 3.0f);
		SET_PED_MOVE_RATE_OVERRIDE(movePed, RateCap);

		float boost = BoostWalk;
		if (IS_PED_SPRINTING(ped) || IS_PED_SPRINTING(movePed))
		{
			boost = BoostSprint;
		}
		else if (IS_PED_RUNNING(ped) || IS_PED_RUNNING(movePed))
		{
			boost = BoostRun;
		}

		float dt = GET_FRAME_TIME();
		if (dt <= 0.0f || dt > 0.1f)
		{
			dt = 0.016f;
		}

		float dx;
		float dy;
		if (stickMove)
		{
			Vector3 camRot = GET_GAMEPLAY_CAM_ROT(2);
			float yaw = camRot.Z * Deg2Rad;
			float cosYaw = (float)Math.Cos(yaw);
			float sinYaw = (float)Math.Sin(yaw);
			float fx = -sinYaw;
			float fy = cosYaw;
			float rx = cosYaw;
			float ry = sinYaw;
			dx = fx * -ud + rx * lr;
			dy = fy * -ud + ry * lr;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			if (len < 0.01f)
			{
				Vector3 fwd = GET_ENTITY_FORWARD_VECTOR(movePed);
				dx = fwd.X;
				dy = fwd.Y;
			}
			else
			{
				dx /= len;
				dy /= len;
			}
		}
		else
		{
			Vector3 fwd = GET_ENTITY_FORWARD_VECTOR(movePed);
			dx = fwd.X;
			dy = fwd.Y;
		}

		float step = boost * dt;
		Vector3 pos = GET_ENTITY_COORDS(movePed, true, true);
		SET_ENTITY_COORDS_NO_OFFSET(movePed, pos.X + dx * step, pos.Y + dy * step, pos.Z, false, false, false);
	}
}
