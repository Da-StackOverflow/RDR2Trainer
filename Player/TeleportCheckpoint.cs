using System;
using ScriptUI;
using static ScriptUI.Functions;
using static Player.PlayerResources;

namespace Player
{
	/// <summary>
	/// RDR2 has no GET_FIRST_BLIP_INFO_ID; scan blip handles and prefer static minimap objectives.
	/// </summary>
	internal sealed class TeleportCheckpoint : TriggerItem
	{
		private const int MaxBlipHandle = 2048;
		private const int MaxCandidates = 24;
		private const float MovingBlipDistance = 1.0f;

		public TeleportCheckpoint(string caption) : base(caption)
		{
		}

		protected override unsafe void OnExecute()
		{
			if (!TryGetCheckpointCoord(out Vector3 coords))
			{
				SetTips("没有找到任务检查点");
				return;
			}

			int e = PlayerPed;
			if (IS_PED_ON_MOUNT(e))
			{
				e = GET_MOUNT(e);
			}
			else if (IS_PED_IN_ANY_VEHICLE(e, false))
			{
				e = GET_VEHICLE_PED_IS_USING(e);
			}

			coords = MoveToward(coords, GET_ENTITY_COORDS(e, true, true), 4.0f);

			if (Math.Abs(coords.Z) < 0.01f)
			{
				bool groundFound = false;
				foreach (float height in GroundCheckHeight)
				{
					SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, height, false, false, true);
					Wait(100);
					if (GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, height, &coords.Z, false))
					{
						groundFound = true;
						coords.Z += 1.0f;
						break;
					}
				}

				if (!groundFound)
				{
					coords.Z = 1000.0f;
				}
			}
			else
			{
				coords.Z += 1.0f;
			}

			SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, coords.Z, false, false, true);
			Wait(0);
			SetTips("成功传送");
		}

		private static bool TryGetCheckpointCoord(out Vector3 coords)
		{
			coords = new Vector3();
			int[] blips = new int[MaxCandidates];
			int count = CollectCandidates(blips, preferStatic: true);
			if (count == 0)
			{
				count = CollectCandidates(blips, preferStatic: false);
			}
			if (count == 0)
			{
				return false;
			}

			Vector3[] before = new Vector3[count];
			for (int i = 0; i < count; i++)
			{
				before[i] = GET_BLIP_COORDS(blips[i]);
			}

			Wait(200);

			int write = 0;
			for (int i = 0; i < count; i++)
			{
				if (!DOES_BLIP_EXIST(blips[i]))
				{
					continue;
				}

				Vector3 after = GET_BLIP_COORDS(blips[i]);
				if (VDIST(before[i].X, before[i].Y, before[i].Z, after.X, after.Y, after.Z) > MovingBlipDistance)
				{
					continue;
				}

				blips[write] = blips[i];
				write++;
			}
			count = write;
			if (count == 0)
			{
				return false;
			}

			bool found = false;
			bool foundNotBehind = false;
			float bestDist = float.MaxValue;
			Vector3 player = GET_ENTITY_COORDS(PlayerPed, true, true);
			GetTravelForward(out Vector3 forward);

			for (int i = 0; i < count; i++)
			{
				Vector3 blipCoord = GET_BLIP_COORDS(blips[i]);
				bool behind = IsBehind(player, forward, blipCoord);
				float z = Math.Abs(blipCoord.Z) < 0.01f ? player.Z : blipCoord.Z;
				float dist = VDIST(player.X, player.Y, player.Z, blipCoord.X, blipCoord.Y, z);

				bool better;
				if (!behind && !foundNotBehind)
				{
					better = true;
				}
				else if (behind && foundNotBehind)
				{
					better = false;
				}
				else
				{
					better = !found || dist < bestDist;
				}

				if (!better)
				{
					continue;
				}

				found = true;
				foundNotBehind = !behind;
				bestDist = dist;
				coords = blipCoord;
			}

			return found;
		}

		private static int CollectCandidates(int[] blips, bool preferStatic)
		{
			int playerBlip = GET_MAIN_PLAYER_BLIP_ID();
			int count = 0;
			for (int handle = 1; handle < MaxBlipHandle && count < MaxCandidates; handle++)
			{
				if (handle == playerBlip || !DOES_BLIP_EXIST(handle))
				{
					continue;
				}
				if (!IS_BLIP_ON_MINIMAP(handle))
				{
					continue;
				}

				bool attached = _IS_BLIP_ATTACHED_TO_ANY_ENTITY(handle);
				if (preferStatic && attached)
				{
					continue;
				}
				if (!preferStatic && !attached)
				{
					continue;
				}

				Vector3 c = GET_BLIP_COORDS(handle);
				if (c.X == 0.0f && c.Y == 0.0f && c.Z == 0.0f)
				{
					continue;
				}

				blips[count++] = handle;
			}
			return count;
		}

		private static Vector3 MoveToward(Vector3 coords, Vector3 target, float distance)
		{
			float dx = target.X - coords.X;
			float dy = target.Y - coords.Y;
			float dz = target.Z - coords.Z;
			float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
			if (dist <= distance + 2.0f || dist < 0.01f)
			{
				return coords;
			}

			float scale = distance / dist;
			return new Vector3(coords.X + dx * scale, coords.Y + dy * scale, coords.Z + dz * scale);
		}

		private static void GetTravelForward(out Vector3 forward)
		{
			int entity = PlayerPed;
			if (IS_PED_ON_MOUNT(entity))
			{
				entity = GET_MOUNT(entity);
			}
			else if (IS_PED_IN_ANY_VEHICLE(entity, false))
			{
				entity = GET_VEHICLE_PED_IS_USING(entity);
			}

			Vector3 velocity = GET_ENTITY_SPEED_VECTOR(entity, false);
			float speed = (float)Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y + velocity.Z * velocity.Z);
			if (speed > 3.0f)
			{
				forward = new Vector3(velocity.X / speed, velocity.Y / speed, velocity.Z / speed);
				return;
			}

			forward = GET_ENTITY_FORWARD_VECTOR(entity);
		}

		private static bool IsBehind(Vector3 player, Vector3 forward, Vector3 coord)
		{
			float dx = coord.X - player.X;
			float dy = coord.Y - player.Y;
			float dz = coord.Z - player.Z;
			float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
			if (dist < 0.01f)
			{
				return false;
			}

			float dot = (dx * forward.X + dy * forward.Y + dz * forward.Z) / dist;
			return dot < -0.35f;
		}
	}
}
