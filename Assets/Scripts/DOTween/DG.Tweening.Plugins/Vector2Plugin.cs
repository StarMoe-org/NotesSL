using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector2Plugin : ABSTweenPlugin<Vector2, Vector2, VectorOptions>
	{
		public override void Reset(TweenerCore<Vector2, Vector2, VectorOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Vector2, Vector2, VectorOptions> t, bool isRelative)
		{
			DOGetter<Vector2> getter = t.getter;
			float y = t.endValue.y;
			float x = t.endValue.x;
			Vector2 endValue = getter();
			AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.endValue = endValue;
			t.startValue = new Vector2
			{
				x = x + ((!isRelative) ? -0f : endValue.x),
				y = y + ((!isRelative) ? -0f : endValue.y)
			};
			float num2;
			float num3;
			if (axisConstraint != AxisConstraint.X)
			{
				float num = ((axisConstraint == AxisConstraint.Y) ? endValue.x : (x + ((!isRelative) ? -0f : endValue.x)));
				num2 = y + ((!isRelative) ? -0f : endValue.y);
				num3 = num;
			}
			else
			{
				float num4 = x + ((!isRelative) ? -0f : endValue.x);
				num2 = endValue.y;
				num3 = num4;
			}
			if (t.plugOptions.snapping)
			{
				double num8;
				if (!(num3 >= 0f))
				{
					double num5 = Math.Truncate(num3);
					if ((((double)num3 != num5) ? ((double)num3 - num5) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num6 = -1.0;
						double num7 = num5;
						num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (num5 + num6) : num5);
					}
					else
					{
						num8 = Math.Ceiling((double)num3 + -0.5);
					}
				}
				else
				{
					double num9 = Math.Truncate(num3);
					if ((((double)num3 != num9) ? ((double)num3 - num9) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num6 = 1.0;
						double num10 = num9;
						num8 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (num9 + num6) : num9);
					}
					else
					{
						num8 = Math.Floor((double)num3 + 0.5);
					}
				}
				double num14;
				if (!(num2 >= 0f))
				{
					double num11 = Math.Truncate(num2);
					if ((((double)num2 != num11) ? ((double)num2 - num11) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num12 = -1.0;
						double num13 = num11;
						num14 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (num11 + num12) : num11);
					}
					else
					{
						num14 = Math.Ceiling((double)num2 + -0.5);
					}
				}
				else
				{
					double num15 = Math.Truncate(num2);
					if ((((double)num2 != num15) ? ((double)num2 - num15) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num12 = 1.0;
						double num16 = num15;
						num14 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (num15 + num12) : num15);
					}
					else
					{
						num14 = Math.Floor((double)num2 + 0.5);
					}
				}
				num3 = (float)num8;
				num2 = (float)num14;
			}
			t.setter(new Vector2
			{
				x = num3,
				y = num2
			});
		}

		public override Vector2 ConvertToStartValue(TweenerCore<Vector2, Vector2, VectorOptions> t, Vector2 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Vector2, Vector2, VectorOptions> t)
		{
			Vector2 startValue = t.startValue;
			Vector2 endValue = t.endValue;
			t.endValue = new Vector2
			{
				x = endValue.x + startValue.x,
				y = endValue.y + startValue.y
			};
		}

		public override void SetChangeValue(TweenerCore<Vector2, Vector2, VectorOptions> t)
		{
			switch (t.plugOptions.axisConstraint)
			{
			case AxisConstraint.X:
			{
				float x = t.endValue.x;
				float x2 = t.startValue.x;
				t.changeValue = new Vector2
				{
					x = x - x2
				};
				break;
			}
			default:
			{
				Vector2 startValue = t.startValue;
				Vector2 endValue = t.endValue;
				t.changeValue = new Vector2
				{
					x = endValue.x - startValue.x,
					y = endValue.y - startValue.y
				};
				break;
			}
			case AxisConstraint.Y:
			{
				float y = t.endValue.y;
				float y2 = t.startValue.y;
				t.changeValue = new Vector2
				{
					y = y - y2
				};
				break;
			}
			}
		}

		public override float GetSpeedBasedDuration(VectorOptions options, float unitsXSecond, Vector2 changeValue)
		{
			return (float)Math.Sqrt(changeValue.x * changeValue.x + changeValue.y * changeValue.y) / unitsXSecond;
		}

		public override void EvaluateAndApply(VectorOptions options, Tween t, bool isRelative, DOGetter<Vector2> getter, DOSetter<Vector2> setter, float elapsed, Vector2 startValue, Vector2 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num;
			float num2;
			if (loopType != LoopType.Incremental)
			{
				float x = startValue.x;
				num = startValue.y;
				num2 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num3 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num2 = num3;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num4 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num5 = num2 + changeValue.x * (float)num4 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num += changeValue.y * (float)num4 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num2 = num5;
				}
			}
			float num6 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float y;
			float x2;
			double num19;
			if (options.axisConstraint != AxisConstraint.Y)
			{
				if (options.axisConstraint == AxisConstraint.X)
				{
					Vector2 vector = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float num7 = num2 + changeValue.x * num6;
						y = vector.y;
						x2 = num7;
					}
					else
					{
						double num10;
						if (!(num2 + changeValue.x * num6 >= 0f))
						{
							if ((((double)(num2 + changeValue.x * num6) != Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num8 = -1.0;
								double num9 = Math.Truncate(num2 + changeValue.x * num6);
								num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.x * num6) + num8) : Math.Truncate(num2 + changeValue.x * num6));
							}
							else
							{
								num10 = Math.Ceiling((double)(num2 + changeValue.x * num6) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.x * num6) != Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num8 = 1.0;
							double num11 = Math.Truncate(num2 + changeValue.x * num6);
							num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.x * num6) + num8) : Math.Truncate(num2 + changeValue.x * num6));
						}
						else
						{
							num10 = Math.Floor((double)(num2 + changeValue.x * num6) + 0.5);
						}
						float num12 = (float)num10;
						y = vector.y;
						x2 = num12;
					}
				}
				else
				{
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 != 0L)
					{
						double num15;
						if (!(num2 + changeValue.x * num6 >= 0f))
						{
							if ((((double)(num2 + changeValue.x * num6) != Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num13 = -1.0;
								double num14 = Math.Truncate(num2 + changeValue.x * num6);
								num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.x * num6) + num13) : Math.Truncate(num2 + changeValue.x * num6));
							}
							else
							{
								num15 = Math.Ceiling((double)(num2 + changeValue.x * num6) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.x * num6) != Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num13 = 1.0;
							double num16 = Math.Truncate(num2 + changeValue.x * num6);
							num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.x * num6) + num13) : Math.Truncate(num2 + changeValue.x * num6));
						}
						else
						{
							num15 = Math.Floor((double)(num2 + changeValue.x * num6) + 0.5);
						}
						if (!(num + changeValue.y * num6 >= 0f))
						{
							if ((((double)(num + changeValue.y * num6) != Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num17 = -1.0;
								double num18 = Math.Truncate(num + changeValue.y * num6);
								num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.y * num6) + num17) : Math.Truncate(num + changeValue.y * num6));
							}
							else
							{
								num19 = Math.Ceiling((double)(num + changeValue.y * num6) + -0.5);
							}
						}
						else if ((((double)(num + changeValue.y * num6) != Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num17 = 1.0;
							double num20 = Math.Truncate(num + changeValue.y * num6);
							num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.y * num6) + num17) : Math.Truncate(num + changeValue.y * num6));
						}
						else
						{
							num19 = Math.Floor((double)(num + changeValue.y * num6) + 0.5);
						}
						x2 = (float)num15;
						y = (float)num19;
						goto IL_17e4;
					}
					float num21 = num2 + changeValue.x * num6;
					y = num + changeValue.y * num6;
					x2 = num21;
				}
			}
			else
			{
				Vector2 vector2 = getter();
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					float x3 = vector2.x;
					y = num + changeValue.y * num6;
					x2 = x3;
				}
				else if (!(num + changeValue.y * num6 >= 0f))
				{
					if ((((double)(num + changeValue.y * num6) != Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num22 = -1.0;
						float x4 = vector2.x;
						double num23 = Math.Truncate(num + changeValue.y * num6);
						num19 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.y * num6) + num22) : Math.Truncate(num + changeValue.y * num6));
						x2 = x4;
						y = (float)num19;
					}
					else
					{
						float x5 = vector2.x;
						num19 = Math.Ceiling((double)(num + changeValue.y * num6) + -0.5);
						x2 = x5;
						y = (float)num19;
					}
				}
				else
				{
					if ((((double)(num + changeValue.y * num6) != Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num22 = 1.0;
						float x6 = vector2.x;
						double num24 = Math.Truncate(num + changeValue.y * num6);
						num19 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.y * num6) + num22) : Math.Truncate(num + changeValue.y * num6));
						x2 = x6;
						y = (float)num19;
						goto IL_17e4;
					}
					float x7 = vector2.x;
					num19 = Math.Floor((double)(num + changeValue.y * num6) + 0.5);
					x2 = x7;
					y = (float)num19;
				}
			}
			IL_17e4:
			setter(new Vector2
			{
				x = x2,
				y = y
			});
			return;
		}
	}
}
