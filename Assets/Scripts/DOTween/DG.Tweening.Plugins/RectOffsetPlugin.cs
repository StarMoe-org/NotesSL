using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class RectOffsetPlugin : ABSTweenPlugin<RectOffset, RectOffset, NoOptions>
	{
		private static RectOffset _r = new RectOffset();

		public override void Reset(TweenerCore<RectOffset, RectOffset, NoOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override void SetFrom(TweenerCore<RectOffset, RectOffset, NoOptions> t, bool isRelative)
		{
			DOGetter<RectOffset> getter = t.getter;
			RectOffset endValue = t.endValue;
			t.endValue = getter();
			t.startValue = endValue;
			if (isRelative)
			{
				RectOffset startValue = t.startValue;
				int left = startValue.left;
				startValue.left = t.endValue.left + left;
				RectOffset startValue2 = t.startValue;
				int right = startValue2.right;
				startValue2.right = t.endValue.right + right;
				RectOffset startValue3 = t.startValue;
				int top = startValue3.top;
				startValue3.top = t.endValue.top + top;
				RectOffset startValue4 = t.startValue;
				int bottom = startValue4.bottom;
				startValue4.bottom = t.endValue.bottom + bottom;
			}
			t.setter(t.startValue);
		}

		public override RectOffset ConvertToStartValue(TweenerCore<RectOffset, RectOffset, NoOptions> t, RectOffset value)
		{
			return new RectOffset(value.left, value.right, value.top, value.bottom);
		}

		public override void SetRelativeEndValue(TweenerCore<RectOffset, RectOffset, NoOptions> t)
		{
			RectOffset endValue = t.endValue;
			int left = endValue.left;
			endValue.left = t.startValue.left + left;
			RectOffset endValue2 = t.endValue;
			int right = endValue2.right;
			endValue2.right = t.startValue.right + right;
			RectOffset endValue3 = t.endValue;
			int top = endValue3.top;
			endValue3.top = t.startValue.top + top;
			RectOffset endValue4 = t.endValue;
			int bottom = endValue4.bottom;
			endValue4.bottom = t.startValue.bottom + bottom;
		}

		public override void SetChangeValue(TweenerCore<RectOffset, RectOffset, NoOptions> t)
		{
			t.changeValue = new RectOffset(t.endValue.left - t.startValue.left, t.endValue.right - t.startValue.right, t.endValue.top - t.startValue.top, t.endValue.bottom - t.startValue.bottom);
		}

		public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, RectOffset changeValue)
		{
			int right = changeValue.right;
			int bottom = changeValue.bottom;
			return (float)Math.Sqrt(((right >= 0) ? ((float)right) : (-(float)right)) * ((right >= 0) ? ((float)right) : (-(float)right)) + ((bottom >= 0) ? ((float)bottom) : (-(float)bottom)) * ((bottom >= 0) ? ((float)bottom) : (-(float)bottom))) / unitsXSecond;
		}

		public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<RectOffset> getter, DOSetter<RectOffset> setter, float elapsed, RectOffset startValue, RectOffset changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			_r.left = startValue.left;
			_r.right = startValue.right;
			_r.top = startValue.top;
			_r.bottom = startValue.bottom;
			if (t.loopType == LoopType.Incremental)
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				RectOffset r = _r;
				r.left += changeValue.left * (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				RectOffset r2 = _r;
				r2.right += changeValue.right * (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				RectOffset r3 = _r;
				r3.top += changeValue.top * (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				RectOffset r4 = _r;
				r4.bottom += changeValue.bottom * (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num = ((t.loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					RectOffset r5 = _r;
					r5.left += changeValue.left * ((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num);
					RectOffset r6 = _r;
					r6.right += changeValue.right * ((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num);
					RectOffset r7 = _r;
					r7.top += changeValue.top * ((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num);
					RectOffset r8 = _r;
					r8.bottom += changeValue.bottom * ((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num);
				}
			}
			float num2 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			int left = _r.left;
			float num3 = num2 * (float)changeValue.left + (float)left;
			double num7;
			if (!(num3 >= 0f))
			{
				double num4 = Math.Truncate(num3);
				if ((((double)num3 != num4) ? ((double)num3 - num4) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num5 = num4 + -1.0;
					double num6 = num4;
					num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? num5 : num4);
				}
				else
				{
					num7 = Math.Ceiling((double)num3 + -0.5);
				}
			}
			else
			{
				double num8 = Math.Truncate(num3);
				if ((((double)num3 != num8) ? ((double)num3 - num8) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num9 = num8 + 1.0;
					double num10 = num8;
					num7 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? num9 : num8);
				}
				else
				{
					num7 = Math.Floor((double)num3 + 0.5);
				}
			}
			int right = _r.right;
			float num11 = num2 * (float)changeValue.right + (float)right;
			double num15;
			if (!(num11 >= 0f))
			{
				double num12 = Math.Truncate(num11);
				if ((((double)num11 != num12) ? ((double)num11 - num12) : (((double)num11 == 0.0) ? ((double)num11) : ((!((double)num11 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num13 = num12 + -1.0;
					double num14 = num12;
					num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? num13 : num12);
				}
				else
				{
					num15 = Math.Ceiling((double)num11 + -0.5);
				}
			}
			else
			{
				double num16 = Math.Truncate(num11);
				if ((((double)num11 != num16) ? ((double)num11 - num16) : (((double)num11 == 0.0) ? ((double)num11) : ((!((double)num11 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num17 = num16 + 1.0;
					double num18 = num16;
					num15 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? num17 : num16);
				}
				else
				{
					num15 = Math.Floor((double)num11 + 0.5);
				}
			}
			int top = _r.top;
			float num19 = num2 * (float)changeValue.top + (float)top;
			double num23;
			if (!(num19 >= 0f))
			{
				double num20 = Math.Truncate(num19);
				if ((((double)num19 != num20) ? ((double)num19 - num20) : (((double)num19 == 0.0) ? ((double)num19) : ((!((double)num19 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num21 = num20 + -1.0;
					double num22 = num20;
					num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? num21 : num20);
				}
				else
				{
					num23 = Math.Ceiling((double)num19 + -0.5);
				}
			}
			else
			{
				double num24 = Math.Truncate(num19);
				if ((((double)num19 != num24) ? ((double)num19 - num24) : (((double)num19 == 0.0) ? ((double)num19) : ((!((double)num19 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num25 = num24 + 1.0;
					double num26 = num24;
					num23 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? num25 : num24);
				}
				else
				{
					num23 = Math.Floor((double)num19 + 0.5);
				}
			}
			int bottom = _r.bottom;
			float num27 = num2 * (float)changeValue.bottom + (float)bottom;
			double num31;
			if (!(num27 >= 0f))
			{
				double num28 = Math.Truncate(num27);
				if ((((double)num27 != num28) ? ((double)num27 - num28) : (((double)num27 == 0.0) ? ((double)num27) : ((!((double)num27 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num29 = num28 + -1.0;
					double num30 = num28;
					num31 = (((((num30 != num30) ? 0L : ((!(num30 < 9.223372036854776E+18)) ? long.MaxValue : ((num30 > -9.223372036854776E+18) ? ((long)num30) : long.MinValue))) & 1L) != 0L) ? num29 : num28);
				}
				else
				{
					num31 = Math.Ceiling((double)num27 + -0.5);
				}
			}
			else
			{
				double num32 = Math.Truncate(num27);
				if ((((double)num27 != num32) ? ((double)num27 - num32) : (((double)num27 == 0.0) ? ((double)num27) : ((!((double)num27 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num33 = num32 + 1.0;
					double num34 = num32;
					num31 = (((((num34 != num34) ? 0L : ((!(num34 < 9.223372036854776E+18)) ? long.MaxValue : ((num34 > -9.223372036854776E+18) ? ((long)num34) : long.MinValue))) & 1L) != 0L) ? num33 : num32);
				}
				else
				{
					num31 = Math.Floor((double)num27 + 0.5);
				}
			}
			int left2;
			if (num7 == double.PositiveInfinity)
			{
				left2 = int.MinValue;
			}
			else
			{
				double num35 = num7;
				left2 = ((num35 == num35) ? ((!(num35 < 2147483648.0)) ? int.MaxValue : ((num35 > -2147483648.0) ? ((int)num35) : int.MinValue)) : 0);
			}
			int right2;
			if (num15 == double.PositiveInfinity)
			{
				right2 = int.MinValue;
			}
			else
			{
				double num36 = num15;
				right2 = ((num36 == num36) ? ((!(num36 < 2147483648.0)) ? int.MaxValue : ((num36 > -2147483648.0) ? ((int)num36) : int.MinValue)) : 0);
			}
			int top2;
			if (num23 == double.PositiveInfinity)
			{
				top2 = int.MinValue;
			}
			else
			{
				double num37 = num23;
				top2 = ((num37 == num37) ? ((!(num37 < 2147483648.0)) ? int.MaxValue : ((num37 > -2147483648.0) ? ((int)num37) : int.MinValue)) : 0);
			}
			int bottom2;
			if (num31 == double.PositiveInfinity)
			{
				bottom2 = int.MinValue;
			}
			else
			{
				double num38 = num31;
				bottom2 = ((num38 == num38) ? ((!(num38 < 2147483648.0)) ? int.MaxValue : ((num38 > -2147483648.0) ? ((int)num38) : int.MinValue)) : 0);
			}
			setter(new RectOffset(left2, right2, top2, bottom2));
		}
	}
}
