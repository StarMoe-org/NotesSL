using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class FloatPlugin : ABSTweenPlugin<float, float, FloatOptions>
	{
		public override void Reset(TweenerCore<float, float, FloatOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<float, float, FloatOptions> t, bool isRelative)
		{
			DOGetter<float> getter = t.getter;
			float endValue = t.endValue;
			float num = getter();
			FloatOptions plugOptions = t.plugOptions;
			DOSetter<float> setter = t.setter;
			t.endValue = num;
			t.startValue = endValue + ((!isRelative) ? -0f : num);
			float pNewValue;
			if (!plugOptions.snapping)
			{
				pNewValue = endValue + ((!isRelative) ? -0f : num);
			}
			else
			{
				double num4;
				if (!(endValue + ((!isRelative) ? -0f : num) >= 0f))
				{
					if ((((double)(endValue + ((!isRelative) ? -0f : num)) != Math.Truncate(endValue + ((!isRelative) ? -0f : num))) ? ((double)(endValue + ((!isRelative) ? -0f : num)) - Math.Truncate(endValue + ((!isRelative) ? -0f : num))) : (((double)(endValue + ((!isRelative) ? -0f : num)) == 0.0) ? ((double)(endValue + ((!isRelative) ? -0f : num))) : ((!((double)(endValue + ((!isRelative) ? -0f : num)) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = Math.Truncate(endValue + ((!isRelative) ? -0f : num));
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(endValue + ((!isRelative) ? -0f : num)) + num2) : Math.Truncate(endValue + ((!isRelative) ? -0f : num)));
					}
					else
					{
						num4 = Math.Ceiling((double)(endValue + ((!isRelative) ? -0f : num)) + -0.5);
					}
				}
				else if ((((double)(endValue + ((!isRelative) ? -0f : num)) != Math.Truncate(endValue + ((!isRelative) ? -0f : num))) ? ((double)(endValue + ((!isRelative) ? -0f : num)) - Math.Truncate(endValue + ((!isRelative) ? -0f : num))) : (((double)(endValue + ((!isRelative) ? -0f : num)) == 0.0) ? ((double)(endValue + ((!isRelative) ? -0f : num))) : ((!((double)(endValue + ((!isRelative) ? -0f : num)) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = Math.Truncate(endValue + ((!isRelative) ? -0f : num));
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(endValue + ((!isRelative) ? -0f : num)) + num2) : Math.Truncate(endValue + ((!isRelative) ? -0f : num)));
				}
				else
				{
					num4 = Math.Floor((double)(endValue + ((!isRelative) ? -0f : num)) + 0.5);
				}
				pNewValue = (float)num4;
			}
			setter(pNewValue);
		}

		public override float ConvertToStartValue(TweenerCore<float, float, FloatOptions> t, float value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<float, float, FloatOptions> t)
		{
			t.endValue += t.startValue;
		}

		public override void SetChangeValue(TweenerCore<float, float, FloatOptions> t)
		{
			t.changeValue = t.endValue - t.startValue;
		}

		public override float GetSpeedBasedDuration(FloatOptions options, float unitsXSecond, float changeValue)
		{
			return (!(changeValue / unitsXSecond < 0f)) ? (changeValue / unitsXSecond) : (-(changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(FloatOptions options, Tween t, bool isRelative, DOGetter<float> getter, DOSetter<float> setter, float elapsed, float startValue, float changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num;
			if (loopType != LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = (float)(t.completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * changeValue + startValue;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					float num2 = ((loopType == LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (float)(sequenceParent.completedLoops - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			float num3 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float pNewValue;
			if (!options.snapping)
			{
				pNewValue = num + num3 * changeValue;
			}
			else
			{
				float num4 = num + num3 * changeValue;
				double num8;
				if (!(num4 >= 0f))
				{
					double num5 = Math.Truncate(num4);
					if ((((double)num4 != num5) ? ((double)num4 - num5) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num6 = num5 + -1.0;
						double num7 = num5;
						num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? num6 : num5);
					}
					else
					{
						num8 = Math.Ceiling((double)num4 + -0.5);
					}
				}
				else
				{
					double num9 = Math.Truncate(num4);
					if ((((double)num4 != num9) ? ((double)num4 - num9) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num10 = num9 + 1.0;
						double num11 = num9;
						num8 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? num10 : num9);
					}
					else
					{
						num8 = Math.Floor((double)num4 + 0.5);
					}
				}
				pNewValue = (float)num8;
			}
			setter(pNewValue);
		}
	}
}
