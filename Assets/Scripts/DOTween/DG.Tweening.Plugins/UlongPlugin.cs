using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class UlongPlugin : ABSTweenPlugin<ulong, ulong, NoOptions>
	{
		public override void Reset(TweenerCore<ulong, ulong, NoOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<ulong, ulong, NoOptions> t, bool isRelative)
		{
			DOGetter<ulong> getter = t.getter;
			ulong endValue = t.endValue;
			ulong num = getter();
			DOSetter<ulong> setter = t.setter;
			t.startValue = ((!isRelative) ? 0L : num) + endValue;
			t.endValue = num;
			setter(((!isRelative) ? 0L : num) + endValue);
		}

		public override ulong ConvertToStartValue(TweenerCore<ulong, ulong, NoOptions> t, ulong value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<ulong, ulong, NoOptions> t)
		{
			t.endValue = t.startValue + t.endValue;
		}

		public override void SetChangeValue(TweenerCore<ulong, ulong, NoOptions> t)
		{
			ulong startValue = t.startValue;
			t.changeValue = t.endValue - startValue;
		}

		public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, ulong changeValue)
		{
			return (!((float)(double)changeValue / unitsXSecond < 0f)) ? ((float)(double)changeValue / unitsXSecond) : (-((float)(double)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<ulong> getter, DOSetter<ulong> setter, float elapsed, ulong startValue, ulong changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			ulong num;
			if (loopType != LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = startValue + (uint)(t.completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))) * changeValue;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					ulong num2 = ((loopType != LoopType.Incremental) ? 1uL : ((uint)t.loops));
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (uint)(sequenceParent.completedLoops - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			setter((ulong)((decimal)num + (decimal)changeValue * (decimal)EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod)));
		}
	}
}
