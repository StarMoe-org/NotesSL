using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	internal class Color2Plugin : ABSTweenPlugin<Color2, Color2, ColorOptions>
	{
		public override void Reset(TweenerCore<Color2, Color2, ColorOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Color2, Color2, ColorOptions> t, bool isRelative)
		{
			DOGetter<Color2> getter = t.getter;
			Color cb = t.endValue.cb;
			Color ca = t.endValue.ca;
			t.endValue = getter();
			if (isRelative)
			{
				Color ca2 = t.endValue.ca;
				Color cb2 = t.endValue.cb;
				Color color = new Color
				{
					r = ca.r + ca2.r,
					g = ca.g + ca2.g,
					b = ca.b + ca2.b,
					a = ca.a + ca2.a
				};
				cb = new Color
				{
					r = cb.r + cb2.r,
					g = cb.g + cb2.g,
					b = cb.b + cb2.b,
					a = cb.a + cb2.a
				};
				ca = color;
			}
			float r = t.endValue.ca.r;
			float g = t.endValue.ca.g;
			float b = t.endValue.ca.b;
			float r2 = t.endValue.cb.r;
			float g2 = t.endValue.cb.g;
			t.startValue.ca = ca;
			float b2 = t.endValue.cb.b;
			ColorOptions plugOptions = t.plugOptions;
			t.startValue.cb = cb;
			long num;
			long num2;
			if (plugOptions.alphaOnly)
			{
				num = (long)((uint)BitConverter.SingleToInt32Bits(r) | ((ulong)(uint)BitConverter.SingleToInt32Bits(g) << 32));
				num2 = (long)((uint)BitConverter.SingleToInt32Bits(r2) | ((ulong)(uint)BitConverter.SingleToInt32Bits(g2) << 32));
			}
			else
			{
				float r3 = t.startValue.ca.r;
				float g3 = t.startValue.ca.g;
				b = t.startValue.ca.b;
				float r4 = t.startValue.cb.r;
				float g4 = t.startValue.cb.g;
				b2 = t.startValue.cb.b;
				num = (long)((uint)BitConverter.SingleToInt32Bits(r3) | ((ulong)(uint)BitConverter.SingleToInt32Bits(g3) << 32));
				num2 = (long)((uint)BitConverter.SingleToInt32Bits(r4) | ((ulong)(uint)BitConverter.SingleToInt32Bits(g4) << 32));
			}
			t.setter(new Color2
			{
				ca = 
				{
					r = BitConverter.Int32BitsToSingle((int)(num & 0xFFFFFFFFL)),
					g = BitConverter.Int32BitsToSingle((int)((ulong)num >> 32)),
					b = b,
					a = ca.a
				},
				cb = 
				{
					r = BitConverter.Int32BitsToSingle((int)(num2 & 0xFFFFFFFFL)),
					g = BitConverter.Int32BitsToSingle((int)((ulong)num2 >> 32)),
					b = b2,
					a = cb.a
				}
			});
		}

		public override Color2 ConvertToStartValue(TweenerCore<Color2, Color2, ColorOptions> t, Color2 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Color2, Color2, ColorOptions> t)
		{
			Color ca = t.startValue.ca;
			Color cb = t.startValue.cb;
			Color ca2 = t.endValue.ca;
			Color cb2 = t.endValue.cb;
			t.endValue = new Color2
			{
				ca = 
				{
					r = ca2.r + ca.r,
					g = ca2.g + ca.g,
					b = ca2.b + ca.b,
					a = ca2.a + ca.a
				},
				cb = 
				{
					r = cb2.r + cb.r,
					g = cb2.g + cb.g,
					b = cb2.b + cb.b,
					a = cb2.a + cb.a
				}
			};
		}

		public override void SetChangeValue(TweenerCore<Color2, Color2, ColorOptions> t)
		{
			Color ca = t.startValue.ca;
			Color cb = t.startValue.cb;
			Color ca2 = t.endValue.ca;
			Color cb2 = t.endValue.cb;
			t.changeValue = new Color2
			{
				ca = 
				{
					r = ca2.r - ca.r,
					g = ca2.g - ca.g,
					b = ca2.b - ca.b,
					a = ca2.a - ca.a
				},
				cb = 
				{
					r = cb2.r - cb.r,
					g = cb2.g - cb.g,
					b = cb2.b - cb.b,
					a = cb2.a - cb.a
				}
			};
		}

		public override float GetSpeedBasedDuration(ColorOptions options, float unitsXSecond, Color2 changeValue)
		{
			return 1f / unitsXSecond;
		}

		public override void EvaluateAndApply(ColorOptions options, Tween t, bool isRelative, DOGetter<Color2> getter, DOSetter<Color2> setter, float elapsed, Color2 startValue, Color2 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			Color color;
			Color color2;
			if (t.loopType != LoopType.Incremental)
			{
				Color ca = startValue.ca;
				color = startValue.cb;
				color2 = ca;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				Color color3 = new Color
				{
					r = startValue.ca.r + changeValue.ca.r * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					g = startValue.ca.g + changeValue.ca.g * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					b = startValue.ca.b + changeValue.ca.b * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					a = startValue.ca.a + changeValue.ca.a * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)))
				};
				color = new Color
				{
					r = startValue.cb.r + changeValue.cb.r * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					g = startValue.cb.g + changeValue.cb.g * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					b = startValue.cb.b + changeValue.cb.b * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0))),
					a = startValue.cb.a + changeValue.cb.a * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)))
				};
				color2 = color3;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					float num = ((t.loopType == LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					Color color4 = new Color
					{
						r = color2.r + changeValue.ca.r * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						g = color2.g + changeValue.ca.g * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						b = color2.b + changeValue.ca.b * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						a = color2.a + changeValue.ca.a * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)))
					};
					color = new Color
					{
						r = color.r + changeValue.cb.r * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						g = color.g + changeValue.cb.g * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						b = color.b + changeValue.cb.b * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))),
						a = color.a + changeValue.cb.a * num * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)))
					};
					color2 = color4;
				}
			}
			float num2 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if (!options.alphaOnly)
			{
				if (setter == null)
				{
					throw new NullReferenceException();
				}
				setter(new Color2
				{
					ca = 
					{
						r = color2.r + num2 * changeValue.ca.r,
						g = color2.g + num2 * changeValue.ca.g,
						b = color2.b + num2 * changeValue.ca.b,
						a = color2.a + num2 * changeValue.ca.a
					},
					cb = 
					{
						r = color.r + num2 * changeValue.cb.r,
						g = color.g + num2 * changeValue.cb.g,
						b = color.b + num2 * changeValue.cb.b,
						a = color.a + num2 * changeValue.cb.a
					}
				});
			}
			else
			{
				Color2 color5 = getter();
				setter(new Color2
				{
					ca = 
					{
						r = color5.ca.r,
						g = color5.ca.g,
						b = color5.ca.b,
						a = color2.a + num2 * changeValue.ca.a
					},
					cb = 
					{
						r = color5.cb.r,
						g = color5.cb.g,
						b = color5.cb.b,
						a = color.a + num2 * changeValue.cb.a
					}
				});
			}
		}
	}
}
