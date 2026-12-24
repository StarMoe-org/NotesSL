using System;
using Cpp2CS;
using UnityEngine;

namespace Live2D.Cubism.Framework.Utils
{
	public class CubismMath
	{
		public static float ModF(float dividend, float divisor)
		{
			if ((byte)(~(byte)(((uint)BitConverter.SingleToInt32Bits(dividend) >> 23) & 0xFF)) << 23 != 0)
			{
				float epsilon = Mathf.Epsilon;
				float num = Math.Abs(0f - divisor);
				float num2 = Math.Abs(divisor);
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = Math.Abs(divisor);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (!(num < num12) && (uint)(BitConverter.SingleToInt32Bits(dividend) & 0x7FFFFFFF) <= 2139095040u && (uint)BitConverter.SingleToInt32Bits(Math.Abs(divisor)) < (uint)BitConverter.SingleToInt32Bits(BitConverter.Int32BitsToSingle(2139095041)))
				{
					return NativeImports.fmodf(dividend, divisor);
				}
			}
			Debug.LogWarning($"Invalid dividend or divisor. divided: {dividend}, divisor: {divisor} Mod() returns 'NaN'.");
			return float.NaN;
		}

		public static float ClampF(float val, float min, float max)
		{
			if (val < min)
			{
				return min;
			}
			if (max < val)
			{
				return max;
			}
			return val;
		}
	}
}
