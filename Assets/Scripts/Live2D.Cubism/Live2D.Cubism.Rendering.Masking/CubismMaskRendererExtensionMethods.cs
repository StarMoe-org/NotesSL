using System;
using UnityEngine;

namespace Live2D.Cubism.Rendering.Masking
{
	internal static class CubismMaskRendererExtensionMethods
	{
		public static Bounds GetBounds(this CubismMaskRenderer[] self)
		{
			Bounds meshBounds = self[0].MeshBounds;
			Bounds meshBounds2 = self[0].MeshBounds;
			int num = self.Length;
			float num5;
			float num6;
			float num7;
			float num8;
			if (num < 2)
			{
				float num2 = meshBounds.center.x - meshBounds.extents.x;
				float num3 = meshBounds2.center.x + meshBounds2.extents.x;
				float num4 = meshBounds.center.y - meshBounds.extents.y;
				num5 = meshBounds2.center.y + meshBounds2.extents.y;
				num6 = num4;
				num7 = num3;
				num8 = num2;
				float num9 = (0f - num6) * 0.5f;
				float num10 = num6 + num9 - num9;
				float num11 = (num5 - num10) * 0.5f;
				float y = num10 + num11;
				float num12 = (0f - num8) * 0.5f;
				float num13 = num8 + num12 - num12;
				float num14 = (num7 - num13) * 0.5f;
				float x = num13 + num14;
				return new Bounds
				{
					center = new Vector3
					{
						x = x,
						y = y,
						z = meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f + (meshBounds2.center.z + meshBounds2.extents.z - (meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f)) * 0.5f
					},
					extents = new Vector3
					{
						x = num14,
						y = num11,
						z = (meshBounds2.center.z + meshBounds2.extents.z - (meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f)) * 0.5f
					}
				};
			}
			int num15 = BitConverter.SingleToInt32Bits(meshBounds.center.x - meshBounds.extents.x);
			int num16 = BitConverter.SingleToInt32Bits(meshBounds2.center.x + meshBounds2.extents.x);
			int num17 = BitConverter.SingleToInt32Bits(meshBounds.center.y - meshBounds.extents.y);
			int num18 = BitConverter.SingleToInt32Bits(meshBounds2.center.y + meshBounds2.extents.y);
			int num19 = num17;
			int num20 = num16;
			int num21 = num15;
			long num22 = 5L;
			int num23 = 5;
			Bounds meshBounds3;
			while (true)
			{
				if ((uint)(num23 + -4) >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				meshBounds3 = self[(nint)(num22 + -4L)].MeshBounds;
				num = self.Length;
				if (num23 + -3 >= num)
				{
					break;
				}
				int num24 = num23 + 1;
				long num25 = num22 + 1L;
				int num26 = num21 ^ ((num21 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.x - meshBounds3.extents.x)) & ((BitConverter.Int32BitsToSingle(num21) > meshBounds3.center.x - meshBounds3.extents.x) ? (-1) : 0));
				int num27 = num20 ^ ((num20 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.x + meshBounds3.extents.x)) & ((meshBounds3.center.x + meshBounds3.extents.x > BitConverter.Int32BitsToSingle(num20)) ? (-1) : 0));
				int num28 = num19 ^ ((num19 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.y - meshBounds3.extents.y)) & ((BitConverter.Int32BitsToSingle(num19) > meshBounds3.center.y - meshBounds3.extents.y) ? (-1) : 0));
				num18 ^= (num18 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.y + meshBounds3.extents.y)) & ((meshBounds3.center.y + meshBounds3.extents.y > BitConverter.Int32BitsToSingle(num18)) ? (-1) : 0);
				num19 = num28;
				num20 = num27;
				num21 = num26;
				num22 = num25;
				num23 = num24;
			}
			float num29 = BitConverter.Int32BitsToSingle(num21 ^ ((num21 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.x - meshBounds3.extents.x)) & ((BitConverter.Int32BitsToSingle(num21) > meshBounds3.center.x - meshBounds3.extents.x) ? (-1) : 0)));
			float num30 = BitConverter.Int32BitsToSingle(num20 ^ ((num20 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.x + meshBounds3.extents.x)) & ((meshBounds3.center.x + meshBounds3.extents.x > BitConverter.Int32BitsToSingle(num20)) ? (-1) : 0)));
			float num31 = BitConverter.Int32BitsToSingle(num19 ^ ((num19 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.y - meshBounds3.extents.y)) & ((BitConverter.Int32BitsToSingle(num19) > meshBounds3.center.y - meshBounds3.extents.y) ? (-1) : 0)));
			num5 = BitConverter.Int32BitsToSingle(num18 ^ ((num18 ^ BitConverter.SingleToInt32Bits(meshBounds3.center.y + meshBounds3.extents.y)) & ((meshBounds3.center.y + meshBounds3.extents.y > BitConverter.Int32BitsToSingle(num18)) ? (-1) : 0)));
			num6 = num31;
			num7 = num30;
			num8 = num29;
			float num32 = (0f - num6) * 0.5f;
			float num33 = num6 + num32 - num32;
			float num34 = (num5 - num33) * 0.5f;
			float y2 = num33 + num34;
			float num35 = (0f - num8) * 0.5f;
			float num36 = num8 + num35 - num35;
			float num37 = (num7 - num36) * 0.5f;
			float x2 = num36 + num37;
			return new Bounds
			{
				center = new Vector3
				{
					x = x2,
					y = y2,
					z = meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f + (meshBounds2.center.z + meshBounds2.extents.z - (meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f)) * 0.5f
				},
				extents = new Vector3
				{
					x = num37,
					y = num34,
					z = (meshBounds2.center.z + meshBounds2.extents.z - (meshBounds.center.z - meshBounds.extents.z + (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f - (0f - (meshBounds.center.z - meshBounds.extents.z)) * 0.5f)) * 0.5f
				}
			};
		}
	}
}
