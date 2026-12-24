using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class RectPlugin : ABSTweenPlugin<Rect, Rect, RectOptions>
	{
		public override void Reset(TweenerCore<Rect, Rect, RectOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Rect, Rect, RectOptions> t, bool isRelative)
		{
			Rect endValue = t.endValue;
			t.endValue = t.getter();
			t.startValue = endValue;
			Rect pNewValue;
			float num5;
			float num6;
			float num7;
			float num8;
			if (isRelative)
			{
				float x = ((Rect)t.endValue).x;
				float y = ((Rect)t.endValue).y;
				float width = ((Rect)t.endValue).width;
				float height = ((Rect)t.endValue).height;
				float x2 = ((Rect)t.startValue).x;
				float y2 = ((Rect)t.startValue).y;
				float width2 = ((Rect)t.startValue).width;
				float height2 = ((Rect)t.startValue).height;
				t.startValue = new Rect(x2 + x, y2 + y, width2 + width, height2 + height);
				float num = x2 + x;
				float num2 = y2 + y;
				float num3 = width2 + width;
				float num4 = height2 + height;
				pNewValue = new Rect(x2 + x, y2 + y, width2 + width, height2 + height);
				num5 = num4;
				num6 = num3;
				num7 = num2;
				num8 = num;
			}
			else
			{
				num8 = ((Rect)t.startValue).x;
				num7 = ((Rect)t.startValue).y;
				num6 = ((Rect)t.startValue).width;
				num5 = ((Rect)t.startValue).height;
				pNewValue = t.startValue;
			}
			RectOptions plugOptions = t.plugOptions;
			if (plugOptions.snapping)
			{
				double num12;
				if (!(num8 >= 0f))
				{
					double num9 = Math.Truncate(num8);
					if ((((double)num8 != num9) ? ((double)num8 - num9) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num10 = -1.0;
						double num11 = num9;
						num12 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (num9 + num10) : num9);
					}
					else
					{
						num12 = Math.Ceiling((double)num8 + -0.5);
					}
				}
				else
				{
					double num13 = Math.Truncate(num8);
					if ((((double)num8 != num13) ? ((double)num8 - num13) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num10 = 1.0;
						double num14 = num13;
						num12 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (num13 + num10) : num13);
					}
					else
					{
						num12 = Math.Floor((double)num8 + 0.5);
					}
				}
				double num18;
				if (!(num7 >= 0f))
				{
					double num15 = Math.Truncate(num7);
					if ((((double)num7 != num15) ? ((double)num7 - num15) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num16 = -1.0;
						double num17 = num15;
						num18 = (((((num17 != num17) ? 0L : ((!(num17 < 9.223372036854776E+18)) ? long.MaxValue : ((num17 > -9.223372036854776E+18) ? ((long)num17) : long.MinValue))) & 1L) != 0L) ? (num15 + num16) : num15);
					}
					else
					{
						num18 = Math.Ceiling((double)num7 + -0.5);
					}
				}
				else
				{
					double num19 = Math.Truncate(num7);
					if ((((double)num7 != num19) ? ((double)num7 - num19) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num16 = 1.0;
						double num20 = num19;
						num18 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (num19 + num16) : num19);
					}
					else
					{
						num18 = Math.Floor((double)num7 + 0.5);
					}
				}
				double num24;
				if (!(num6 >= 0f))
				{
					double num21 = Math.Truncate(num6);
					if ((((double)num6 != num21) ? ((double)num6 - num21) : (((double)num6 == 0.0) ? ((double)num6) : ((!((double)num6 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num22 = -1.0;
						double num23 = num21;
						num24 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (num21 + num22) : num21);
					}
					else
					{
						num24 = Math.Ceiling((double)num6 + -0.5);
					}
				}
				else
				{
					double num25 = Math.Truncate(num6);
					if ((((double)num6 != num25) ? ((double)num6 - num25) : (((double)num6 == 0.0) ? ((double)num6) : ((!((double)num6 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num22 = 1.0;
						double num26 = num25;
						num24 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (num25 + num22) : num25);
					}
					else
					{
						num24 = Math.Floor((double)num6 + 0.5);
					}
				}
				double num30;
				if (!(num5 >= 0f))
				{
					double num27 = Math.Truncate(num5);
					if ((((double)num5 != num27) ? ((double)num5 - num27) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num28 = -1.0;
						double num29 = num27;
						num30 = (((((num29 != num29) ? 0L : ((!(num29 < 9.223372036854776E+18)) ? long.MaxValue : ((num29 > -9.223372036854776E+18) ? ((long)num29) : long.MinValue))) & 1L) != 0L) ? (num27 + num28) : num27);
					}
					else
					{
						num30 = Math.Ceiling((double)num5 + -0.5);
					}
				}
				else
				{
					double num31 = Math.Truncate(num5);
					if ((((double)num5 != num31) ? ((double)num5 - num31) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num28 = 1.0;
						double num32 = num31;
						num30 = (((((num32 != num32) ? 0L : ((!(num32 < 9.223372036854776E+18)) ? long.MaxValue : ((num32 > -9.223372036854776E+18) ? ((long)num32) : long.MinValue))) & 1L) != 0L) ? (num31 + num28) : num31);
					}
					else
					{
						num30 = Math.Floor((double)num5 + 0.5);
					}
				}
				pNewValue = new Rect((float)num12, (float)num18, (float)num24, (float)num30);
			}
			t.setter(pNewValue);
		}

		public override Rect ConvertToStartValue(TweenerCore<Rect, Rect, RectOptions> t, Rect value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Rect, Rect, RectOptions> t)
		{
			Rect startValue = t.startValue;
			Rect endValue = t.endValue;
			t.endValue = new Rect(endValue.x + startValue.x, endValue.y + startValue.y, endValue.width + startValue.width, endValue.height + startValue.height);
		}

		public override void SetChangeValue(TweenerCore<Rect, Rect, RectOptions> t)
		{
			Rect startValue = t.startValue;
			Rect endValue = t.endValue;
			t.changeValue = new Rect(endValue.x - startValue.x, endValue.y - startValue.y, endValue.width - startValue.width, endValue.height - startValue.height);
		}

		public override float GetSpeedBasedDuration(RectOptions options, float unitsXSecond, Rect changeValue)
		{
			return (float)Math.Sqrt(changeValue.width * changeValue.width + changeValue.height * changeValue.height) / unitsXSecond;
		}

		public override void EvaluateAndApply(RectOptions options, Tween t, bool isRelative, DOGetter<Rect> getter, DOSetter<Rect> setter, float elapsed, Rect startValue, Rect changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			float num;
			float num2;
			float num3;
			float num4;
			if (t.loopType != LoopType.Incremental)
			{
				float x = startValue.x;
				float y = startValue.y;
				float width = startValue.width;
				num = startValue.height;
				num2 = width;
				num3 = y;
				num4 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num6 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num7 = startValue.width + changeValue.width * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num = startValue.height + changeValue.height * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num8 = ((t.loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num9 = num4 + changeValue.x * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num8);
					float num10 = num3 + changeValue.y * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num8);
					float num11 = num2 + changeValue.width * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num8);
					num += changeValue.height * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num8);
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			Rect pNewValue;
			if (!options.snapping)
			{
				pNewValue = new Rect(num4 + changeValue.x * num12, num3 + changeValue.y * num12, num2 + changeValue.width * num12, num + changeValue.height * num12);
			}
			else
			{
				double num15;
				if (!(num4 + changeValue.x * num12 >= 0f))
				{
					if ((((double)(num4 + changeValue.x * num12) != Math.Truncate(num4 + changeValue.x * num12)) ? ((double)(num4 + changeValue.x * num12) - Math.Truncate(num4 + changeValue.x * num12)) : (((double)(num4 + changeValue.x * num12) == 0.0) ? ((double)(num4 + changeValue.x * num12)) : ((!((double)(num4 + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num13 = -1.0;
						double num14 = Math.Truncate(num4 + changeValue.x * num12);
						num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.x * num12) + num13) : Math.Truncate(num4 + changeValue.x * num12));
					}
					else
					{
						num15 = Math.Ceiling((double)(num4 + changeValue.x * num12) + -0.5);
					}
				}
				else if ((((double)(num4 + changeValue.x * num12) != Math.Truncate(num4 + changeValue.x * num12)) ? ((double)(num4 + changeValue.x * num12) - Math.Truncate(num4 + changeValue.x * num12)) : (((double)(num4 + changeValue.x * num12) == 0.0) ? ((double)(num4 + changeValue.x * num12)) : ((!((double)(num4 + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = 1.0;
					double num16 = Math.Truncate(num4 + changeValue.x * num12);
					num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.x * num12) + num13) : Math.Truncate(num4 + changeValue.x * num12));
				}
				else
				{
					num15 = Math.Floor((double)(num4 + changeValue.x * num12) + 0.5);
				}
				double num19;
				if (!(num3 + changeValue.y * num12 >= 0f))
				{
					if ((((double)(num3 + changeValue.y * num12) != Math.Truncate(num3 + changeValue.y * num12)) ? ((double)(num3 + changeValue.y * num12) - Math.Truncate(num3 + changeValue.y * num12)) : (((double)(num3 + changeValue.y * num12) == 0.0) ? ((double)(num3 + changeValue.y * num12)) : ((!((double)(num3 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num17 = -1.0;
						double num18 = Math.Truncate(num3 + changeValue.y * num12);
						num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.y * num12) + num17) : Math.Truncate(num3 + changeValue.y * num12));
					}
					else
					{
						num19 = Math.Ceiling((double)(num3 + changeValue.y * num12) + -0.5);
					}
				}
				else if ((((double)(num3 + changeValue.y * num12) != Math.Truncate(num3 + changeValue.y * num12)) ? ((double)(num3 + changeValue.y * num12) - Math.Truncate(num3 + changeValue.y * num12)) : (((double)(num3 + changeValue.y * num12) == 0.0) ? ((double)(num3 + changeValue.y * num12)) : ((!((double)(num3 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num17 = 1.0;
					double num20 = Math.Truncate(num3 + changeValue.y * num12);
					num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.y * num12) + num17) : Math.Truncate(num3 + changeValue.y * num12));
				}
				else
				{
					num19 = Math.Floor((double)(num3 + changeValue.y * num12) + 0.5);
				}
				double num23;
				if (!(num2 + changeValue.width * num12 >= 0f))
				{
					if ((((double)(num2 + changeValue.width * num12) != Math.Truncate(num2 + changeValue.width * num12)) ? ((double)(num2 + changeValue.width * num12) - Math.Truncate(num2 + changeValue.width * num12)) : (((double)(num2 + changeValue.width * num12) == 0.0) ? ((double)(num2 + changeValue.width * num12)) : ((!((double)(num2 + changeValue.width * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num21 = -1.0;
						double num22 = Math.Truncate(num2 + changeValue.width * num12);
						num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.width * num12) + num21) : Math.Truncate(num2 + changeValue.width * num12));
					}
					else
					{
						num23 = Math.Ceiling((double)(num2 + changeValue.width * num12) + -0.5);
					}
				}
				else if ((((double)(num2 + changeValue.width * num12) != Math.Truncate(num2 + changeValue.width * num12)) ? ((double)(num2 + changeValue.width * num12) - Math.Truncate(num2 + changeValue.width * num12)) : (((double)(num2 + changeValue.width * num12) == 0.0) ? ((double)(num2 + changeValue.width * num12)) : ((!((double)(num2 + changeValue.width * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num21 = 1.0;
					double num24 = Math.Truncate(num2 + changeValue.width * num12);
					num23 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.width * num12) + num21) : Math.Truncate(num2 + changeValue.width * num12));
				}
				else
				{
					num23 = Math.Floor((double)(num2 + changeValue.width * num12) + 0.5);
				}
				double num27;
				if (!(num + changeValue.height * num12 >= 0f))
				{
					if ((((double)(num + changeValue.height * num12) != Math.Truncate(num + changeValue.height * num12)) ? ((double)(num + changeValue.height * num12) - Math.Truncate(num + changeValue.height * num12)) : (((double)(num + changeValue.height * num12) == 0.0) ? ((double)(num + changeValue.height * num12)) : ((!((double)(num + changeValue.height * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num25 = -1.0;
						double num26 = Math.Truncate(num + changeValue.height * num12);
						num27 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.height * num12) + num25) : Math.Truncate(num + changeValue.height * num12));
					}
					else
					{
						num27 = Math.Ceiling((double)(num + changeValue.height * num12) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.height * num12) != Math.Truncate(num + changeValue.height * num12)) ? ((double)(num + changeValue.height * num12) - Math.Truncate(num + changeValue.height * num12)) : (((double)(num + changeValue.height * num12) == 0.0) ? ((double)(num + changeValue.height * num12)) : ((!((double)(num + changeValue.height * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num25 = 1.0;
					double num28 = Math.Truncate(num + changeValue.height * num12);
					num27 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.height * num12) + num25) : Math.Truncate(num + changeValue.height * num12));
				}
				else
				{
					num27 = Math.Floor((double)(num + changeValue.height * num12) + 0.5);
				}
				pNewValue = new Rect((float)num15, (float)num19, (float)num23, (float)num27);
			}
			setter(pNewValue);
		}
	}
}
