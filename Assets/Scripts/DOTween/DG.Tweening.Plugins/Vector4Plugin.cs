using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector4Plugin : ABSTweenPlugin<Vector4, Vector4, VectorOptions>
	{
		public override void Reset(TweenerCore<Vector4, Vector4, VectorOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Vector4, Vector4, VectorOptions> t, bool isRelative)
		{
			DOGetter<Vector4> getter = t.getter;
			float num = t.endValue.x;
			float num2 = t.endValue.y;
			float num3 = t.endValue.z;
			float num4 = t.endValue.w;
			Vector4 vector = (t.endValue = getter());
			if (isRelative)
			{
				float num5 = num + vector.x;
				float num6 = num2 + vector.y;
				float num7 = num3 + vector.z;
				num4 += vector.w;
				num3 = num7;
				num2 = num6;
				num = num5;
			}
			AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.startValue = new Vector4
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			};
			if (axisConstraint > AxisConstraint.Y)
			{
				if (axisConstraint != AxisConstraint.Z)
				{
					if (axisConstraint != AxisConstraint.W)
					{
						goto IL_0277;
					}
					num3 = vector.z;
				}
				else
				{
					num4 = vector.w;
				}
				num2 = vector.y;
				num = vector.x;
			}
			else
			{
				switch (axisConstraint)
				{
				case AxisConstraint.Y:
				{
					float z2 = vector.z;
					num4 = vector.w;
					num3 = z2;
					num = vector.x;
					break;
				}
				case AxisConstraint.X:
				{
					float y = vector.y;
					float z = vector.z;
					num4 = vector.w;
					num3 = z;
					num2 = y;
					break;
				}
				}
			}
			IL_0277:
			if (t.plugOptions.snapping)
			{
				double num11;
				if (!(num >= 0f))
				{
					double num8 = Math.Truncate(num);
					if ((((double)num != num8) ? ((double)num - num8) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num9 = -1.0;
						double num10 = num8;
						num11 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (num8 + num9) : num8);
					}
					else
					{
						num11 = Math.Ceiling((double)num + -0.5);
					}
				}
				else
				{
					double num12 = Math.Truncate(num);
					if ((((double)num != num12) ? ((double)num - num12) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num9 = 1.0;
						double num13 = num12;
						num11 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (num12 + num9) : num12);
					}
					else
					{
						num11 = Math.Floor((double)num + 0.5);
					}
				}
				double num17;
				if (!(num2 >= 0f))
				{
					double num14 = Math.Truncate(num2);
					if ((((double)num2 != num14) ? ((double)num2 - num14) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num15 = -1.0;
						double num16 = num14;
						num17 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (num14 + num15) : num14);
					}
					else
					{
						num17 = Math.Ceiling((double)num2 + -0.5);
					}
				}
				else
				{
					double num18 = Math.Truncate(num2);
					if ((((double)num2 != num18) ? ((double)num2 - num18) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num15 = 1.0;
						double num19 = num18;
						num17 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (num18 + num15) : num18);
					}
					else
					{
						num17 = Math.Floor((double)num2 + 0.5);
					}
				}
				double num23;
				if (!(num3 >= 0f))
				{
					double num20 = Math.Truncate(num3);
					if ((((double)num3 != num20) ? ((double)num3 - num20) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num21 = -1.0;
						double num22 = num20;
						num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (num20 + num21) : num20);
					}
					else
					{
						num23 = Math.Ceiling((double)num3 + -0.5);
					}
				}
				else
				{
					double num24 = Math.Truncate(num3);
					if ((((double)num3 != num24) ? ((double)num3 - num24) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num21 = 1.0;
						double num25 = num24;
						num23 = (((((num25 != num25) ? 0L : ((!(num25 < 9.223372036854776E+18)) ? long.MaxValue : ((num25 > -9.223372036854776E+18) ? ((long)num25) : long.MinValue))) & 1L) != 0L) ? (num24 + num21) : num24);
					}
					else
					{
						num23 = Math.Floor((double)num3 + 0.5);
					}
				}
				double num29;
				if (!(num4 >= 0f))
				{
					double num26 = Math.Truncate(num4);
					if ((((double)num4 != num26) ? ((double)num4 - num26) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num27 = -1.0;
						double num28 = num26;
						num29 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (num26 + num27) : num26);
					}
					else
					{
						num29 = Math.Ceiling((double)num4 + -0.5);
					}
				}
				else
				{
					double num30 = Math.Truncate(num4);
					if ((((double)num4 != num30) ? ((double)num4 - num30) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num27 = 1.0;
						double num31 = num30;
						num29 = (((((num31 != num31) ? 0L : ((!(num31 < 9.223372036854776E+18)) ? long.MaxValue : ((num31 > -9.223372036854776E+18) ? ((long)num31) : long.MinValue))) & 1L) != 0L) ? (num30 + num27) : num30);
					}
					else
					{
						num29 = Math.Floor((double)num4 + 0.5);
					}
				}
				num = (float)num11;
				num2 = (float)num17;
				num3 = (float)num23;
				num4 = (float)num29;
			}
			t.setter(new Vector4
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			});
		}

		public override Vector4 ConvertToStartValue(TweenerCore<Vector4, Vector4, VectorOptions> t, Vector4 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<Vector4, Vector4, VectorOptions> t)
		{
			Vector4 startValue = t.startValue;
			Vector4 endValue = t.endValue;
			t.endValue = new Vector4
			{
				x = endValue.x + startValue.x,
				y = endValue.y + startValue.y,
				z = endValue.z + startValue.z,
				w = endValue.w + startValue.w
			};
		}

		public override void SetChangeValue(TweenerCore<Vector4, Vector4, VectorOptions> t)
		{
			Vector4 changeValue;
			switch (t.plugOptions.axisConstraint)
			{
			case AxisConstraint.W:
			{
				float w = t.endValue.w;
				float w2 = t.startValue.w;
				changeValue = new Vector4
				{
					w = w - w2
				};
				break;
			}
			case AxisConstraint.Z:
			{
				float z = t.endValue.z;
				float z2 = t.startValue.z;
				changeValue = new Vector4
				{
					z = z - z2
				};
				break;
			}
			case AxisConstraint.Y:
			{
				float y = t.endValue.y;
				float y2 = t.startValue.y;
				changeValue = new Vector4
				{
					y = y - y2
				};
				break;
			}
			default:
			{
				Vector4 startValue = t.startValue;
				Vector4 endValue = t.endValue;
				changeValue = new Vector4
				{
					x = endValue.x - startValue.x,
					y = endValue.y - startValue.y,
					z = endValue.z - startValue.z,
					w = endValue.w - startValue.w
				};
				break;
			}
			case AxisConstraint.X:
			{
				float x = t.endValue.x;
				float x2 = t.startValue.x;
				changeValue = new Vector4
				{
					x = x - x2
				};
				break;
			}
			}
			t.changeValue = changeValue;
		}

		public override float GetSpeedBasedDuration(VectorOptions options, float unitsXSecond, Vector4 changeValue)
		{
			return (float)Math.Sqrt(changeValue.w * changeValue.w + (changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y))) / unitsXSecond;
		}

		public override void EvaluateAndApply(VectorOptions options, Tween t, bool isRelative, DOGetter<Vector4> getter, DOSetter<Vector4> setter, float elapsed, Vector4 startValue, Vector4 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			float num4;
			if (loopType != LoopType.Incremental)
			{
				float w = startValue.w;
				float z = startValue.z;
				float y = startValue.y;
				num = startValue.x;
				num2 = y;
				num3 = z;
				num4 = w;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.w + changeValue.w * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num6 = startValue.z + changeValue.z * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num7 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num8 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num9 = num4 + changeValue.w * (float)num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					float num10 = num3 + changeValue.z * (float)num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					float num11 = num2 + changeValue.y * (float)num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num += changeValue.x * (float)num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float w2;
			float z3;
			float y3;
			float x2;
			if (options.axisConstraint > AxisConstraint.Y)
			{
				if (options.axisConstraint != AxisConstraint.Z)
				{
					if (options.axisConstraint != AxisConstraint.W)
					{
						goto IL_14fc;
					}
					Vector4 vector = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float x = vector.x;
						float y2 = vector.y;
						float z2 = vector.z;
						w2 = num4 + changeValue.w * num12;
						z3 = z2;
						y3 = y2;
						x2 = x;
					}
					else if (!(num4 + changeValue.w * num12 >= 0f))
					{
						if ((((double)(num4 + changeValue.w * num12) != Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num13 = -1.0;
							float x3 = vector.x;
							float y4 = vector.y;
							float z4 = vector.z;
							double num14 = Math.Truncate(num4 + changeValue.w * num12);
							double num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.w * num12) + num13) : Math.Truncate(num4 + changeValue.w * num12));
							z3 = z4;
							y3 = y4;
							x2 = x3;
							w2 = (float)num15;
						}
						else
						{
							float x4 = vector.x;
							float y5 = vector.y;
							float z5 = vector.z;
							double num15 = Math.Ceiling((double)(num4 + changeValue.w * num12) + -0.5);
							z3 = z5;
							y3 = y5;
							x2 = x4;
							w2 = (float)num15;
						}
					}
					else if ((((double)(num4 + changeValue.w * num12) != Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num13 = 1.0;
						float x5 = vector.x;
						float y6 = vector.y;
						float z6 = vector.z;
						double num16 = Math.Truncate(num4 + changeValue.w * num12);
						double num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.w * num12) + num13) : Math.Truncate(num4 + changeValue.w * num12));
						z3 = z6;
						y3 = y6;
						x2 = x5;
						w2 = (float)num15;
					}
					else
					{
						float x6 = vector.x;
						float y7 = vector.y;
						float z7 = vector.z;
						double num15 = Math.Floor((double)(num4 + changeValue.w * num12) + 0.5);
						z3 = z7;
						y3 = y7;
						x2 = x6;
						w2 = (float)num15;
					}
				}
				else
				{
					Vector4 vector2 = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float x7 = vector2.x;
						float y8 = vector2.y;
						float num17 = num3 + changeValue.z * num12;
						w2 = vector2.w;
						z3 = num17;
						y3 = y8;
						x2 = x7;
					}
					else
					{
						double num20;
						if (!(num3 + changeValue.z * num12 >= 0f))
						{
							if ((((double)(num3 + changeValue.z * num12) != Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num18 = -1.0;
								double num19 = Math.Truncate(num3 + changeValue.z * num12);
								num20 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.z * num12) + num18) : Math.Truncate(num3 + changeValue.z * num12));
							}
							else
							{
								num20 = Math.Ceiling((double)(num3 + changeValue.z * num12) + -0.5);
							}
						}
						else if ((((double)(num3 + changeValue.z * num12) != Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num18 = 1.0;
							double num21 = Math.Truncate(num3 + changeValue.z * num12);
							num20 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.z * num12) + num18) : Math.Truncate(num3 + changeValue.z * num12));
						}
						else
						{
							num20 = Math.Floor((double)(num3 + changeValue.z * num12) + 0.5);
						}
						float x8 = vector2.x;
						float y9 = vector2.y;
						float num22 = (float)num20;
						w2 = vector2.w;
						z3 = num22;
						y3 = y9;
						x2 = x8;
					}
				}
			}
			else if (options.axisConstraint != AxisConstraint.X)
			{
				if (options.axisConstraint != AxisConstraint.Y)
				{
					goto IL_14fc;
				}
				Vector4 vector3 = getter();
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					float x9 = vector3.x;
					float num23 = num2 + changeValue.y * num12;
					float z8 = vector3.z;
					w2 = vector3.w;
					z3 = z8;
					y3 = num23;
					x2 = x9;
				}
				else
				{
					double num26;
					if (!(num2 + changeValue.y * num12 >= 0f))
					{
						if ((((double)(num2 + changeValue.y * num12) != Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num24 = -1.0;
							double num25 = Math.Truncate(num2 + changeValue.y * num12);
							num26 = (((((num25 != num25) ? 0L : ((!(num25 < 9.223372036854776E+18)) ? long.MaxValue : ((num25 > -9.223372036854776E+18) ? ((long)num25) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num12) + num24) : Math.Truncate(num2 + changeValue.y * num12));
						}
						else
						{
							num26 = Math.Ceiling((double)(num2 + changeValue.y * num12) + -0.5);
						}
					}
					else if ((((double)(num2 + changeValue.y * num12) != Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num24 = 1.0;
						double num27 = Math.Truncate(num2 + changeValue.y * num12);
						num26 = (((((num27 != num27) ? 0L : ((!(num27 < 9.223372036854776E+18)) ? long.MaxValue : ((num27 > -9.223372036854776E+18) ? ((long)num27) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num12) + num24) : Math.Truncate(num2 + changeValue.y * num12));
					}
					else
					{
						num26 = Math.Floor((double)(num2 + changeValue.y * num12) + 0.5);
					}
					float x10 = vector3.x;
					float num28 = (float)num26;
					float z9 = vector3.z;
					w2 = vector3.w;
					z3 = z9;
					y3 = num28;
					x2 = x10;
				}
			}
			else
			{
				Vector4 vector4 = getter();
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					float num29 = num + changeValue.x * num12;
					float y10 = vector4.y;
					float z10 = vector4.z;
					w2 = vector4.w;
					z3 = z10;
					y3 = y10;
					x2 = num29;
				}
				else
				{
					double num32;
					if (!(num + changeValue.x * num12 >= 0f))
					{
						if ((((double)(num + changeValue.x * num12) != Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num30 = -1.0;
							double num31 = Math.Truncate(num + changeValue.x * num12);
							num32 = (((((num31 != num31) ? 0L : ((!(num31 < 9.223372036854776E+18)) ? long.MaxValue : ((num31 > -9.223372036854776E+18) ? ((long)num31) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.x * num12) + num30) : Math.Truncate(num + changeValue.x * num12));
						}
						else
						{
							num32 = Math.Ceiling((double)(num + changeValue.x * num12) + -0.5);
						}
					}
					else if ((((double)(num + changeValue.x * num12) != Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num30 = 1.0;
						double num33 = Math.Truncate(num + changeValue.x * num12);
						num32 = (((((num33 != num33) ? 0L : ((!(num33 < 9.223372036854776E+18)) ? long.MaxValue : ((num33 > -9.223372036854776E+18) ? ((long)num33) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.x * num12) + num30) : Math.Truncate(num + changeValue.x * num12));
					}
					else
					{
						num32 = Math.Floor((double)(num + changeValue.x * num12) + 0.5);
					}
					float num34 = (float)num32;
					float y11 = vector4.y;
					float z11 = vector4.z;
					w2 = vector4.w;
					z3 = z11;
					y3 = y11;
					x2 = num34;
				}
			}
			goto IL_2ec0;
			IL_14fc:
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				float num35 = num + changeValue.x * num12;
				float num36 = num2 + changeValue.y * num12;
				float num37 = num3 + changeValue.z * num12;
				w2 = num4 + changeValue.w * num12;
				z3 = num37;
				y3 = num36;
				x2 = num35;
			}
			else
			{
				double num40;
				if (!(num + changeValue.x * num12 >= 0f))
				{
					if ((((double)(num + changeValue.x * num12) != Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num38 = -1.0;
						double num39 = Math.Truncate(num + changeValue.x * num12);
						num40 = (((((num39 != num39) ? 0L : ((!(num39 < 9.223372036854776E+18)) ? long.MaxValue : ((num39 > -9.223372036854776E+18) ? ((long)num39) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.x * num12) + num38) : Math.Truncate(num + changeValue.x * num12));
					}
					else
					{
						num40 = Math.Ceiling((double)(num + changeValue.x * num12) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.x * num12) != Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num38 = 1.0;
					double num41 = Math.Truncate(num + changeValue.x * num12);
					num40 = (((((num41 != num41) ? 0L : ((!(num41 < 9.223372036854776E+18)) ? long.MaxValue : ((num41 > -9.223372036854776E+18) ? ((long)num41) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num + changeValue.x * num12) + num38) : Math.Truncate(num + changeValue.x * num12));
				}
				else
				{
					num40 = Math.Floor((double)(num + changeValue.x * num12) + 0.5);
				}
				double num44;
				if (!(num2 + changeValue.y * num12 >= 0f))
				{
					if ((((double)(num2 + changeValue.y * num12) != Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num42 = -1.0;
						double num43 = Math.Truncate(num2 + changeValue.y * num12);
						num44 = (((((num43 != num43) ? 0L : ((!(num43 < 9.223372036854776E+18)) ? long.MaxValue : ((num43 > -9.223372036854776E+18) ? ((long)num43) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num12) + num42) : Math.Truncate(num2 + changeValue.y * num12));
					}
					else
					{
						num44 = Math.Ceiling((double)(num2 + changeValue.y * num12) + -0.5);
					}
				}
				else if ((((double)(num2 + changeValue.y * num12) != Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num42 = 1.0;
					double num45 = Math.Truncate(num2 + changeValue.y * num12);
					num44 = (((((num45 != num45) ? 0L : ((!(num45 < 9.223372036854776E+18)) ? long.MaxValue : ((num45 > -9.223372036854776E+18) ? ((long)num45) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num2 + changeValue.y * num12) + num42) : Math.Truncate(num2 + changeValue.y * num12));
				}
				else
				{
					num44 = Math.Floor((double)(num2 + changeValue.y * num12) + 0.5);
				}
				double num48;
				if (!(num3 + changeValue.z * num12 >= 0f))
				{
					if ((((double)(num3 + changeValue.z * num12) != Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num46 = -1.0;
						double num47 = Math.Truncate(num3 + changeValue.z * num12);
						num48 = (((((num47 != num47) ? 0L : ((!(num47 < 9.223372036854776E+18)) ? long.MaxValue : ((num47 > -9.223372036854776E+18) ? ((long)num47) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.z * num12) + num46) : Math.Truncate(num3 + changeValue.z * num12));
					}
					else
					{
						num48 = Math.Ceiling((double)(num3 + changeValue.z * num12) + -0.5);
					}
				}
				else if ((((double)(num3 + changeValue.z * num12) != Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num46 = 1.0;
					double num49 = Math.Truncate(num3 + changeValue.z * num12);
					num48 = (((((num49 != num49) ? 0L : ((!(num49 < 9.223372036854776E+18)) ? long.MaxValue : ((num49 > -9.223372036854776E+18) ? ((long)num49) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num3 + changeValue.z * num12) + num46) : Math.Truncate(num3 + changeValue.z * num12));
				}
				else
				{
					num48 = Math.Floor((double)(num3 + changeValue.z * num12) + 0.5);
				}
				double num15;
				if (!(num4 + changeValue.w * num12 >= 0f))
				{
					if ((((double)(num4 + changeValue.w * num12) != Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num50 = -1.0;
						double num51 = Math.Truncate(num4 + changeValue.w * num12);
						num15 = (((((num51 != num51) ? 0L : ((!(num51 < 9.223372036854776E+18)) ? long.MaxValue : ((num51 > -9.223372036854776E+18) ? ((long)num51) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.w * num12) + num50) : Math.Truncate(num4 + changeValue.w * num12));
					}
					else
					{
						num15 = Math.Ceiling((double)(num4 + changeValue.w * num12) + -0.5);
					}
				}
				else if ((((double)(num4 + changeValue.w * num12) != Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num50 = 1.0;
					double num52 = Math.Truncate(num4 + changeValue.w * num12);
					num15 = (((((num52 != num52) ? 0L : ((!(num52 < 9.223372036854776E+18)) ? long.MaxValue : ((num52 > -9.223372036854776E+18) ? ((long)num52) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(num4 + changeValue.w * num12) + num50) : Math.Truncate(num4 + changeValue.w * num12));
				}
				else
				{
					num15 = Math.Floor((double)(num4 + changeValue.w * num12) + 0.5);
				}
				x2 = (float)num40;
				y3 = (float)num44;
				z3 = (float)num48;
				w2 = (float)num15;
			}
			IL_2ec0:
			setter(new Vector4
			{
				x = x2,
				y = y3,
				z = z3,
				w = w2
			});
		}
	}
}
