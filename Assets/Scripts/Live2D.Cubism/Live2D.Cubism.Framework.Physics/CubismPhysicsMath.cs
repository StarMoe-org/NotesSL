using System;
using Cpp2CS;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics
{
	internal static class CubismPhysicsMath
	{
		public static float DirectionToRadian(Vector2 from, Vector2 to)
		{
			float num = NativeImports.atan2f(to.y, to.x);
			float num2 = NativeImports.atan2f(from.y, from.x);
			float num3;
			if (!(num - num2 < -MathF.PI))
			{
				num3 = num - num2;
			}
			else
			{
				float num4 = num - num2;
				while (num4 + MathF.PI * 2f < -MathF.PI)
				{
					num4 += MathF.PI * 2f;
				}
				num3 = num4 + MathF.PI * 2f;
			}
			if (num3 > MathF.PI)
			{
				while (num3 + MathF.PI * -2f > MathF.PI)
				{
					num3 += MathF.PI * -2f;
				}
				return num3 + MathF.PI * -2f;
			}
			return num3;
		}

		public static float Normalize(CubismParameter parameter, ref float parameterValue, float normalizedMinimum, float normalizedMaximum, float normalizedDefault, bool isInverted = false)
		{
			float maximumValue = parameter.MaximumValue;
			float minimumValue = parameter.MinimumValue;
			float num = ((!(maximumValue < minimumValue)) ? minimumValue : maximumValue);
			float num2 = ((!(maximumValue > minimumValue)) ? minimumValue : maximumValue);
			float num3 = parameterValue;
			float num4 = ((!(num2 < num3)) ? num3 : num2);
			if (num2 < num3 || num > num4)
			{
				parameterValue = ((!(num > num4)) ? num4 : num);
			}
			float num5 = ((!(maximumValue > minimumValue)) ? minimumValue : maximumValue);
			float num6 = ((!(num5 < num3)) ? num3 : num5);
			float num7 = ((!(maximumValue < minimumValue)) ? minimumValue : maximumValue);
			float num8 = num7 + (num5 - num7) * 0.5f;
			float num9 = ((!(num7 > num6)) ? num6 : num7) - num8;
			float num10 = ((num9 >= 0f) ? 1f : (-1f));
			float num14;
			if (((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0) != -1)
			{
				float num11 = ((num9 >= 0f) ? 1f : (-1f));
				if (num11 == num11 && ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) != 0)
				{
					float num12 = ((num9 >= 0f) ? 1f : (-1f));
					if (((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) == 1)
					{
						float num13 = num5 - num8;
						num14 = ((num13 != 0f) ? ((((!(normalizedMinimum > normalizedMaximum)) ? normalizedMaximum : normalizedMinimum) - normalizedDefault) / num13 * num9 + normalizedDefault) : 0f);
					}
					else
					{
						num14 = 0f;
					}
				}
				else
				{
					num14 = normalizedDefault;
				}
			}
			else
			{
				float num15 = num7 - num8;
				num14 = ((num15 != 0f) ? ((((!(normalizedMinimum < normalizedMaximum)) ? normalizedMaximum : normalizedMinimum) - normalizedDefault) / num15 * num9 + normalizedDefault) : 0f);
			}
			return (!isInverted) ? (-num14) : num14;
		}
	}
}
