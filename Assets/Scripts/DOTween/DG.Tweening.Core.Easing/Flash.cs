using System;
using Cpp2CS;

namespace DG.Tweening.Core.Easing
{
	public static class Flash
	{
		public static float Ease(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num = (float)Math.Ceiling(time / duration * overshootOrAmplitude);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			return WeightedEase(overshootOrAmplitude, period, num4, duration / overshootOrAmplitude, ((num4 & 1) != 0) ? 1f : (-1f), (((num4 & 1) != 0) ? 1f : (-1f)) * (time - duration / overshootOrAmplitude * (float)(num4 + -1) - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude));
		}

		public static float EaseIn(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num = (float)Math.Ceiling(time / duration * overshootOrAmplitude);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			float num5 = time - duration / overshootOrAmplitude * (float)(num4 + -1);
			return WeightedEase(overshootOrAmplitude, period, num4, duration / overshootOrAmplitude, ((num4 & 1) != 0) ? 1f : (-1f), (((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude) * ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude)));
		}

		public static float EaseOut(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num = (float)Math.Ceiling(time / duration * overshootOrAmplitude);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			float num5 = time - duration / overshootOrAmplitude * (float)(num4 + -1);
			return WeightedEase(overshootOrAmplitude, period, num4, duration / overshootOrAmplitude, ((num4 & 1) != 0) ? 1f : (-1f), -((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude) * ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude) + -2f)));
		}

		public static float EaseInOut(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num = (float)Math.Ceiling(time / duration * overshootOrAmplitude);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			float num5 = time - duration / overshootOrAmplitude * (float)(num4 + -1);
			return WeightedEase(overshootOrAmplitude, period, num4, (((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) * ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) * 0.5f), ((num4 & 1) != 0) ? 1f : (-1f), (!((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) < 1f)) ? ((((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) + -1f) * ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) + -1f + -2f) + -1f) * -0.5f) : ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) * ((((num4 & 1) != 0) ? 1f : (-1f)) * (num5 - (((num4 & 1) != 0) ? 0f : (duration / overshootOrAmplitude))) / (duration / overshootOrAmplitude * 0.5f) * 0.5f)));
		}

		private static float WeightedEase(float overshootOrAmplitude, float period, int stepIndex, float stepDuration, float dir, float res)
		{
			int num;
			if (dir > 0f)
			{
				if (overshootOrAmplitude != float.PositiveInfinity)
				{
					if ((((overshootOrAmplitude == overshootOrAmplitude) ? ((!(overshootOrAmplitude < 2.1474836E+09f)) ? int.MaxValue : ((overshootOrAmplitude > -2.1474836E+09f) ? ((int)overshootOrAmplitude) : int.MinValue)) : 0) & 1) != 0)
					{
						goto IL_00d7;
					}
				}
				num = stepIndex + 1;
				goto IL_0184;
			}
			IL_00d7:
			if (!(dir < 0f))
			{
				num = stepIndex;
			}
			else
			{
				num = (((overshootOrAmplitude != float.PositiveInfinity) ? 1 : 0) & 1 & ((overshootOrAmplitude == overshootOrAmplitude) ? ((!(overshootOrAmplitude < 2.1474836E+09f)) ? int.MaxValue : ((overshootOrAmplitude > -2.1474836E+09f) ? ((int)overshootOrAmplitude) : int.MinValue)) : 0)) + stepIndex;
			}
			IL_0184:
			float num5;
			float num7;
			float num8;
			if (period > 0f)
			{
				double num2 = Math.Truncate(overshootOrAmplitude);
				float num3 = ((!(NativeImports.fmodf((float)num2, 2f) > 0f)) ? (overshootOrAmplitude - (float)num2) : (1f - (overshootOrAmplitude - (float)num2))) * (float)num / overshootOrAmplitude;
				float num4 = (overshootOrAmplitude - (float)num) * res;
				num5 = period;
				float num6 = num4;
				num7 = num3;
				num8 = num6 / overshootOrAmplitude;
			}
			else if (period < 0f)
			{
				float num9 = (float)num * res;
				num5 = -period;
				float num6 = num9;
				num7 = 0f;
				num8 = num6 / overshootOrAmplitude;
			}
			else
			{
				num7 = 0f;
				num8 = 0f;
				num5 = period;
			}
			float num10 = num7 + (num8 - res) * num5 + res;
			return (!(num10 > 1f)) ? num10 : 1f;
		}
	}
}
