using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class DoublePlugin : ABSTweenPlugin<double, double, NoOptions>
	{
		public override void Reset(TweenerCore<double, double, NoOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<double, double, NoOptions> t, bool isRelative)
		{
			DOGetter<double> getter = t.getter;
			double endValue = t.endValue;
			double num = getter();
			DOSetter<double> setter = t.setter;
			t.startValue = endValue + ((!isRelative) ? -0.0 : num);
			t.endValue = num;
			setter(endValue + ((!isRelative) ? -0.0 : num));
		}

		public override double ConvertToStartValue(TweenerCore<double, double, NoOptions> t, double value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<double, double, NoOptions> t)
		{
			double startValue = t.startValue;
			t.endValue += startValue;
		}

		public override void SetChangeValue(TweenerCore<double, double, NoOptions> t)
		{
			double startValue = t.startValue;
			t.changeValue = t.endValue - startValue;
		}

		public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, double changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<double> getter, DOSetter<double> setter, float elapsed, double startValue, double changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			double num;
			if (loopType != LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = (double)(t.completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * changeValue + startValue;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					double num2 = ((loopType == LoopType.Incremental) ? ((double)t.loops) : 1.0);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (double)(sequenceParent.completedLoops - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			setter(num + (double)EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod) * changeValue);
		}
	}
}
