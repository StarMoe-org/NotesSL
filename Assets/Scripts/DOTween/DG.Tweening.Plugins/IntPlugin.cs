using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class IntPlugin : ABSTweenPlugin<int, int, NoOptions>
	{
		public override void Reset(TweenerCore<int, int, NoOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<int, int, NoOptions> t, bool isRelative)
		{
			DOGetter<int> getter = t.getter;
			int endValue = t.endValue;
			int num = getter();
			DOSetter<int> setter = t.setter;
			t.endValue = num;
			t.startValue = (isRelative ? num : 0) + endValue;
			setter((isRelative ? num : 0) + endValue);
		}

		public override int ConvertToStartValue(TweenerCore<int, int, NoOptions> t, int value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<int, int, NoOptions> t)
		{
			int endValue = t.endValue;
			t.endValue = t.startValue + endValue;
		}

		public override void SetChangeValue(TweenerCore<int, int, NoOptions> t)
		{
			t.changeValue = t.endValue - t.startValue;
		}

		public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, int changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<int> getter, DOSetter<int> setter, float elapsed, int startValue, int changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			int num;
			if (loopType != LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = startValue + (t.completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * changeValue;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num2 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (sequenceParent.completedLoops - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			float num3 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod) * (float)changeValue + (float)num;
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
			int pNewValue;
			if (num7 == double.PositiveInfinity)
			{
				pNewValue = int.MinValue;
			}
			else
			{
				double num11 = num7;
				pNewValue = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
			}
			setter(pNewValue);
		}
	}
}
