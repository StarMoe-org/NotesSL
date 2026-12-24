using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public sealed class SsTickConverter
	{
		public struct BarPosition
		{
			public int Bar;

			public float BarProgress;

			public int Rhythm;

			public int RhythmicUnit;
		}

		private struct SigSegment
		{
			public int StartTick;

			public int StartBar;

			public int TicksPerMeasure;

			public int Numerator;

			public int Denominator;
		}

		private struct BpmSegment
		{
			public int StartTick;

			public int StartTimeMs;

			public float Bpm;
		}

		private readonly SigSegment[] _sigSegments;

		private readonly BpmSegment[] _bpmSegments;

		public SsTickConverter(IReadOnlyList<SsSig> sigs, IReadOnlyList<SsBpm> bpms)
		{
			_sigSegments = BuildSigSegments(sigs);
			_bpmSegments = BuildBpmSegments(bpms);
		}

		public BarPosition TickToBarPosition(int tick)
		{
			SigSegment sigSegment = FindSigSegment(tick);
			BarPosition result = default;
			int num = tick - sigSegment.StartTick;
			int num2 = sigSegment.TicksPerMeasure;
			int num3 = num;
			result.Bar = num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} + sigSegment.StartBar;
			int num4 = tick - sigSegment.StartTick;
			int num5 = tick - sigSegment.StartTick;
			int num6 = sigSegment.TicksPerMeasure;
			int num7 = num5;
			result.BarProgress = (float)(num4 - num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			} * sigSegment.TicksPerMeasure) / (float)sigSegment.TicksPerMeasure;
			int num8 = tick - sigSegment.StartTick;
			int num9 = tick - sigSegment.StartTick;
			int num10 = sigSegment.TicksPerMeasure;
			int num11 = num9;
			result.Rhythm = num8 - num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			} * sigSegment.TicksPerMeasure;
			result.RhythmicUnit = sigSegment.TicksPerMeasure;
			return result;
		}

		public int TickToTimeMs(int tick)
		{
			BpmSegment bpmSegment = FindBpmSegment(tick);
			int result;
			if (Math.Floor((double)(tick - bpmSegment.StartTick) * 60000.0 / (double)(bpmSegment.Bpm * 480f) + (double)bpmSegment.StartTimeMs) == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num = Math.Floor((double)(tick - bpmSegment.StartTick) * 60000.0 / (double)(bpmSegment.Bpm * 480f) + (double)bpmSegment.StartTimeMs);
				result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}

		public int BarHeadTick(int bar)
		{
			SigSegment[] sigSegments = _sigSegments;
			int num = sigSegments.Length;
			int startTick = sigSegments[0].StartTick;
			int num2 = sigSegments[0].StartBar;
			int ticksPerMeasure = sigSegments[0].TicksPerMeasure;
			uint num3 = (uint)num;
			while ((uint)((int)num3 + -1) >> 31 << 31 == 0)
			{
				int startBar = sigSegments[(int)num3 + -1].StartBar;
				if (startBar > bar)
				{
					num3 += uint.MaxValue;
					continue;
				}
				startTick = sigSegments[(int)num3 + -1].StartTick;
				ticksPerMeasure = sigSegments[(int)num3 + -1].TicksPerMeasure;
				num2 = startBar;
				break;
			}
			return startTick + (bar - num2) * ticksPerMeasure;
		}

		private SigSegment FindSigSegment(int tick)
		{
			SigSegment[] sigSegments = _sigSegments;
			int num = sigSegments.Length;
			int denominator = sigSegments[0].Denominator;
			int startTick = sigSegments[0].StartTick;
			int startBar = sigSegments[0].StartBar;
			int ticksPerMeasure = sigSegments[0].TicksPerMeasure;
			int numerator = sigSegments[0].Numerator;
			uint num2 = (uint)num;
			while ((uint)((int)num2 + -1) >> 31 << 31 == 0)
			{
				if (sigSegments[(int)num2 + -1].StartTick > tick)
				{
					num2 += uint.MaxValue;
					continue;
				}
				startTick = sigSegments[(int)num2 + -1].StartTick;
				startBar = sigSegments[(int)num2 + -1].StartBar;
				ticksPerMeasure = sigSegments[(int)num2 + -1].TicksPerMeasure;
				numerator = sigSegments[(int)num2 + -1].Numerator;
				denominator = sigSegments[(int)num2 + -1].Denominator;
				break;
			}
			return new SigSegment
			{
				StartTick = startTick,
				StartBar = startBar,
				TicksPerMeasure = ticksPerMeasure,
				Numerator = numerator,
				Denominator = denominator
			};
		}

		private BpmSegment FindBpmSegment(int tick)
		{
			BpmSegment[] bpmSegments = _bpmSegments;
			int num = bpmSegments.Length;
			if (num == 0)
			{
				throw new IndexOutOfRangeException();
			}
			int startTick = bpmSegments[0].StartTick;
			int startTimeMs = bpmSegments[0].StartTimeMs;
			float bpm = bpmSegments[0].Bpm;
			uint num2 = (uint)num;
			long num3;
			while (true)
			{
				if ((uint)((int)num2 + -1) >> 31 << 31 != 0)
				{
					num3 = (long)((uint)startTick | ((ulong)(uint)startTimeMs << 32));
					break;
				}
				if (bpmSegments[(int)num2 + -1].StartTick > tick)
				{
					num2 += uint.MaxValue;
					continue;
				}
				int startTick2 = bpmSegments[(int)num2 + -1].StartTick;
				int startTimeMs2 = bpmSegments[(int)num2 + -1].StartTimeMs;
				bpm = bpmSegments[(int)num2 + -1].Bpm;
				num3 = (long)((uint)startTick2 | ((ulong)(uint)startTimeMs2 << 32));
				break;
			}
			return new BpmSegment
			{
				StartTick = (int)(num3 & 0xFFFFFFFFL),
				StartTimeMs = (int)((ulong)num3 >> 32),
				Bpm = bpm
			};
		}

		private static SigSegment[] BuildSigSegments(IReadOnlyList<SsSig> sigs)
		{
			List<SsSig> list = new List<SsSig>(sigs);
			list.Sort((SsSig a, SsSig b) => ((int)a.T).CompareTo(b.T));
			List<SigSegment> list2 = new List<SigSegment>();
			if (list.Count != 0)
			{
				if (list[0].T >= 1)
				{
					list2.Add(new SigSegment
					{
						TicksPerMeasure = 1920,
						Numerator = 4,
						Denominator = 4
					});
				}
			}
			else
			{
				list2.Add(new SigSegment
				{
					TicksPerMeasure = 1920,
					Numerator = 4,
					Denominator = 4
				});
			}
			List<SsSig>.Enumerator enumerator = list.GetEnumerator();
			int num = 0;
			int num2 = 0;
			int num3 = 1920;
			try
			{
				while (enumerator.MoveNext())
				{
					SsSig current = enumerator.Current;
					SigSegment item = new SigSegment
					{
						StartTick = current.T
					};
					int startBar;
					if (current.T <= num)
					{
						startBar = num2;
					}
					else
					{
						int num4 = current.T - num;
						int num5 = num3;
						int num6 = num4;
						startBar = num5 switch
						{
							0 => 0, 
							-1 => -num6, 
							_ => num6 / num5, 
						} + num2;
					}
					item.StartBar = startBar;
					int num7 = ((current.Numerator & 0x1FFFFF) << 11) - ((current.Numerator & 0x1FFFFFF) << 7);
					int num8 = current.Denominator;
					int num9 = num7;
					item.TicksPerMeasure = num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					};
					item.Numerator = current.Numerator;
					item.Denominator = current.Denominator;
					list2.Add(item);
					int t = current.T;
					int num10;
					if (current.T <= num)
					{
						num10 = num2;
					}
					else
					{
						int num11 = current.T - num;
						int num12 = num3;
						int num13 = num11;
						num10 = num12 switch
						{
							0 => 0, 
							-1 => -num13, 
							_ => num13 / num12, 
						} + num2;
					}
					int num14 = ((current.Numerator & 0x1FFFFF) << 11) - ((current.Numerator & 0x1FFFFFF) << 7);
					int num15 = current.Denominator;
					int num16 = num14;
					num3 = num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					};
					num2 = num10;
					num = t;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return list2.ToArray();
		}

		private static BpmSegment[] BuildBpmSegments(IReadOnlyList<SsBpm> bpms)
		{
			List<SsBpm> list = new List<SsBpm>(bpms);
			list.Sort((SsBpm a, SsBpm b) => ((int)a.T).CompareTo(b.T));
			List<BpmSegment> list2 = new List<BpmSegment>(list.Count + 1);
			if (list.Count != 0)
			{
				if (list[0].T >= 1)
				{
					list2.Add(new BpmSegment
					{
						Bpm = 120f
					});
				}
			}
			else
			{
				list2.Add(new BpmSegment
				{
					Bpm = 120f
				});
			}
			List<SsBpm>.Enumerator enumerator = list.GetEnumerator();
			int num = 0;
			double num2 = 0.0;
			float num3 = 120f;
			try
			{
				while (enumerator.MoveNext())
				{
					SsBpm current = enumerator.Current;
					if (current.T > num)
					{
						num2 += (double)(current.T - num) * 60000.0 / (double)(num3 * 480f);
					}
					double num5;
					double num6;
					if (!(num2 >= 0.0))
					{
						double num4 = Math.Truncate(num2);
						if (((num2 != num4) ? (num2 - num4) : ((num2 == 0.0) ? num2 : ((!(num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							num5 = num4 + -1.0;
							goto IL_03ba;
						}
						num6 = Math.Ceiling(num2 + -0.5);
					}
					else
					{
						double num7 = Math.Truncate(num2);
						if (((num2 != num7) ? (num2 - num7) : ((num2 == 0.0) ? num2 : ((!(num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							num5 = num7 + 1.0;
							goto IL_03ba;
						}
						num6 = Math.Floor(num2 + 0.5);
					}
					goto IL_0495;
					IL_03ba:
					double num8 = Math.Truncate(num2);
					double num9 = num8;
					num6 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? num5 : num8);
					IL_0495:
					BpmSegment item = new BpmSegment
					{
						StartTick = current.T
					};
					long num10;
					if (num6 == double.PositiveInfinity)
					{
						num10 = long.MinValue;
					}
					else
					{
						double num11 = num6;
						num10 = (long)((ulong)(uint)((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0) << 32);
					}
					item.StartTimeMs = (int)((ulong)num10 >> 32);
					item.Bpm = current.Bpm;
					list2.Add(item);
					int t = current.T;
					num3 = current.Bpm;
					num = t;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return list2.ToArray();
		}
	}
}
