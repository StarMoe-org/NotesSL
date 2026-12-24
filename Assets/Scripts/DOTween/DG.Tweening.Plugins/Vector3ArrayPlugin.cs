using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector3ArrayPlugin : ABSTweenPlugin<Vector3, Vector3[], Vector3ArrayOptions>
	{
		public override void Reset(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override void SetFrom(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, bool isRelative)
		{
		}

		public override Vector3[] ConvertToStartValue(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, Vector3 value)
		{
			int num = t.endValue.Length;
			Vector3[] array = new Vector3[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (num2 != 0L)
					{
						Vector3[] endValue = t.endValue;
						if ((uint)(num3 + -1) >= (uint)endValue.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num2] = endValue[(nint)(num2 + -1L)];
					}
					else
					{
						array[0] = value;
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return array;
			}
			return array;
		}

		public override void SetRelativeEndValue(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			int num = t.endValue.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				Vector3[] endValue = t.endValue;
				if (num2 * 12L != 0L)
				{
					if ((uint)(num3 + -1) >= (uint)endValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					Vector3[] startValue = t.startValue;
					if ((uint)num2 >= (uint)startValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					startValue[(nint)num2] = endValue[(nint)(num2 + -1L)];
					endValue = t.endValue;
				}
				Vector3[] startValue2 = t.startValue;
				if ((uint)num2 >= (uint)startValue2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)num2 >= (uint)endValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float x = startValue2[(nint)num2].x;
				float y = startValue2[(nint)num2].y;
				float x2 = endValue[(nint)num2].x;
				float y2 = endValue[(nint)num2].y;
				float z = startValue2[(nint)num2].z;
				float z2 = endValue[(nint)num2].z;
				endValue[(nint)num2] = new Vector3
				{
					x = x + x2,
					y = y + y2,
					z = z + z2
				};
				if ((((uint)num + ((ulong)(uint)num << 1)) & 0x3FFFFFFFFFFFFFFFL) << 2 == (ulong)(num2 * 12L + 12L))
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public override void SetChangeValue(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			int num = t.endValue.Length;
			t.changeValue = new Vector3[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				Vector3[] endValue = t.endValue;
				if ((uint)num2 >= (uint)endValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector3[] startValue = t.startValue;
				if ((uint)num2 >= (uint)startValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector3[] changeValue = t.changeValue;
				if ((uint)num2 >= (uint)changeValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float x = endValue[(nint)num2].x;
				float y = endValue[(nint)num2].y;
				float x2 = startValue[(nint)num2].x;
				float y2 = startValue[(nint)num2].y;
				float z = endValue[(nint)num2].z;
				float z2 = startValue[(nint)num2].z;
				changeValue[(nint)num2] = new Vector3
				{
					x = x - x2,
					y = y - y2,
					z = z - z2
				};
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		public override float GetSpeedBasedDuration(Vector3ArrayOptions options, float unitsXSecond, Vector3[] changeValue)
		{
			int num = changeValue.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				float num3 = 0f;
				float num6;
				while (true)
				{
					float x = changeValue[(nint)num2].x;
					float y = changeValue[(nint)num2].y;
					float z = changeValue[(nint)num2].z;
					float num4 = options.durations[(nint)num2];
					float num5 = (float)Math.Sqrt(x * x + y * y + z * z) / num4;
					num6 = num3 + num5;
					options.durations[(nint)num2] = num5;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3 = num6;
				}
				return num6;
			}
			return 0f;
		}

		public override void EvaluateAndApply(Vector3ArrayOptions options, Tween t, bool isRelative, DOGetter<Vector3> getter, DOSetter<Vector3> setter, float elapsed, Vector3[] startValue, Vector3[] changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			LoopType loopType = t.loopType;
			float num = Vector3.zero.x;
			float num2 = Vector3.zero.y;
			float num3 = Vector3.zero.z;
			if (loopType == LoopType.Incremental)
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				if (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)) >= 1)
				{
					int num4 = startValue.Length;
					if (num4 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)(num4 + -1) >= (uint)changeValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float x = startValue[num4 + -1].x;
					float y = startValue[num4 + -1].y;
					float z = startValue[num4 + -1].z;
					float x2 = changeValue[num4 + -1].x;
					float y2 = changeValue[num4 + -1].y;
					float z2 = changeValue[num4 + -1].z;
					float x3 = startValue[0].x;
					float y3 = startValue[0].y;
					float z3 = startValue[0].z;
					num = (x + x2 - x3) * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
					num2 = (y + y2 - y3) * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
					num3 = (z + z2 - z3) * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					int num5 = ((loopType != LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					if ((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num5 >= 1)
					{
						int num6 = startValue.Length;
						if (num6 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)(num6 + -1) >= (uint)changeValue.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float x4 = startValue[num6 + -1].x;
						float y4 = startValue[num6 + -1].y;
						float z4 = startValue[num6 + -1].z;
						float x5 = changeValue[num6 + -1].x;
						float y5 = changeValue[num6 + -1].y;
						float z5 = changeValue[num6 + -1].z;
						float x6 = startValue[0].x;
						float y6 = startValue[0].y;
						float z6 = startValue[0].z;
						num += (x4 + x5 - x6) * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num5);
						num2 += (y4 + y5 - y6) * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num5);
						num3 += (z4 + z5 - z6) * (float)((completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0))) * num5);
					}
				}
			}
			int num7 = options.durations.Length;
			int num11;
			float num12;
			float time;
			long num13;
			if (num7 >= 1)
			{
				long num8 = 0L;
				float num9 = 0f;
				float num10 = 0f;
				num11 = 0;
				while (true)
				{
					num12 = options.durations[(nint)num8];
					if (num9 + num12 < elapsed)
					{
						if ((uint)num7 != num8 + 1L)
						{
							num8++;
							num9 += num12;
							num10 += num12;
							num11++;
							continue;
						}
						time = num10 + num12;
						num11 = 0;
						num13 = 0L;
						break;
					}
					time = elapsed - num10;
					num13 = (uint)num11;
					break;
				}
			}
			else
			{
				time = 0f;
				num12 = 0f;
				num11 = 0;
				num13 = 0L;
			}
			float num14 = EaseManager.Evaluate(t.easeType, t.customEase, time, num12, t.easeOvershootOrAmplitude, t.easePeriod);
			float z7;
			float y8;
			float x7;
			if (options.axisConstraint != AxisConstraint.Z)
			{
				if (options.axisConstraint != AxisConstraint.Y)
				{
					if (options.axisConstraint == AxisConstraint.X)
					{
						Vector3 vector = getter();
						if ((uint)num11 >= (uint)startValue.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)num11 >= (uint)changeValue.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float num15 = num + startValue[(nint)num13].x + num14 * changeValue[(nint)num13].x;
						if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
						{
							x7 = num15;
						}
						else
						{
							double num19;
							if (!(num15 >= 0f))
							{
								double num16 = Math.Truncate(num15);
								if ((((double)num15 != num16) ? ((double)num15 - num16) : (((double)num15 == 0.0) ? ((double)num15) : ((!((double)num15 < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num17 = num16 + -1.0;
									double num18 = num16;
									num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? num17 : num16);
								}
								else
								{
									num19 = Math.Ceiling((double)num15 + -0.5);
								}
							}
							else
							{
								double num20 = Math.Truncate(num15);
								if ((((double)num15 != num20) ? ((double)num15 - num20) : (((double)num15 == 0.0) ? ((double)num15) : ((!((double)num15 < 0.0)) ? 0.0 : -0.0))) == 0.5)
								{
									double num21 = num20 + 1.0;
									double num22 = num20;
									num19 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? num21 : num20);
								}
								else
								{
									num19 = Math.Floor((double)num15 + 0.5);
								}
							}
							x7 = (float)num19;
						}
						float y7 = vector.y;
						z7 = vector.z;
						y8 = y7;
						setter(new Vector3
						{
							x = x7,
							y = y8,
							z = z7
						});
						return;
					}
					if ((uint)num11 >= (uint)startValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num11 >= (uint)changeValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float num23 = num + startValue[(nint)num13].x + num14 * changeValue[(nint)num13].x;
					float y9 = startValue[(nint)num13].y;
					float z8 = startValue[(nint)num13].z;
					float y10 = changeValue[(nint)num13].y;
					float num24 = num2 + y9 + y10 * num14;
					float z9 = changeValue[(nint)num13].z;
					float num25 = num3 + z8 + z9 * num14;
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						x7 = num23;
						y8 = num24;
						z7 = num25;
					}
					else
					{
						double num29;
						if (!(num23 >= 0f))
						{
							double num26 = Math.Truncate(num23);
							if ((((double)num23 != num26) ? ((double)num23 - num26) : (((double)num23 == 0.0) ? ((double)num23) : ((!((double)num23 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num27 = num26 + -1.0;
								double num28 = num26;
								num29 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? num27 : num26);
							}
							else
							{
								num29 = Math.Ceiling((double)num23 + -0.5);
							}
						}
						else
						{
							double num30 = Math.Truncate(num23);
							if ((((double)num23 != num30) ? ((double)num23 - num30) : (((double)num23 == 0.0) ? ((double)num23) : ((!((double)num23 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num31 = num30 + 1.0;
								double num32 = num30;
								num29 = (((((num32 != num32) ? 0L : ((!(num32 < 9.223372036854776E+18)) ? long.MaxValue : ((num32 > -9.223372036854776E+18) ? ((long)num32) : long.MinValue))) & 1L) != 0L) ? num31 : num30);
							}
							else
							{
								num29 = Math.Floor((double)num23 + 0.5);
							}
						}
						float num33 = num2 + y9 + y10 * num14;
						double num37;
						if (!(num33 >= 0f))
						{
							double num34 = Math.Truncate(num33);
							if ((((double)num33 != num34) ? ((double)num33 - num34) : (((double)num33 == 0.0) ? ((double)num33) : ((!((double)num33 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num35 = num34 + -1.0;
								double num36 = num34;
								num37 = (((((num36 != num36) ? 0L : ((!(num36 < 9.223372036854776E+18)) ? long.MaxValue : ((num36 > -9.223372036854776E+18) ? ((long)num36) : long.MinValue))) & 1L) != 0L) ? num35 : num34);
							}
							else
							{
								num37 = Math.Ceiling((double)num33 + -0.5);
							}
						}
						else
						{
							double num38 = Math.Truncate(num33);
							if ((((double)num33 != num38) ? ((double)num33 - num38) : (((double)num33 == 0.0) ? ((double)num33) : ((!((double)num33 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num39 = num38 + 1.0;
								double num40 = num38;
								num37 = (((((num40 != num40) ? 0L : ((!(num40 < 9.223372036854776E+18)) ? long.MaxValue : ((num40 > -9.223372036854776E+18) ? ((long)num40) : long.MinValue))) & 1L) != 0L) ? num39 : num38);
							}
							else
							{
								num37 = Math.Floor((double)num33 + 0.5);
							}
						}
						float num41 = num3 + z8 + z9 * num14;
						double num45;
						if (!(num41 >= 0f))
						{
							double num42 = Math.Truncate(num41);
							if ((((double)num41 != num42) ? ((double)num41 - num42) : (((double)num41 == 0.0) ? ((double)num41) : ((!((double)num41 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num43 = num42 + -1.0;
								double num44 = num42;
								num45 = (((((num44 != num44) ? 0L : ((!(num44 < 9.223372036854776E+18)) ? long.MaxValue : ((num44 > -9.223372036854776E+18) ? ((long)num44) : long.MinValue))) & 1L) != 0L) ? num43 : num42);
							}
							else
							{
								num45 = Math.Ceiling((double)num41 + -0.5);
							}
						}
						else
						{
							double num46 = Math.Truncate(num41);
							if ((((double)num41 != num46) ? ((double)num41 - num46) : (((double)num41 == 0.0) ? ((double)num41) : ((!((double)num41 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num47 = num46 + 1.0;
								double num48 = num46;
								num45 = (((((num48 != num48) ? 0L : ((!(num48 < 9.223372036854776E+18)) ? long.MaxValue : ((num48 > -9.223372036854776E+18) ? ((long)num48) : long.MinValue))) & 1L) != 0L) ? num47 : num46);
							}
							else
							{
								num45 = Math.Floor((double)num41 + 0.5);
							}
						}
						x7 = (float)num29;
						y8 = (float)num37;
						z7 = (float)num45;
					}
					if (setter != null)
					{
						setter(new Vector3
						{
							x = x7,
							y = y8,
							z = z7
						});
						return;
					}
					throw new NullReferenceException();
				}
				Vector3 vector2 = getter();
				if ((uint)num11 >= (uint)startValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)num11 >= (uint)changeValue.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float num49 = num2 + startValue[(nint)num13].y + num14 * changeValue[(nint)num13].y;
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					y8 = num49;
				}
				else
				{
					double num53;
					if (!(num49 >= 0f))
					{
						double num50 = Math.Truncate(num49);
						if ((((double)num49 != num50) ? ((double)num49 - num50) : (((double)num49 == 0.0) ? ((double)num49) : ((!((double)num49 < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num51 = num50 + -1.0;
							double num52 = num50;
							num53 = (((((num52 != num52) ? 0L : ((!(num52 < 9.223372036854776E+18)) ? long.MaxValue : ((num52 > -9.223372036854776E+18) ? ((long)num52) : long.MinValue))) & 1L) != 0L) ? num51 : num50);
						}
						else
						{
							num53 = Math.Ceiling((double)num49 + -0.5);
						}
					}
					else
					{
						double num54 = Math.Truncate(num49);
						if ((((double)num49 != num54) ? ((double)num49 - num54) : (((double)num49 == 0.0) ? ((double)num49) : ((!((double)num49 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num55 = num54 + 1.0;
							double num56 = num54;
							num53 = (((((num56 != num56) ? 0L : ((!(num56 < 9.223372036854776E+18)) ? long.MaxValue : ((num56 > -9.223372036854776E+18) ? ((long)num56) : long.MinValue))) & 1L) != 0L) ? num55 : num54);
						}
						else
						{
							num53 = Math.Floor((double)num49 + 0.5);
						}
					}
					y8 = (float)num53;
				}
				float x8 = vector2.x;
				z7 = vector2.z;
				x7 = x8;
				setter(new Vector3
				{
					x = x7,
					y = y8,
					z = z7
				});
				return;
			}
			Vector3 vector3 = getter();
			if ((uint)num11 >= (uint)startValue.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if ((uint)num11 >= (uint)changeValue.Length)
			{
				throw new IndexOutOfRangeException();
			}
			float num57 = num3 + startValue[(nint)num13].z + num14 * changeValue[(nint)num13].z;
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				z7 = num57;
			}
			else
			{
				double num61;
				if (!(num57 >= 0f))
				{
					double num58 = Math.Truncate(num57);
					if ((((double)num57 != num58) ? ((double)num57 - num58) : (((double)num57 == 0.0) ? ((double)num57) : ((!((double)num57 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num59 = num58 + -1.0;
						double num60 = num58;
						num61 = (((((num60 != num60) ? 0L : ((!(num60 < 9.223372036854776E+18)) ? long.MaxValue : ((num60 > -9.223372036854776E+18) ? ((long)num60) : long.MinValue))) & 1L) != 0L) ? num59 : num58);
					}
					else
					{
						num61 = Math.Ceiling((double)num57 + -0.5);
					}
				}
				else
				{
					double num62 = Math.Truncate(num57);
					if ((((double)num57 != num62) ? ((double)num57 - num62) : (((double)num57 == 0.0) ? ((double)num57) : ((!((double)num57 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num63 = num62 + 1.0;
						double num64 = num62;
						num61 = (((((num64 != num64) ? 0L : ((!(num64 < 9.223372036854776E+18)) ? long.MaxValue : ((num64 > -9.223372036854776E+18) ? ((long)num64) : long.MinValue))) & 1L) != 0L) ? num63 : num62);
					}
					else
					{
						num61 = Math.Floor((double)num57 + 0.5);
					}
				}
				z7 = (float)num61;
			}
			float x9 = vector3.x;
			y8 = vector3.y;
			x7 = x9;
			setter(new Vector3
			{
				x = x7,
				y = y8,
				z = z7
			});
		}
	}
}
