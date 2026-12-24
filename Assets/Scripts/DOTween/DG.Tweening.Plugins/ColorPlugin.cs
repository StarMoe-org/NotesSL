using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class ColorPlugin : ABSTweenPlugin<Color, Color, ColorOptions>
	{
		public override void Reset(TweenerCore<Color, Color, ColorOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Color, Color, ColorOptions> t, bool isRelative)
		{
			DOGetter<Color> getter = t.getter;
			if (getter == null)
			{
				throw new NullReferenceException();
			}
			float num = t.endValue.b;
			float num2 = t.endValue.a;
			float num3 = t.endValue.r;
			float num4 = t.endValue.g;
			Color color = (t.endValue = getter());
			if (isRelative)
			{
				float num5 = num3 + color.r;
				float num6 = num4 + color.g;
				float num7 = num + color.b;
				num2 += color.a;
				num = num7;
				num4 = num6;
				num3 = num5;
			}
			DOSetter<Color> setter = t.setter;
			t.startValue = new Color
			{
				r = num3,
				g = num4,
				b = num,
				a = num2
			};
			ColorOptions plugOptions = t.plugOptions;
			float r = t.startValue.r;
			float r2 = t.endValue.r;
			float g = t.startValue.g;
			float g2 = t.endValue.g;
			float b = t.startValue.b;
			float b2 = t.endValue.b;
			setter(new Color
			{
				r = (plugOptions.alphaOnly ? r2 : r),
				g = (plugOptions.alphaOnly ? g2 : g),
				b = (plugOptions.alphaOnly ? b2 : b),
				a = num2
			});
		}

		public override Color ConvertToStartValue(TweenerCore<Color, Color, ColorOptions> t, Color value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Color, Color, ColorOptions> t)
		{
			Color startValue = t.startValue;
			Color endValue = t.endValue;
			t.endValue = new Color
			{
				r = endValue.r + startValue.r,
				g = endValue.g + startValue.g,
				b = endValue.b + startValue.b,
				a = endValue.a + startValue.a
			};
		}

		public override void SetChangeValue(TweenerCore<Color, Color, ColorOptions> t)
		{
			Color startValue = t.startValue;
			Color endValue = t.endValue;
			t.changeValue = new Color
			{
				r = endValue.r - startValue.r,
				g = endValue.g - startValue.g,
				b = endValue.b - startValue.b,
				a = endValue.a - startValue.a
			};
		}

		public override float GetSpeedBasedDuration(ColorOptions options, float unitsXSecond, Color changeValue)
		{
			return 1f / unitsXSecond;
		}

		public override void EvaluateAndApply(ColorOptions options, Tween t, bool isRelative, DOGetter<Color> getter, DOSetter<Color> setter, float elapsed, Color startValue, Color changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			float num4;
			if (loopType != LoopType.Incremental)
			{
				float a = startValue.a;
				float r = startValue.r;
				float g = startValue.g;
				num = startValue.b;
				num2 = g;
				num3 = r;
				num4 = a;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.a + changeValue.a * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num6 = startValue.r + changeValue.r * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num7 = startValue.g + changeValue.g * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num = startValue.b + changeValue.b * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					float num8 = ((loopType == LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num9 = num4 + changeValue.a * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					float num10 = num3 + changeValue.r * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					float num11 = num2 + changeValue.g * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num += changeValue.b * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float b;
			float g2;
			float r2;
			if (!options.alphaOnly)
			{
				float num13 = num3 + changeValue.r * num12;
				float num14 = num2 + changeValue.g * num12;
				b = num + changeValue.b * num12;
				g2 = num14;
				r2 = num13;
			}
			else
			{
				Color color = getter();
				float r3 = color.r;
				float g3 = color.g;
				b = color.b;
				g2 = g3;
				r2 = r3;
			}
			setter(new Color
			{
				r = r2,
				g = g2,
				b = b,
				a = num4 + changeValue.a * num12
			});
		}
	}
}
