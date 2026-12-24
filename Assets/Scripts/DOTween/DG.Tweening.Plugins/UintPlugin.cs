using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class UintPlugin : ABSTweenPlugin<uint, uint, UintOptions>
	{
		public override void Reset(TweenerCore<uint, uint, UintOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<uint, uint, UintOptions> t, bool isRelative)
		{
			DOGetter<uint> getter = t.getter;
			uint endValue = t.endValue;
			uint num = getter();
			DOSetter<uint> setter = t.setter;
			t.endValue = num;
			t.startValue = (isRelative ? num : 0) + endValue;
			setter((isRelative ? num : 0) + endValue);
		}

		public override uint ConvertToStartValue(TweenerCore<uint, uint, UintOptions> t, uint value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<uint, uint, UintOptions> t)
		{
			uint endValue = t.endValue;
			t.endValue = t.startValue + endValue;
		}

		public override void SetChangeValue(TweenerCore<uint, uint, UintOptions> t)
		{
			uint endValue = t.endValue;
			uint startValue = t.startValue;
			t.plugOptions = new UintOptions
			{
				isNegativeChangeValue = (endValue < startValue)
			};
			t.changeValue = ((endValue >= startValue) ? (endValue - startValue) : (startValue - endValue));
		}

		public override float GetSpeedBasedDuration(UintOptions options, float unitsXSecond, uint changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(UintOptions options, Tween t, bool isRelative, DOGetter<uint> getter, DOSetter<uint> setter, float elapsed, uint startValue, uint changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			uint num;
			if (loopType != LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				num = (options.isNegativeChangeValue ? (startValue - (uint)((completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * (int)changeValue)) : ((uint)((completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * (int)changeValue) + startValue));
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num2 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					num = (options.isNegativeChangeValue ? (num - (uint)(num2 * (int)changeValue * (completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))))) : ((uint)(num2 * (int)changeValue * (completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)))) + num));
				}
			}
			float num3 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod) * (float)changeValue;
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
			if (!options.isNegativeChangeValue)
			{
				int num12;
				if (num7 < 0.0)
				{
					double num11 = num7;
					num12 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
				}
				else
				{
					double num13 = num7;
					num12 = ((num13 == num13) ? ((!(num13 < 4294967296.0)) ? (-1) : ((int)((num13 > 0.0) ? ((uint)num13) : 0))) : 0);
				}
				pNewValue = num12 + (int)num;
			}
			else
			{
				uint num14 = num;
				int num16;
				if (num7 < 0.0)
				{
					double num15 = num7;
					num16 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
				}
				else
				{
					double num17 = num7;
					num16 = ((num17 == num17) ? ((!(num17 < 4294967296.0)) ? (-1) : ((int)((num17 > 0.0) ? ((uint)num17) : 0))) : 0);
				}
				pNewValue = (int)num14 - num16;
			}
			setter((uint)pNewValue);
		}
	}
}
