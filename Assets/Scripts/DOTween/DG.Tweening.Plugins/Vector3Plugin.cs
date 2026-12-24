using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector3Plugin : ABSTweenPlugin<Vector3, Vector3, VectorOptions>
	{
		public override void Reset(TweenerCore<Vector3, Vector3, VectorOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Vector3, Vector3, VectorOptions> t, bool isRelative)
		{
			DOGetter<Vector3> getter = t.getter;
			float z = t.endValue.z;
			float y = t.endValue.y;
			float x = t.endValue.x;
			Vector3 endValue = getter();
			AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.endValue = endValue;
			t.startValue = new Vector3
			{
				x = x + ((!isRelative) ? -0f : endValue.x),
				y = y + ((!isRelative) ? -0f : endValue.y),
				z = z + ((!isRelative) ? -0f : endValue.z)
			};
			float num3;
			float num4;
			float num5;
			if (axisConstraint != AxisConstraint.X)
			{
				if (axisConstraint != AxisConstraint.Z)
				{
					float num = ((axisConstraint == AxisConstraint.Y) ? endValue.x : (x + ((!isRelative) ? -0f : endValue.x)));
					float num2 = y + ((!isRelative) ? -0f : endValue.y);
					num3 = ((axisConstraint == AxisConstraint.Y) ? endValue.z : (z + ((!isRelative) ? -0f : endValue.z)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					float x2 = endValue.x;
					float y2 = endValue.y;
					num3 = z + ((!isRelative) ? -0f : endValue.z);
					num4 = y2;
					num5 = x2;
				}
			}
			else
			{
				float num6 = x + ((!isRelative) ? -0f : endValue.x);
				float y3 = endValue.y;
				num3 = endValue.z;
				num4 = y3;
				num5 = num6;
			}
			if (t.plugOptions.snapping)
			{
				double num10;
				if (!(num5 >= 0f))
				{
					double num7 = Math.Truncate(num5);
					if ((((double)num5 != num7) ? ((double)num5 - num7) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num8 = -1.0;
						double num9 = num7;
						num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (num7 + num8) : num7);
					}
					else
					{
						num10 = Math.Ceiling((double)num5 + -0.5);
					}
				}
				else
				{
					double num11 = Math.Truncate(num5);
					if ((((double)num5 != num11) ? ((double)num5 - num11) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num8 = 1.0;
						double num12 = num11;
						num10 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (num11 + num8) : num11);
					}
					else
					{
						num10 = Math.Floor((double)num5 + 0.5);
					}
				}
				double num16;
				if (!(num4 >= 0f))
				{
					double num13 = Math.Truncate(num4);
					if ((((double)num4 != num13) ? ((double)num4 - num13) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num14 = -1.0;
						double num15 = num13;
						num16 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? (num13 + num14) : num13);
					}
					else
					{
						num16 = Math.Ceiling((double)num4 + -0.5);
					}
				}
				else
				{
					double num17 = Math.Truncate(num4);
					if ((((double)num4 != num17) ? ((double)num4 - num17) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num14 = 1.0;
						double num18 = num17;
						num16 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (num17 + num14) : num17);
					}
					else
					{
						num16 = Math.Floor((double)num4 + 0.5);
					}
				}
				double num22;
				if (!(num3 >= 0f))
				{
					double num19 = Math.Truncate(num3);
					if ((((double)num3 != num19) ? ((double)num3 - num19) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num20 = -1.0;
						double num21 = num19;
						num22 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (num19 + num20) : num19);
					}
					else
					{
						num22 = Math.Ceiling((double)num3 + -0.5);
					}
				}
				else
				{
					double num23 = Math.Truncate(num3);
					if ((((double)num3 != num23) ? ((double)num3 - num23) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num20 = 1.0;
						double num24 = num23;
						num22 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (num23 + num20) : num23);
					}
					else
					{
						num22 = Math.Floor((double)num3 + 0.5);
					}
				}
				num5 = (float)num10;
				num4 = (float)num16;
				num3 = (float)num22;
			}
			t.setter(new Vector3
			{
				x = num5,
				y = num4,
				z = num3
			});
		}

		public override Vector3 ConvertToStartValue(TweenerCore<Vector3, Vector3, VectorOptions> t, Vector3 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Vector3, Vector3, VectorOptions> t)
		{
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			float x2 = t.startValue.x;
			float y2 = t.startValue.y;
			float z2 = t.startValue.z;
			t.endValue = new Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		public override void SetChangeValue(TweenerCore<Vector3, Vector3, VectorOptions> t)
		{
			float x;
			float y;
			float z3;
			switch (t.plugOptions.axisConstraint)
			{
			case AxisConstraint.X:
				x = t.endValue.x - t.startValue.x;
				y = 0f;
				z3 = 0f;
				break;
			default:
			{
				float x2 = t.endValue.x;
				float x3 = t.startValue.x;
				float y2 = t.endValue.y;
				float z4 = t.endValue.z;
				float y3 = t.startValue.y;
				float z5 = t.startValue.z;
				x = x2 - x3;
				y = y2 - y3;
				z3 = z4 - z5;
				break;
			}
			case AxisConstraint.Y:
				y = t.endValue.y - t.startValue.y;
				z3 = 0f;
				x = 0f;
				break;
			case AxisConstraint.Z:
			{
				float z = t.endValue.z;
				float z2 = t.startValue.z;
				y = 0f;
				z3 = z - z2;
				x = 0f;
				break;
			}
			}
			t.changeValue = new Vector3
			{
				x = x,
				y = y,
				z = z3
			};
		}

		public override float GetSpeedBasedDuration(VectorOptions options, float unitsXSecond, Vector3 changeValue)
		{
			return (float)Math.Sqrt(changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y)) / unitsXSecond;
		}

		public override void EvaluateAndApply(VectorOptions options, Tween t, bool isRelative, DOGetter<Vector3> getter, DOSetter<Vector3> setter, float elapsed, Vector3 startValue, Vector3 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			if (loopType != LoopType.Incremental)
			{
				float x = startValue.x;
				float y = startValue.y;
				num = startValue.z;
				num2 = y;
				num3 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num4 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num5 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num = startValue.z + changeValue.z * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num2 = num5;
				num3 = num4;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num6 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num7 = num3 + changeValue.x * (float)num6 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					float num8 = num2 + changeValue.y * (float)num6 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num += changeValue.z * (float)num6 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num2 = num8;
					num3 = num7;
				}
			}
			float num9 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float z;
			float y3;
			float x2;
			if (options.axisConstraint != AxisConstraint.Z)
			{
				if (options.axisConstraint != AxisConstraint.Y)
				{
					if (options.axisConstraint == AxisConstraint.X)
					{
						Vector3 vector = getter();
						if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
						{
							float num10 = num3 + changeValue.x * num9;
							float y2 = vector.y;
							z = vector.z;
							y3 = y2;
							x2 = num10;
						}
						else
						{
							double num13;
							if (!(num3 + changeValue.x * num9 >= 0f))
							{
								if ((((double)(num3 + changeValue.x * num9) != Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num11 = -1.0;
									double num12 = Math.Truncate(num3 + changeValue.x * num9);
									num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.x * num9) + num11) : Math.Truncate(num3 + changeValue.x * num9));
								}
								else
								{
									num13 = Math.Ceiling((double)(num3 + changeValue.x * num9) + -0.5);
								}
							}
							else if ((((double)(num3 + changeValue.x * num9) != Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num11 = 1.0;
								double num14 = Math.Truncate(num3 + changeValue.x * num9);
								num13 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.x * num9) + num11) : Math.Truncate(num3 + changeValue.x * num9));
							}
							else
							{
								num13 = Math.Floor((double)(num3 + changeValue.x * num9) + 0.5);
							}
							float num15 = (float)num13;
							float y4 = vector.y;
							z = vector.z;
							y3 = y4;
							x2 = num15;
						}
					}
					else if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float num16 = num3 + changeValue.x * num9;
						float num17 = num2 + changeValue.y * num9;
						z = num + changeValue.z * num9;
						y3 = num17;
						x2 = num16;
					}
					else
					{
						double num20;
						if (!(num3 + changeValue.x * num9 >= 0f))
						{
							if ((((double)(num3 + changeValue.x * num9) != Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num18 = -1.0;
								double num19 = Math.Truncate(num3 + changeValue.x * num9);
								num20 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.x * num9) + num18) : Math.Truncate(num3 + changeValue.x * num9));
							}
							else
							{
								num20 = Math.Ceiling((double)(num3 + changeValue.x * num9) + -0.5);
							}
						}
						else if ((((double)(num3 + changeValue.x * num9) != Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num18 = 1.0;
							double num21 = Math.Truncate(num3 + changeValue.x * num9);
							num20 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.x * num9) + num18) : Math.Truncate(num3 + changeValue.x * num9));
						}
						else
						{
							num20 = Math.Floor((double)(num3 + changeValue.x * num9) + 0.5);
						}
						double num24;
						if (!(num2 + changeValue.y * num9 >= 0f))
						{
							if ((((double)(num2 + changeValue.y * num9) != Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num22 = -1.0;
								double num23 = Math.Truncate(num2 + changeValue.y * num9);
								num24 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num9) + num22) : Math.Truncate(num2 + changeValue.y * num9));
							}
							else
							{
								num24 = Math.Ceiling((double)(num2 + changeValue.y * num9) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.y * num9) != Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num22 = 1.0;
							double num25 = Math.Truncate(num2 + changeValue.y * num9);
							num24 = (((((num25 != num25) ? 0L : ((!(num25 < 9.223372036854776E+18)) ? long.MaxValue : ((num25 > -9.223372036854776E+18) ? ((long)num25) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num9) + num22) : Math.Truncate(num2 + changeValue.y * num9));
						}
						else
						{
							num24 = Math.Floor((double)(num2 + changeValue.y * num9) + 0.5);
						}
						double num28;
						if (!(num + changeValue.z * num9 >= 0f))
						{
							if ((((double)(num + changeValue.z * num9) != Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num26 = -1.0;
								double num27 = Math.Truncate(num + changeValue.z * num9);
								num28 = (((((num27 != num27) ? 0L : ((!(num27 < 9.223372036854776E+18)) ? long.MaxValue : ((num27 > -9.223372036854776E+18) ? ((long)num27) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.z * num9) + num26) : Math.Truncate(num + changeValue.z * num9));
							}
							else
							{
								num28 = Math.Ceiling((double)(num + changeValue.z * num9) + -0.5);
							}
						}
						else if ((((double)(num + changeValue.z * num9) != Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num26 = 1.0;
							double num29 = Math.Truncate(num + changeValue.z * num9);
							num28 = (((((num29 != num29) ? 0L : ((!(num29 < 9.223372036854776E+18)) ? long.MaxValue : ((num29 > -9.223372036854776E+18) ? ((long)num29) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.z * num9) + num26) : Math.Truncate(num + changeValue.z * num9));
						}
						else
						{
							num28 = Math.Floor((double)(num + changeValue.z * num9) + 0.5);
						}
						x2 = (float)num20;
						y3 = (float)num24;
						z = (float)num28;
					}
				}
				else
				{
					Vector3 vector2 = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float x3 = vector2.x;
						float num30 = num2 + changeValue.y * num9;
						z = vector2.z;
						y3 = num30;
						x2 = x3;
					}
					else
					{
						double num33;
						if (!(num2 + changeValue.y * num9 >= 0f))
						{
							if ((((double)(num2 + changeValue.y * num9) != Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num31 = -1.0;
								double num32 = Math.Truncate(num2 + changeValue.y * num9);
								num33 = (((((num32 != num32) ? 0L : ((!(num32 < 9.223372036854776E+18)) ? long.MaxValue : ((num32 > -9.223372036854776E+18) ? ((long)num32) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num9) + num31) : Math.Truncate(num2 + changeValue.y * num9));
							}
							else
							{
								num33 = Math.Ceiling((double)(num2 + changeValue.y * num9) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.y * num9) != Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num31 = 1.0;
							double num34 = Math.Truncate(num2 + changeValue.y * num9);
							num33 = (((((num34 != num34) ? 0L : ((!(num34 < 9.223372036854776E+18)) ? long.MaxValue : ((num34 > -9.223372036854776E+18) ? ((long)num34) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num9) + num31) : Math.Truncate(num2 + changeValue.y * num9));
						}
						else
						{
							num33 = Math.Floor((double)(num2 + changeValue.y * num9) + 0.5);
						}
						float x4 = vector2.x;
						float num35 = (float)num33;
						z = vector2.z;
						y3 = num35;
						x2 = x4;
					}
				}
			}
			else
			{
				Vector3 vector3 = getter();
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					float x5 = vector3.x;
					float y5 = vector3.y;
					z = num + changeValue.z * num9;
					y3 = y5;
					x2 = x5;
				}
				else if (!(num + changeValue.z * num9 >= 0f))
				{
					if ((((double)(num + changeValue.z * num9) != Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num36 = -1.0;
						float x6 = vector3.x;
						float y6 = vector3.y;
						double num37 = Math.Truncate(num + changeValue.z * num9);
						double num28 = (((((num37 != num37) ? 0L : ((!(num37 < 9.223372036854776E+18)) ? long.MaxValue : ((num37 > -9.223372036854776E+18) ? ((long)num37) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.z * num9) + num36) : Math.Truncate(num + changeValue.z * num9));
						y3 = y6;
						x2 = x6;
						z = (float)num28;
					}
					else
					{
						float x7 = vector3.x;
						float y7 = vector3.y;
						double num28 = Math.Ceiling((double)(num + changeValue.z * num9) + -0.5);
						y3 = y7;
						x2 = x7;
						z = (float)num28;
					}
				}
				else if ((((double)(num + changeValue.z * num9) != Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num36 = 1.0;
					float x8 = vector3.x;
					float y8 = vector3.y;
					double num38 = Math.Truncate(num + changeValue.z * num9);
					double num28 = (((((num38 != num38) ? 0L : ((!(num38 < 9.223372036854776E+18)) ? long.MaxValue : ((num38 > -9.223372036854776E+18) ? ((long)num38) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.z * num9) + num36) : Math.Truncate(num + changeValue.z * num9));
					y3 = y8;
					x2 = x8;
					z = (float)num28;
				}
				else
				{
					float x9 = vector3.x;
					float y9 = vector3.y;
					double num28 = Math.Floor((double)(num + changeValue.z * num9) + 0.5);
					y3 = y9;
					x2 = x9;
					z = (float)num28;
				}
			}
			setter(new Vector3
			{
				x = x2,
				y = y3,
				z = z
			});
		}
	}
}
