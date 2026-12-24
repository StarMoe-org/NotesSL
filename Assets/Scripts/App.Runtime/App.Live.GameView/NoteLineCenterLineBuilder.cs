using System;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public sealed class NoteLineCenterLineBuilder
	{
		public struct LayoutContext
		{
			public IReadOnlyLiveNoteJudgementRoot JudgementRoot;

			public Func<float, float> ConvertWidth;

			public Vector3 SpawnPosition;

			public float LaneTopPositionY;

			public float LaneWidthUnit;

			public float LaneXMin;

			public float LaneXMax;

			public float WidthInset;

			public float FadeInProgressRange;
		}

		internal readonly struct SegmentContext
		{
			public readonly LiveNoteLineViewUnitParam UnitParam;

			public readonly float StartLane;

			public readonly float EndLane;

			public readonly float StartWidth;

			public readonly float EndWidth;

			public readonly float StartNoteProgress;

			public readonly float EndNoteProgress;

			public readonly float VisibleStart;

			public readonly float VisibleEnd;

			public readonly int BeginTimeMs;

			public readonly float OneSplitTime;

			public readonly int SplitCount;

			public SegmentContext(LiveNoteLineViewUnitParam unitParam, float startNoteProgress, float endNoteProgress, float visibleStart, float visibleEnd, int splitCount)
			{
				UnitParam = unitParam;
				int beginTimeMs = unitParam.BeginTimeMs;
				int endTimeMs = unitParam.EndTimeMs;
				SplitCount = splitCount;
				BeginTimeMs = beginTimeMs;
				float beginCenterLane = unitParam.BeginCenterLane;
				float endCenterLane = unitParam.EndCenterLane;
				float beginLaneWidth = unitParam.BeginLaneWidth;
				float endLaneWidth = unitParam.EndLaneWidth;
				StartNoteProgress = startNoteProgress;
				EndNoteProgress = endNoteProgress;
				VisibleStart = visibleStart;
				VisibleEnd = visibleEnd;
				StartLane = beginCenterLane;
				EndLane = endCenterLane;
				StartWidth = beginLaneWidth;
				EndWidth = endLaneWidth;
				OneSplitTime = (float)(endTimeMs - beginTimeMs) / (float)splitCount;
			}
		}

		private readonly float[] _pendingInsertShowLaneProgress = new float[5];

		private readonly bool[] _pendingInsertIsProgressOne = new bool[5];

		private readonly float[] _prevEdgeCrossingValues = new float[4];

		private readonly float[] _currentEdgeCrossingValues = new float[4];

		public static float ToWidthInset(float widthScale)
		{
			return (1f - widthScale) * 6f;
		}

		public static float ClampWidthInset(float widthInset, float minLineLaneWidth)
		{
			return (!(minLineLaneWidth * 0.5f > widthInset)) ? (minLineLaneWidth * 0.5f) : widthInset;
		}

		public int Build(in LayoutContext layout, LiveNoteLineViewUnitParam unitParam, int lodSplitCount, NoteLineMeshUnitParam[] output)
		{
			float fadeInProgressRange = layout.FadeInProgressRange;
			float beginProgress = unitParam.BeginProgress;
			float endProgress = unitParam.EndProgress;
			float num = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
			(float, float) tuple = LiveNoteLineViewUtility.CalculateSegmentVisibleRange(beginProgress, endProgress, (num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))), (endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f));
			SegmentContext segmentContext = default;
			float num6 = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
			float num7 = 0f;
			float num8 = num6;
			uint num9 = (uint)BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)BitConverter.SingleToInt32Bits(num7);
			segmentContext = new SegmentContext(unitParam, (num8 == num7) ? BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))), (endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f), tuple.Item1, tuple.Item2, lodSplitCount);
			int num16;
			if (((endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f)) < 1f)
			{
				float num11 = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
				float num12 = 0f;
				float num13 = num11;
				uint num14 = (uint)BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)BitConverter.SingleToInt32Bits(num12);
				num16 = ((!(((num13 == num12) ? BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13)))))) > 1f)) ? 1 : 0) & 1;
			}
			else
			{
				num16 = 1;
			}
			float num17;
			if ((num16 & 1) != 0)
			{
				num17 = -1f;
			}
			else
			{
				float num18 = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
				float num19 = 0f;
				float num20 = num18;
				uint num21 = (uint)BitConverter.SingleToInt32Bits(num20);
				uint num22 = (uint)BitConverter.SingleToInt32Bits(num19);
				float num23 = 1f - ((num20 == num19) ? BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num22)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num21)) : ((!(num20 > num19)) ? num19 : num20))))));
				float num24 = ((endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f));
				float num25 = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
				float num26 = 0f;
				float num27 = num25;
				uint num28 = (uint)BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)BitConverter.SingleToInt32Bits(num26);
				num17 = num23 / (num24 - ((num27 == num26) ? BitConverter.Int32BitsToSingle((int)(num28 & num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num29)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num28 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num28)) : ((!(num27 > num26)) ? num26 : num27)))))));
			}
			if ((uint)segmentContext.SplitCount >> 31 << 31 != 0)
			{
				return 0;
			}
			float item = tuple.Item1;
			long num30 = 0L;
			int num31 = 0;
			NoteLineMeshUnitParam row = default;
			float tLow = 0f;
			int num32 = 0;
			bool flag = true;
			bool flag2 = false;
			NoteLineMeshUnitParam row2 = default;
			int num33 = 0;
			float num34 = item;
			while (true)
			{
				BuildRow(in layout, (SegmentContext)segmentContext, num34, segmentContext.StartNoteProgress + (float)num33 / (float)segmentContext.SplitCount * (segmentContext.EndNoteProgress - segmentContext.StartNoteProgress), num33, ref row2);
				int num40;
				if (((endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f)) < 1f)
				{
					float num35 = ((beginProgress >= 1f) ? (fadeInProgressRange + 1f) : beginProgress);
					float num36 = 0f;
					float num37 = num35;
					uint num38 = (uint)BitConverter.SingleToInt32Bits(num37);
					uint num39 = (uint)BitConverter.SingleToInt32Bits(num36);
					num40 = ((!(((num37 == num36) ? BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? (((num39 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num39)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? (((num38 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num38)) : ((!(num37 > num36)) ? num36 : num37)))))) > 1f)) ? 1 : 0) & 1;
				}
				else
				{
					num40 = 1;
				}
				int pendingCount;
				if ((num40 & 1) != 0 || flag2)
				{
					pendingCount = 0;
				}
				else if (!((float)num33 / (float)segmentContext.SplitCount > num17))
				{
					pendingCount = 0;
				}
				else
				{
					pendingCount = 0;
					AddPendingInsert(ref pendingCount, num17, isProgressOne: true);
					flag2 = true;
				}
				float[] currentEdgeCrossingValues = _currentEdgeCrossingValues;
				int num41 = currentEdgeCrossingValues.Length;
				if (num41 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				float laneXMin = layout.LaneXMin;
				currentEdgeCrossingValues[0] = row2.Left.x - row2.CurrentViewProgress * laneXMin;
				if (num41 == 1)
				{
					throw new IndexOutOfRangeException();
				}
				float laneXMax = layout.LaneXMax;
				currentEdgeCrossingValues[1] = row2.Left.x - row2.CurrentViewProgress * laneXMax;
				float laneXMin2 = layout.LaneXMin;
				currentEdgeCrossingValues[2] = row2.Right.x - row2.CurrentViewProgress * laneXMin2;
				if (num41 == 3)
				{
					throw new IndexOutOfRangeException();
				}
				float laneXMax2 = layout.LaneXMax;
				currentEdgeCrossingValues[3] = row2.Right.x - row2.CurrentViewProgress * laneXMax2;
				if (!flag && num32 <= 3)
				{
					long num42 = 8L;
					bool flag3 = false;
					while (true)
					{
						float[] prevEdgeCrossingValues = _prevEdgeCrossingValues;
						if ((uint)(num42 + -8L) >= (uint)prevEdgeCrossingValues.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float[] currentEdgeCrossingValues2 = _currentEdgeCrossingValues;
						if ((uint)(num42 + -8L) >= (uint)currentEdgeCrossingValues2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if (!(prevEdgeCrossingValues[(nint)(num42 + -8L)] * currentEdgeCrossingValues2[(nint)(num42 + -8L)] >= 0f))
						{
							float laneXMin3 = layout.LaneXMin;
							float laneXMax3 = layout.LaneXMax;
							AddPendingInsert(ref pendingCount, FindLaneEdgeCrossing(in layout, (SegmentContext)segmentContext, tLow, (float)num33 / (float)segmentContext.SplitCount, (ulong)(num42 + -8L) > 1uL, flag3 ? laneXMax3 : laneXMin3), isProgressOne: false);
						}
						if (num42 + 1L == 12L)
						{
							break;
						}
						long num43 = num42 + 1L;
						flag3 = !flag3;
						num42 = num43;
					}
				}
				if (pendingCount >= 1)
				{
					SortPendingInserts(pendingCount);
					if (pendingCount >= 1)
					{
						long num44 = 0L;
						int num45 = 0;
						while (true)
						{
							bool[] pendingInsertIsProgressOne = _pendingInsertIsProgressOne;
							if ((uint)num44 >= (uint)pendingInsertIsProgressOne.Length)
							{
								throw new IndexOutOfRangeException();
							}
							bool flag4 = pendingInsertIsProgressOne[num45];
							if (flag4 || num32 <= 3)
							{
								float num46 = _pendingInsertShowLaneProgress[(nint)num44];
								BuildRow(currentProgress: (!flag4) ? (segmentContext.StartNoteProgress + num46 * (segmentContext.EndNoteProgress - segmentContext.StartNoteProgress)) : 1f, layout: in layout, segment: (SegmentContext)segmentContext, noteProgress: segmentContext.VisibleStart + num46 * (segmentContext.VisibleEnd - segmentContext.VisibleStart), splitIndex: num46 * (float)segmentContext.SplitCount, row: ref row);
								if ((uint)num31 >= (uint)output.Length)
								{
									throw new IndexOutOfRangeException();
								}
								output[(nint)num30] = row;
								num32 += (flag4 ? 1 : 0) ^ 1;
								num30 = (uint)(num31 + 1);
								num31++;
							}
							if (num44 + 1L >= pendingCount)
							{
								break;
							}
							num44++;
							num45++;
						}
					}
				}
				if ((uint)num31 >= (uint)output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				output[(nint)num30] = row2;
				float[] currentEdgeCrossingValues3 = _currentEdgeCrossingValues;
				float[] prevEdgeCrossingValues2 = _prevEdgeCrossingValues;
				int num47 = currentEdgeCrossingValues3.Length;
				long num48 = 0L;
				while (true)
				{
					if ((uint)num47 == num48)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num48 >= (uint)prevEdgeCrossingValues2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					prevEdgeCrossingValues2[(nint)num48] = currentEdgeCrossingValues3[(nint)num48];
					if (num48 + 1L == 4L)
					{
						break;
					}
					num48++;
				}
				if (num33 + 1 > segmentContext.SplitCount)
				{
					break;
				}
				float num49 = ((!((tuple.Item2 - tuple.Item1) / (float)segmentContext.SplitCount + num34 > tuple.Item2)) ? ((tuple.Item2 - tuple.Item1) / (float)segmentContext.SplitCount + num34) : tuple.Item2);
				int num50 = num33 + 1;
				float num51 = (float)num33 / (float)segmentContext.SplitCount;
				int num52 = num31 + 1;
				num30 = (uint)(num31 + 1);
				num31 = num52;
				tLow = num51;
				flag = false;
				num33 = num50;
				num34 = num49;
			}
			return num31 + 1;
		}

		private void BuildRow(in LayoutContext layout, in SegmentContext segment, float noteProgress, float currentProgress, float splitIndex, ref NoteLineMeshUnitParam row)
		{
			LiveNoteLineViewUnitParam unitParam = segment.UnitParam;
			(float, float) tuple = ComputeLinePoint(startLane: segment.StartLane, endLane: segment.EndLane, noteProgress: noteProgress, easeL: unitParam.EaseType, easeR: unitParam.EaseTypeR, startWidth: segment.StartWidth, endWidth: segment.EndWidth);
			float num = layout.ConvertWidth(tuple.Item2);
			Func<float, float> convertNoteViewProgressFunc = segment.UnitParam.ConvertNoteViewProgressFunc;
			float widthInset = layout.WidthInset;
			float num2 = convertNoteViewProgressFunc(currentProgress);
			IReadOnlyLiveNoteJudgementRoot judgementRoot = layout.JudgementRoot;
			int laneIndex;
			if ((float)Math.Floor(tuple.Item1) == float.PositiveInfinity)
			{
				laneIndex = int.MinValue;
			}
			else
			{
				float num3 = (float)Math.Floor(tuple.Item1);
				laneIndex = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			Vector3 noteJudgementPosition = judgementRoot.GetNoteJudgementPosition(laneIndex);
			IReadOnlyLiveNoteJudgementRoot judgementRoot2 = layout.JudgementRoot;
			int laneIndex2;
			if ((float)Math.Ceiling(tuple.Item1) == float.PositiveInfinity)
			{
				laneIndex2 = int.MinValue;
			}
			else
			{
				float num4 = (float)Math.Ceiling(tuple.Item1);
				laneIndex2 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			Vector3 noteJudgementPosition2 = judgementRoot2.GetNoteJudgementPosition(laneIndex2);
			Vector2 a = new Vector2
			{
				x = noteJudgementPosition.x,
				y = noteJudgementPosition.y
			};
			Vector2 b = new Vector2
			{
				x = noteJudgementPosition2.x,
				y = noteJudgementPosition2.y
			};
			var (num5, _) = tuple;
			int num6;
			if ((float)Math.Floor(tuple.Item1) == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float num7 = (float)Math.Floor(tuple.Item1);
				num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			Vector2 b2 = LiveCalculator.EarlyVector2Lerp(a, b, num5 - (float)num6);
			float x = layout.SpawnPosition.x;
			float y = layout.SpawnPosition.y;
			Vector2 vector = LiveCalculator.EarlyVector2Lerp(new Vector2
			{
				x = x,
				y = y
			}, b2, num2, isClamp: false);
			float laneTopPositionY = layout.LaneTopPositionY;
			float laneWidthUnit = layout.LaneWidthUnit;
			row.CurrentViewProgress = num2;
			row.CurrentProgress = currentProgress;
			Vector3 left = default;
			float x2 = vector.x;
			float num8 = num - widthInset;
			float num9 = 0f;
			float num10 = num8;
			uint num11 = (uint)BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)BitConverter.SingleToInt32Bits(num9);
			left.x = x2 - num2 * (((num10 == num9) ? BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) * laneWidthUnit) * 0.5f;
			left.y = ((!(laneTopPositionY < vector.y)) ? vector.y : laneTopPositionY);
			row.Left = left;
			row.CurrentLanePoint = tuple.Item1;
			Vector3 right = row.Right;
			right.z = 0f;
			row.Right = right;
			Vector3 right2 = row.Right;
			float x3 = vector.x;
			float num13 = num - widthInset;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)BitConverter.SingleToInt32Bits(num14);
			right2.x = x3 + num2 * (((num15 == num14) ? BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 > num14)) ? num14 : num15)))))) * laneWidthUnit) * 0.5f;
			row.Right = right2;
			Vector3 right3 = row.Right;
			right3.y = ((!(laneTopPositionY < vector.y)) ? vector.y : laneTopPositionY);
			row.Right = right3;
			int beginTimeMs = segment.BeginTimeMs;
			float num18 = (float)Math.Floor(segment.OneSplitTime * splitIndex + (float)beginTimeMs);
			int fromTimeMs;
			if (num18 == float.PositiveInfinity)
			{
				fromTimeMs = int.MinValue;
			}
			else
			{
				float num19 = num18;
				fromTimeMs = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			row.FromTimeMs = fromTimeMs;
			int beginTimeMs2 = segment.BeginTimeMs;
			float num20 = (float)Math.Floor((splitIndex + 1f) * segment.OneSplitTime + (float)beginTimeMs2);
			int toTimeMs;
			if (num20 == float.PositiveInfinity)
			{
				toTimeMs = int.MinValue;
			}
			else
			{
				float num21 = num20;
				toTimeMs = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
			}
			row.ToTimeMs = toTimeMs;
		}

		private void AddPendingInsert(ref int pendingCount, float showLaneProgress, bool isProgressOne)
		{
			int num = pendingCount;
			if (num <= 4)
			{
				float[] pendingInsertShowLaneProgress = _pendingInsertShowLaneProgress;
				bool[] pendingInsertIsProgressOne = _pendingInsertIsProgressOne;
				pendingInsertShowLaneProgress[num] = showLaneProgress;
				pendingInsertIsProgressOne[num] = isProgressOne;
				pendingCount = num + 1;
			}
		}

		private void SortPendingInserts(int pendingCount)
		{
			if (pendingCount < 2)
			{
				return;
			}
			float[] pendingInsertShowLaneProgress = _pendingInsertShowLaneProgress;
			int num = pendingInsertShowLaneProgress.Length;
			long num2 = 0L;
			int num3 = 0;
			int num4 = 1;
			long num5 = 33L;
			int num6 = 33;
			while (true)
			{
				if (num2 == (uint)((((uint)num <= 1u) ? 1 : num) + -1))
				{
					throw new IndexOutOfRangeException();
				}
				bool[] pendingInsertIsProgressOne = _pendingInsertIsProgressOne;
				if ((uint)(num2 + 1L) >= (uint)pendingInsertIsProgressOne.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float num7 = pendingInsertShowLaneProgress[(nint)(((num2 & 0x3FFFFFFFFFFFFFFFL) + 1L) & 0x3FFFFFFFFFFFFFFFL)];
				bool flag = pendingInsertIsProgressOne[(nint)(num3 + 1L)];
				int num8 = num4;
				long num9 = num5;
				int num10 = num6;
				long num12;
				while (true)
				{
					float num11 = pendingInsertShowLaneProgress[(nint)(num8 + -1L)];
					if (num11 > num7)
					{
						bool flag2 = pendingInsertIsProgressOne[(nint)(num9 + -33L)];
						pendingInsertShowLaneProgress[num8] = num11;
						pendingInsertIsProgressOne[(nint)(num9 + -32L)] = flag2;
						if (num9 + -33L >= 1L)
						{
							num8 += -1;
							num9 += -1L;
							num10 += -1;
							continue;
						}
						num12 = 0L;
						break;
					}
					num12 = (uint)(num10 + -32);
					break;
				}
				pendingInsertShowLaneProgress[(nint)num12] = num7;
				pendingInsertIsProgressOne[(nint)num12] = flag;
				if (num2 + 1L == (uint)(pendingCount + -1))
				{
					break;
				}
				num2++;
				num3++;
				num4++;
				num5++;
				num6++;
			}
		}

		private float FindLaneEdgeCrossing(in LayoutContext layout, in SegmentContext segment, float tLow, float tHigh, bool useRightEdge, float laneXBound)
		{
			NoteLineMeshUnitParam scratch = default;
			float num = EvaluateEdgeCrossingValue(in layout, in segment, ref scratch, tLow, useRightEdge, laneXBound);
			float num2 = tHigh;
			float num3 = tLow;
			int num4 = 16;
			float num7;
			float num8;
			while (true)
			{
				float num5 = (num2 + num3) * 0.5f;
				float num6 = EvaluateEdgeCrossingValue(in layout, in segment, ref scratch, num5, useRightEdge, laneXBound);
				num7 = ((num * num6 <= 0f) ? num3 : num5);
				num8 = ((num * num6 <= 0f) ? num5 : num2);
				if (num4 == 1)
				{
					break;
				}
				int num9 = num4 + -1;
				num = ((num * num6 <= 0f) ? num : num6);
				num4 = num9;
				num3 = num7;
				num2 = num8;
			}
			return (num8 + num7) * 0.5f;
		}

		private float EvaluateEdgeCrossingValue(in LayoutContext layout, in SegmentContext segment, ref NoteLineMeshUnitParam scratch, float showLaneProgress, bool useRightEdge, float laneXBound)
		{
			float visibleStart = segment.VisibleStart;
			float visibleEnd = segment.VisibleEnd;
			float startNoteProgress = segment.StartNoteProgress;
			BuildRow(in layout, in segment, visibleStart + (visibleEnd - visibleStart) * showLaneProgress, startNoteProgress + (segment.EndNoteProgress - startNoteProgress) * showLaneProgress, (float)segment.SplitCount * showLaneProgress, ref scratch);
			float currentViewProgress = scratch.CurrentViewProgress;
			float x = scratch.Right.x;
			float x2 = scratch.Left.x;
			return ((!useRightEdge) ? x2 : x) - currentViewProgress * laneXBound;
		}

		private static (float pointLane, float pointWidth) ComputeLinePoint(float noteProgress, NoteLineEaseType easeL, NoteLineEaseType easeR, float startLane, float endLane, float startWidth, float endWidth)
		{
			float num = startWidth * 0.5f;
			float num2 = num + startLane;
			float num3 = startLane - num;
			float num4 = num3 + (endLane - endWidth * 0.5f - num3) * LiveCalculator.GetNoteLineTypeEasing(noteProgress, easeL);
			float num5 = num2 + (endWidth * 0.5f + endLane - num2) * LiveCalculator.GetNoteLineTypeEasing(noteProgress, easeR);
			(float, float) tuple = default;
			return (pointLane: (num4 + num5) * 0.5f, pointWidth: num5 - num4);
		}
	}
}
