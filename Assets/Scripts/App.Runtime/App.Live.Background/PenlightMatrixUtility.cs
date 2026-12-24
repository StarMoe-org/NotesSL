using System;
using Cpp2CS;
using Unity.Mathematics;

namespace App.Live.Background
{
	internal static class PenlightMatrixUtility
	{
		public static void CalcSeatLayout(int index, int colCount, int rowCount, float colDistance, float rowDistance, out uint seed, out float posX, out float posZ)
		{
			seed = (uint)(((index & 0x7FFFFFFF) << 1) + 123);
			float num;
			if (colCount < 2)
			{
				num = 0f;
			}
			else
			{
				int num2 = index;
				int num3 = index;
				int num4 = colCount;
				int num5 = num3;
				num = ((float)(num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * colCount) / (float)(colCount + -1) + -0.5f) * colDistance;
			}
			posX = num;
			float num6;
			if (rowCount < 2)
			{
				num6 = 0f;
			}
			else
			{
				int num7 = index;
				int num8 = colCount;
				int num9 = num7;
				num6 = ((float)(num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				}) / (float)(rowCount + -1) + -0.5f) * rowDistance;
			}
			posZ = num6;
		}

		public static float3 CalcOrigin(ref Unity.Mathematics.Random rand, float posX, float posZ)
		{
			Unity.Mathematics.Random random = rand;
			rand = new Unity.Mathematics.Random
			{
				state = (uint)((int)(random.state ^ ((random.state & 0x7FFFF) << 13) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state & 0x7FFFFFF) ^ ((random.state & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) << 5) ^ ((((((((random.state & 0x7FFFF) ^ ((random.state & 0x3F) << 13)) & 0x7FFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 5)) & 0x7FFFF) << 13) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF) ^ ((((((((((((random.state & 0x7FFFFFF) ^ ((random.state & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) ^ ((((((random.state & 0x3FFFFF) ^ ((random.state & 0x1FF) << 13)) & 0x3FFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) << 5)) & 0x7FFFFFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) << 5)) ^ ((((((((int)(((((((random.state & 0x7FFFF) ^ ((random.state & 0x3F) << 13)) & 0x7FFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 5)) & 0x7FFFF) ^ ((((int)(((random.state & 0x3F) ^ ((((random.state >> 17) & 0x3F) ^ ((random.state >> 4) & 0x3F)) & 0x3F)) & 0x3F) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 5)) & 0x3F) << 13)) & 0x7FFFF) ^ (int)(((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x7FFFF) ^ ((((((int)(((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 13)) & 0x3FFF) ^ (int)((((((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF) ^ ((((((random.state >> 12) & 0x3FFF) ^ ((random.state & 0x1FFF) << 1)) & 0x3FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x3FFF)) & 0x3FFF) ^ ((((((((random.state >> 4) & 0x3FFF) ^ ((random.state & 0x1F) << 9)) & 0x3FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x3FFF) ^ ((((random.state & 0x1FFF) ^ ((((random.state >> 17) & 0x1FFF) ^ ((random.state >> 4) & 0x1FFF)) & 0x1FFF)) & 0x1FFF) << 1)) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 5)) & 0x7FFFF) << 13) ^ (((int)(((((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF) ^ ((((((((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF) ^ ((((((random.state >> 7) & 0x7FFF) ^ ((random.state & 0x1FF) << 6)) & 0x7FFF) ^ (byte)((byte)(random.state >> 24) ^ (byte)((random.state >> 11) & 0xFF))) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 1)) & 0x7FFF) ^ (((((((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7) ^ ((((random.state >> 24) & 7) ^ ((random.state >> 11) & 7)) & 7)) & 7) ^ ((((((random.state >> 16) & 7) ^ ((random.state >> 3) & 7)) & 7) ^ ((((((random.state >> 11) & 7) ^ ((random.state & 1) << 2)) & 7) ^ ((((random.state >> 28) & 7) ^ ((random.state >> 15) & 7)) & 7)) & 7)) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ (((((((int)((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF) ^ ((((int)(((random.state & 0x3F) ^ ((((random.state >> 17) & 0x3F) ^ ((random.state >> 4) & 0x3F)) & 0x3F)) & 0x3F) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 5)) & 0x3F) << 9)) & 0x7FFF) ^ (int)(((((((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF) ^ ((((random.state >> 16) & 0x7FF) ^ ((random.state >> 3) & 0x7FF)) & 0x7FF)) & 0x7FF) ^ ((((((((random.state >> 8) & 0x7FF) ^ ((random.state & 0x3F) << 5)) & 0x7FF) ^ (((random.state >> 25) ^ ((random.state >> 12) & 0x7F)) & 0x7F)) & 0x7FF) ^ ((((((random.state >> 3) & 0x7FF) ^ ((random.state & 1) << 10)) & 0x7FF) ^ ((((random.state >> 20) & 0x7FF) ^ ((random.state >> 7) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((int)(((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 13)) & 0x3FFF) ^ (int)((((((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF) ^ ((((((random.state >> 12) & 0x3FFF) ^ ((random.state & 0x1FFF) << 1)) & 0x3FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x3FFF)) & 0x3FFF) ^ ((((((((random.state >> 4) & 0x3FFF) ^ ((random.state & 0x1F) << 9)) & 0x3FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x3FFF) ^ ((((random.state & 0x1FFF) ^ ((((random.state >> 17) & 0x1FFF) ^ ((random.state >> 4) & 0x1FFF)) & 0x1FFF)) & 0x1FFF) << 1)) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF) ^ ((((((int)(((((((((((((random.state & 0x7FFFFFF) ^ ((random.state & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) ^ ((((((random.state & 0x3FFFFF) ^ ((random.state & 0x1FF) << 13)) & 0x3FFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) << 5)) & 0x7FFFFFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) ^ ((((((((((((random.state & 0x3FFFFF) ^ ((random.state & 0x1FF) << 13)) & 0x3FFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) ^ ((((((random.state & 0x1FFFF) ^ ((random.state & 0xF) << 13)) & 0x1FFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x1FFFF) << 5)) & 0x3FFFFF) ^ ((((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) ^ ((((random.state & 0xF) ^ ((((random.state >> 17) & 0xF) ^ ((random.state >> 4) & 0xF)) & 0xF)) & 0xF) << 5)) & 0x1FF) << 13)) & 0x3FFFFF) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) << 5)) & 0x7FFFFFF) ^ ((((((((int)(((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 13)) & 0x3FFF) ^ (int)((((((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF) ^ ((((((random.state >> 12) & 0x3FFF) ^ ((random.state & 0x1FFF) << 1)) & 0x3FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x3FFF)) & 0x3FFF) ^ ((((((((random.state >> 4) & 0x3FFF) ^ ((random.state & 0x1F) << 9)) & 0x3FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x3FFF) ^ ((((random.state & 0x1FFF) ^ ((((random.state >> 17) & 0x1FFF) ^ ((random.state >> 4) & 0x1FFF)) & 0x1FFF)) & 0x1FFF) << 1)) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((int)(((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) ^ ((((random.state & 0xF) ^ ((((random.state >> 17) & 0xF) ^ ((random.state >> 4) & 0xF)) & 0xF)) & 0xF) << 5)) & 0x1FF) ^ (((int)((((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF) ^ ((((((random.state >> 12) & 0x1FF) ^ ((random.state & 0xFF) << 1)) & 0x1FF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x1FF)) & 0x1FF) ^ (((int)((((random.state >> 4) & 0x1FF) ^ ((((random.state >> 21) & 0x1FF) ^ ((random.state >> 8) & 0x1FF)) & 0x1FF)) & 0x1FF) ^ ((byte)((byte)(random.state & 0xFF) ^ (byte)((byte)((random.state >> 17) & 0xFF) ^ (byte)((random.state >> 4) & 0xFF))) << 1)) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((int)(((((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF) ^ ((((((((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF) ^ ((((((random.state >> 7) & 0x7FFF) ^ ((random.state & 0x1FF) << 6)) & 0x7FFF) ^ (byte)((byte)(random.state >> 24) ^ (byte)((random.state >> 11) & 0xFF))) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 1)) & 0x7FFF) ^ (((((((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7) ^ ((((random.state >> 24) & 7) ^ ((random.state >> 11) & 7)) & 7)) & 7) ^ ((((((random.state >> 16) & 7) ^ ((random.state >> 3) & 7)) & 7) ^ ((((((random.state >> 11) & 7) ^ ((random.state & 1) << 2)) & 7) ^ ((((random.state >> 28) & 7) ^ ((random.state >> 15) & 7)) & 7)) & 7)) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ (((((((int)((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF) ^ ((((int)(((random.state & 0x3F) ^ ((((random.state >> 17) & 0x3F) ^ ((random.state >> 4) & 0x3F)) & 0x3F)) & 0x3F) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 5)) & 0x3F) << 9)) & 0x7FFF) ^ (int)(((((((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF) ^ ((((random.state >> 16) & 0x7FF) ^ ((random.state >> 3) & 0x7FF)) & 0x7FF)) & 0x7FF) ^ ((((((((random.state >> 8) & 0x7FF) ^ ((random.state & 0x3F) << 5)) & 0x7FF) ^ (((random.state >> 25) ^ ((random.state >> 12) & 0x7F)) & 0x7F)) & 0x7FF) ^ ((((((random.state >> 3) & 0x7FF) ^ ((random.state & 1) << 10)) & 0x7FF) ^ ((((random.state >> 20) & 0x7FF) ^ ((random.state >> 7) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((int)(((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) ^ (((((byte)(random.state & 1) != ((((byte)((random.state >> 17) & 1) != (byte)((random.state >> 4) & 1)) ? 1u : 0u) & 1u)) ? 1 : 0) & 1) << 13)) & 0x3FFF) ^ (int)((((((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF) ^ ((((((random.state >> 12) & 0x3FFF) ^ ((random.state & 0x1FFF) << 1)) & 0x3FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x3FFF)) & 0x3FFF) ^ ((((((((random.state >> 4) & 0x3FFF) ^ ((random.state & 0x1F) << 9)) & 0x3FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x3FFF) ^ ((((random.state & 0x1FFF) ^ ((((random.state >> 17) & 0x1FFF) ^ ((random.state >> 4) & 0x1FFF)) & 0x1FFF)) & 0x1FFF) << 1)) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) << 5))
			};
			return new float3
			{
				x = (BitConverter.Int32BitsToSingle((int)((random.state >> 9) | 0x3F800000)) + -1f) * 0.4f + -0.2f + posX,
				y = (BitConverter.Int32BitsToSingle((int)((((((((((((((random.state >> 9) ^ ((random.state & 0x7FFFF) << 4)) & 0x7FFFFF) ^ (((random.state >> 26) ^ ((random.state >> 13) & 0x3F)) & 0x3F)) & 0x7FFFFF) ^ ((((((random.state >> 4) & 0x7FFFFF) ^ ((random.state & 0x3FFF) << 9)) & 0x7FFFFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFFFF)) & 0x7FFFFF) ^ ((((((((random.state & 0x7FFFF) ^ ((random.state & 0x3F) << 13)) & 0x7FFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 5)) & 0x7FFFF) << 4)) & 0x7FFFFF) ^ (((((((random.state >> 26) ^ ((random.state >> 13) & 0x3F)) & 0x3F) ^ ((((random.state >> 21) & 0x3F) ^ ((random.state >> 8) & 0x3F)) & 0x3F)) & 0x3F) ^ ((((((((random.state >> 13) & 0x3F) ^ (random.state & 0x3F)) & 0x3F) ^ (((random.state >> 30) ^ ((random.state >> 17) & 3)) & 3)) & 0x3F) ^ ((((((random.state >> 8) & 0x3F) ^ ((random.state & 1) << 5)) & 0x3F) ^ ((((random.state >> 25) & 0x3F) ^ ((random.state >> 12) & 0x3F)) & 0x3F)) & 0x3F)) & 0x3F)) & 0x3F)) & 0x7FFFFF) ^ ((((((((((((random.state >> 4) & 0x7FFFFF) ^ ((random.state & 0x3FFF) << 9)) & 0x7FFFFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFFFF) ^ ((((((random.state & 0x3FFFFF) ^ ((random.state & 0x1FF) << 13)) & 0x3FFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) << 1)) & 0x7FFFFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 9)) & 0x7FFFFF) ^ (((((((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF) ^ ((((random.state >> 16) & 0x7FF) ^ ((random.state >> 3) & 0x7FF)) & 0x7FF)) & 0x7FF) ^ ((((((((random.state >> 8) & 0x7FF) ^ ((random.state & 0x3F) << 5)) & 0x7FF) ^ (((random.state >> 25) ^ ((random.state >> 12) & 0x7F)) & 0x7F)) & 0x7FF) ^ ((((((random.state >> 3) & 0x7FF) ^ ((random.state & 1) << 10)) & 0x7FF) ^ ((((random.state >> 20) & 0x7FF) ^ ((random.state >> 7) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FF)) & 0x7FFFFF)) & 0x7FFFFF) | 0x3F800000)) + -1f) * 0.16f + -0.08f,
				z = (BitConverter.Int32BitsToSingle((int)((((((((random.state >> 9) ^ ((random.state & 0x7FFFF) << 4)) & 0x7FFFFF) ^ (((random.state >> 26) ^ ((random.state >> 13) & 0x3F)) & 0x3F)) & 0x7FFFFF) ^ ((((((random.state >> 4) & 0x7FFFFF) ^ ((random.state & 0x3FFF) << 9)) & 0x7FFFFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFFFF)) & 0x7FFFFF) | 0x3F800000)) + -1f) * 0.2f + -0.1f + posZ
			};
		}

		public static float SampleWave(PenlightWaveType type, float phase)
		{
			if (type > PenlightWaveType.Square)
			{
				if (type != PenlightWaveType.Triangle)
				{
					float num2;
					if (type != PenlightWaveType.Saw)
					{
						if (type != PenlightWaveType.SmoothCos)
						{
							return (float)NativeImports.cos(phase);
						}
						double num = NativeImports.cos(phase);
						num2 = (((uint)(BitConverter.SingleToInt32Bits(((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) < 0f)) ? (((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) : 0f) * (((uint)(BitConverter.SingleToInt32Bits(((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) < 0f)) ? (((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) : 0f) * (3f - ((((uint)(BitConverter.SingleToInt32Bits(((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) < 0f)) ? (((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) : 0f) + (((uint)(BitConverter.SingleToInt32Bits(((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) < 0f)) ? (((uint)(BitConverter.SingleToInt32Bits(((float)num + 1f) * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(((float)num + 1f) * 0.5f > 1f)) ? (((float)num + 1f) * 0.5f) : 1f) : 0f)));
					}
					else
					{
						float num3 = phase / (MathF.PI * 2f);
						num2 = num3 - (float)Math.Floor(num3);
					}
					return num2 + num2 + -1f;
				}
				float num4 = phase / (MathF.PI * 2f);
				return Math.Abs(num4 - (float)Math.Floor(num4) + -0.5f) * 4f + -1f;
			}
			switch (type)
			{
			case PenlightWaveType.Square:
				return (!((float)NativeImports.cos(phase) >= 0f)) ? (-1f) : 1f;
			case PenlightWaveType.Sin:
				return (float)NativeImports.sin(phase);
			}
			return (float)NativeImports.cos(phase);
		}

		public static float CalcSwingAngle(ref Unity.Mathematics.Random rand, float phase, PenlightWaveType waveA, PenlightWaveType waveB, float angleMin, float angleMax)
		{
			float num = SampleWave(waveA, phase);
			float num2 = SampleWave(waveB, phase);
			Unity.Mathematics.Random random = rand;
			rand = new Unity.Mathematics.Random
			{
				state = (random.state ^ ((random.state & 0x7FFFF) << 13) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state & 0x7FFFFFF) ^ ((random.state & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) << 5) ^ ((((((((random.state & 0x7FFFF) ^ ((random.state & 0x3F) << 13)) & 0x7FFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 5)) & 0x7FFFF) << 13) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF) ^ ((((((((((((random.state & 0x7FFFFFF) ^ ((random.state & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) ^ ((((((random.state & 0x3FFFFF) ^ ((random.state & 0x1FF) << 13)) & 0x3FFFFF) ^ (((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF)) & 0x3FFFFF) << 5)) & 0x7FFFFFF) ^ ((((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) ^ ((((random.state & 0x1FF) ^ ((((random.state >> 17) & 0x1FF) ^ ((random.state >> 4) & 0x1FF)) & 0x1FF)) & 0x1FF) << 5)) & 0x3FFF) << 13)) & 0x7FFFFFF) ^ (((((((random.state >> 17) ^ ((random.state >> 4) & 0x7FFF)) & 0x7FFF) ^ ((((((random.state >> 12) & 0x7FFF) ^ ((random.state & 0x3FFF) << 1)) & 0x7FFF) ^ (((random.state >> 29) ^ ((random.state >> 16) & 7)) & 7)) & 0x7FFF)) & 0x7FFF) ^ ((((((((random.state >> 4) & 0x7FFF) ^ ((random.state & 0x3F) << 9)) & 0x7FFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFF) ^ ((((((random.state & 0x3FFF) ^ ((random.state & 1) << 13)) & 0x3FFF) ^ ((((random.state >> 17) & 0x3FFF) ^ ((random.state >> 4) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) << 1)) & 0x7FFF)) & 0x7FFF)) & 0x7FFFFFF) << 5))
			};
			return (num + (num2 - num) * (BitConverter.Int32BitsToSingle((int)((random.state >> 9) | 0x3F800000)) + -1f)) * ((angleMax - angleMin) * (BitConverter.Int32BitsToSingle((int)((((((((random.state >> 9) ^ ((random.state & 0x7FFFF) << 4)) & 0x7FFFFF) ^ (((random.state >> 26) ^ ((random.state >> 13) & 0x3F)) & 0x3F)) & 0x7FFFFF) ^ ((((((random.state >> 4) & 0x7FFFFF) ^ ((random.state & 0x3FFF) << 9)) & 0x7FFFFF) ^ (((random.state >> 21) ^ ((random.state >> 8) & 0x7FF)) & 0x7FF)) & 0x7FFFFF)) & 0x7FFFFF) | 0x3F800000)) + -1f) + angleMin);
		}

		public static float4x4 Compose(float scale, float3 origin, float3 axis, float angle, float3 armOffset, float4x4 xform)
		{
			return math.mul(math.mul(math.mul(math.mul(xform, new float4x4
			{
				c0 = 
				{
					x = scale
				},
				c1 = 
				{
					y = scale
				},
				c2 = 
				{
					z = scale
				},
				c3 = 
				{
					w = 1f
				}
			}), new float4x4
			{
				c0 = 
				{
					x = 1f
				},
				c1 = 
				{
					y = 1f
				},
				c2 = 
				{
					z = 1f
				},
				c3 = 
				{
					x = origin.x,
					y = origin.y,
					z = origin.z,
					w = 1f
				}
			}), float4x4.AxisAngle(axis, angle)), new float4x4
			{
				c0 = 
				{
					x = 1f
				},
				c1 = 
				{
					y = 1f
				},
				c2 = 
				{
					z = 1f
				},
				c3 = 
				{
					x = armOffset.x,
					y = armOffset.y,
					z = armOffset.z,
					w = 1f
				}
			});
		}
	}
}
