using System;
using System.Runtime.CompilerServices;
using static ScriptUI.Functions;

namespace ScriptUI
{
	/// <summary>
	/// Reliable ground teleport: freeze, probe a short height list at the destination,
	/// then place on ground. Never leaves the entity at a high fallback Z.
	/// </summary>
	public static unsafe class TeleportGround
	{
		// Common RDR2 elevations first; covers plains/towns/mountains without hundreds of waits.
		private static readonly float[] ProbeHeights =
		[
			100f, 150f, 50f, 0f, 200f, 250f, 300f, 350f, 400f, 450f, 500f,
			600f, 700f, 800f, 1000f, 1200f, 1500f, 2000f, 2500f,
			-50f, -100f, -200f
		];

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool TryReadGround(float x, float y, float fromZ, out float groundZ)
		{
			float z = 0f;
			if (!GET_GROUND_Z_FOR_3D_COORD(x, y, fromZ, &z, false))
			{
				groundZ = 0f;
				return false;
			}
			groundZ = z;
			// Reject near-zero / nonsense readings.
			return Math.Abs(groundZ) > 0.01f;
		}

		/// <summary>
		/// Moves <paramref name="entity"/> to (x,y) on solid ground. On failure restores the previous position.
		/// </summary>
		public static bool TryTeleport(int entity, float x, float y)
		{
			Vector3 old = GET_ENTITY_COORDS(entity, true, true);
			FREEZE_ENTITY_POSITION(entity, true);
			SET_ENTITY_VELOCITY(entity, 0f, 0f, 0f);

			SET_FOCUS_POS_AND_VEL(x, y, 100f, 0f, 0f, 0f);

			for (int i = 0; i < ProbeHeights.Length; i++)
			{
				float height = ProbeHeights[i];
				SET_ENTITY_COORDS_NO_OFFSET(entity, x, y, height, false, false, true);
				REQUEST_COLLISION_AT_COORD(x, y, height);

				for (int frame = 0; frame < 8; frame++)
				{
					Native.Sleep(0);
					REQUEST_COLLISION_AT_COORD(x, y, height);
					float fromZ = height > 0f ? height + 50f : 200f;
					if (!TryReadGround(x, y, fromZ, out float groundZ) && !TryReadGround(x, y, 1000f, out groundZ))
					{
						continue;
					}

					// Ground should sit below the probe point when probing from above.
					if (height > 0f && groundZ > height + 5f)
					{
						continue;
					}

					SET_ENTITY_COORDS_NO_OFFSET(entity, x, y, groundZ + 1.0f, false, false, true);
					SET_ENTITY_VELOCITY(entity, 0f, 0f, 0f);
					FREEZE_ENTITY_POSITION(entity, false);
					CLEAR_FOCUS();
					return true;
				}
			}

			SET_ENTITY_COORDS_NO_OFFSET(entity, old.X, old.Y, old.Z, false, false, true);
			SET_ENTITY_VELOCITY(entity, 0f, 0f, 0f);
			FREEZE_ENTITY_POSITION(entity, false);
			CLEAR_FOCUS();
			return false;
		}

		/// <summary>
		/// Resolve ground Z only (for display). May briefly focus streaming; does not move the player.
		/// </summary>
		public static bool TryResolve(float x, float y, out float groundZ, int streamEntity = 0)
		{
			groundZ = 0f;
			if (TryReadGround(x, y, 1000f, out groundZ))
			{
				return true;
			}

			if (streamEntity == 0)
			{
				SET_FOCUS_POS_AND_VEL(x, y, 100f, 0f, 0f, 0f);
				for (int i = 0; i < ProbeHeights.Length; i++)
				{
					REQUEST_COLLISION_AT_COORD(x, y, ProbeHeights[i]);
					Native.Sleep(0);
					if (TryReadGround(x, y, ProbeHeights[i] > 0f ? ProbeHeights[i] + 50f : 1000f, out groundZ))
					{
						CLEAR_FOCUS();
						return true;
					}
				}
				CLEAR_FOCUS();
				return false;
			}

			Vector3 old = GET_ENTITY_COORDS(streamEntity, true, true);
			bool ok = TryTeleport(streamEntity, x, y);
			if (ok)
			{
				groundZ = GET_ENTITY_COORDS(streamEntity, true, true).Z - 1.0f;
				// Put the entity back when caller only wanted the Z value.
				SET_ENTITY_COORDS_NO_OFFSET(streamEntity, old.X, old.Y, old.Z, false, false, true);
			}
			return ok;
		}
	}
}
