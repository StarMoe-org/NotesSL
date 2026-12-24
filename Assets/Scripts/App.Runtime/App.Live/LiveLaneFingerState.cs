using System;
using App.LiveLogic;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public sealed class LiveLaneFingerState
	{
		private static readonly int _inputFingerCountMax = 5;

		private static readonly int _invalidFingerIndex = -1;

		private readonly int _nearNoteJudgementMsThreshold = 200;

		private readonly int _laneCountMax;

		private readonly int[] _fingersLaneArray;

		private readonly bool[] _ignoreFingerArray;

		private readonly InputState[] _prevInput;

		private readonly InputState[] _laneInputScratch;

		private readonly bool[] _laneInputWrittenScratch;

		private readonly IJudgementAreaOffsetProvider _offsetProvider;

		private bool _needsInputHistoryReset = true;

		public LiveLaneFingerState(int laneCountMax, IJudgementAreaOffsetProvider offsetProvider, int nearNoteJudgementMsThreshold)
		{
			_laneCountMax = laneCountMax;
			_prevInput = new InputState[laneCountMax];
			_ignoreFingerArray = new bool[_inputFingerCountMax];
			_laneInputScratch = new InputState[laneCountMax];
			_laneInputWrittenScratch = new bool[laneCountMax];
			_fingersLaneArray = new int[_inputFingerCountMax];
			int[] fingersLaneArray = _fingersLaneArray;
			((fingersLaneArray == null) ? default(Span<int>) : new Span<int>(fingersLaneArray, 0, fingersLaneArray.Length)).Fill(_invalidFingerIndex);
			_offsetProvider = offsetProvider;
			_nearNoteJudgementMsThreshold = nearNoteJudgementMsThreshold;
		}

		public void OnUpdateJudgement(IReadOnlyLiveFrameResult liveFrameResult, IReadOnlyLiveExecutorFrameResult executorFrameResult, LaneResultState[] currentLaneResultStateArray)
		{
			int currentSimulateTimeMs = executorFrameResult.GetCurrentSimulateTimeMs();
			Span<LiveSimulateInputUnit> inputStates = executorFrameResult.GetCurrentInput().InputStateArray.AsSpan();
			UpdateInputFingerState(inputStates);
			SetInVainLane(currentLaneResultStateArray, inputStates);
			OverrideLaneFromFlick(currentLaneResultStateArray, executorFrameResult, currentSimulateTimeMs);
			OverrideLaneFromNoteLine(currentLaneResultStateArray, executorFrameResult, currentSimulateTimeMs);
			OverrideLaneFromJudgement(currentLaneResultStateArray, executorFrameResult);
			int num = currentLaneResultStateArray.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if (num2 == (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)currentLaneResultStateArray[(nint)num2] >= 2u)
				{
					int[] fingersLaneArray = _fingersLaneArray;
					int num3 = fingersLaneArray.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						long num5 = 0L;
						while (true)
						{
							if (num3 == num4)
							{
								throw new IndexOutOfRangeException();
							}
							if (num2 != (uint)fingersLaneArray[(nint)num5])
							{
								if ((num3 & ~((int)((uint)num3 >> 31 << 31) >> 31)) == num4 + 1)
								{
									break;
								}
								num5 = (uint)(num4 + 1);
								num4++;
								continue;
							}
							_ignoreFingerArray[(nint)num5] = true;
							break;
						}
					}
				}
				if (num2 + 1L == (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)))
				{
					break;
				}
				num2++;
			}
		}

		private void UpdateInputFingerState(Span<LiveSimulateInputUnit> inputStates)
		{
			if (inputStates.Length < 1)
			{
				return;
			}
			int num = inputStates.Length;
			int num2 = 0;
			while (true)
			{
				LiveSimulateInputUnit liveSimulateInputUnit = inputStates[num2];
				int fingerIndex = liveSimulateInputUnit.FingerIndex;
				if ((uint)fingerIndex >> 31 << 31 != 0 || fingerIndex == _invalidFingerIndex || fingerIndex >= _fingersLaneArray.Length)
				{
					goto IL_057a;
				}
				float lane = liveSimulateInputUnit.Lane;
				double num4;
				double num5;
				if (!(lane >= 0f))
				{
					double num3 = Math.Truncate(lane);
					if ((((double)lane != num3) ? ((double)lane - num3) : (((double)lane == 0.0) ? ((double)lane) : ((!((double)lane < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						num4 = num3 + -1.0;
						goto IL_02be;
					}
					num5 = Math.Ceiling((double)lane + -0.5);
				}
				else
				{
					double num6 = Math.Truncate(lane);
					if ((((double)lane != num6) ? ((double)lane - num6) : (((double)lane == 0.0) ? ((double)lane) : ((!((double)lane < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						num4 = num6 + 1.0;
						goto IL_02be;
					}
					num5 = Math.Floor((double)lane + 0.5);
				}
				IL_039b:
				InputState inputState = liveSimulateInputUnit.InputState;
				if (inputState != InputState.PressExit && inputState != InputState.None)
				{
					int[] fingersLaneArray = _fingersLaneArray;
					int num7 = fingersLaneArray[fingerIndex];
					int num8;
					if (num5 == double.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						double num9 = num5;
						num8 = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
					}
					if (num7 != num8)
					{
						int num10;
						if (num5 == double.PositiveInfinity)
						{
							num10 = int.MinValue;
						}
						else
						{
							double num11 = num5;
							num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
						}
						fingersLaneArray[fingerIndex] = num10;
					}
				}
				else
				{
					int[] fingersLaneArray2 = _fingersLaneArray;
					int invalidFingerIndex = _invalidFingerIndex;
					bool[] ignoreFingerArray = _ignoreFingerArray;
					fingersLaneArray2[fingerIndex] = invalidFingerIndex;
					ignoreFingerArray[fingerIndex] = false;
				}
				IL_057a:
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
				continue;
				IL_02be:
				double num12 = Math.Truncate(lane);
				double num13 = num12;
				num5 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? num4 : num12);
				goto IL_039b;
			}
		}

		private void SetInVainLane(LaneResultState[] laneResults, Span<LiveSimulateInputUnit> inputStates)
		{
			bool[] laneInputWrittenScratch = _laneInputWrittenScratch;
			Array.Clear(laneInputWrittenScratch, 0, laneInputWrittenScratch.Length);
			if (inputStates.Length >= 1)
			{
				int num = inputStates.Length;
				int num2 = 0;
				while (true)
				{
					LiveSimulateInputUnit liveSimulateInputUnit = inputStates[num2];
					int fingerIndex = liveSimulateInputUnit.FingerIndex;
					float lane;
					double num4;
					double num5;
					if ((uint)fingerIndex >> 31 << 31 == 0)
					{
						bool[] ignoreFingerArray = _ignoreFingerArray;
						if (fingerIndex < ignoreFingerArray.Length && !ignoreFingerArray[fingerIndex])
						{
							lane = liveSimulateInputUnit.Lane;
							if (!(lane >= 0f))
							{
								double num3 = Math.Truncate(lane);
								if ((((double)lane != num3) ? ((double)lane - num3) : (((double)lane == 0.0) ? ((double)lane) : ((!((double)lane < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									num4 = num3 + -1.0;
									goto IL_02ef;
								}
								num5 = Math.Ceiling((double)lane + -0.5);
							}
							else
							{
								double num6 = Math.Truncate(lane);
								if ((((double)lane != num6) ? ((double)lane - num6) : (((double)lane == 0.0) ? ((double)lane) : ((!((double)lane < 0.0)) ? 0.0 : -0.0))) == 0.5)
								{
									num4 = num6 + 1.0;
									goto IL_02ef;
								}
								num5 = Math.Floor((double)lane + 0.5);
							}
							goto IL_03cc;
						}
					}
					goto IL_080d;
					IL_03cc:
					int num7;
					if (num5 == double.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						double num8 = num5;
						num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
					}
					if ((uint)num7 >> 31 << 31 == 0)
					{
						bool[] laneInputWrittenScratch2 = _laneInputWrittenScratch;
						int num9 = laneInputWrittenScratch2.Length;
						int num10;
						if (num5 == double.PositiveInfinity)
						{
							num10 = int.MinValue;
						}
						else
						{
							double num11 = num5;
							num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
						}
						if ((num10 | 1) < num9)
						{
							int num12;
							if (num5 == double.PositiveInfinity)
							{
								num12 = int.MinValue;
							}
							else
							{
								double num13 = num5;
								num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
							}
							if (!laneInputWrittenScratch2[num12 | 1])
							{
								InputState[] laneInputScratch = _laneInputScratch;
								int num14;
								if (num5 == double.PositiveInfinity)
								{
									num14 = int.MinValue;
								}
								else
								{
									double num15 = num5;
									num14 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
								}
								laneInputWrittenScratch2[num14 | 1] = true;
								int num16 = laneInputScratch.Length;
								int num17;
								if (num5 == double.PositiveInfinity)
								{
									num17 = int.MinValue;
								}
								else
								{
									double num18 = num5;
									num17 = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
								}
								if ((uint)(num17 | 1) >= (uint)num16)
								{
									throw new IndexOutOfRangeException();
								}
								InputState inputState = liveSimulateInputUnit.InputState;
								int num19;
								if (num5 == double.PositiveInfinity)
								{
									num19 = int.MinValue;
								}
								else
								{
									double num20 = num5;
									num19 = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
								}
								laneInputScratch[num19 | 1] = inputState;
							}
						}
					}
					IL_080d:
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
					continue;
					IL_02ef:
					double num21 = Math.Truncate(lane);
					double num22 = num21;
					num5 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? num4 : num21);
					goto IL_03cc;
				}
			}
			int num23 = laneResults.Length;
			if (num23 >= 1)
			{
				long num24 = 0L;
				int num25 = 0;
				int num26 = 0;
				uint num27 = (uint)num23;
				while (true)
				{
					if (((int)num24 & 1) != 0)
					{
						bool[] laneInputWrittenScratch3 = _laneInputWrittenScratch;
						if ((uint)num24 >= (uint)laneInputWrittenScratch3.Length)
						{
							throw new IndexOutOfRangeException();
						}
						InputState inputState2 = (laneInputWrittenScratch3[num25] ? _laneInputScratch[(nint)num24] : InputState.None);
						int num29;
						LaneResultState laneResultState;
						if (!_needsInputHistoryReset)
						{
							InputState[] prevInput = _prevInput;
							int num28 = prevInput.Length;
							if ((uint)((int)num24 + -1) >= (uint)num28)
							{
								throw new IndexOutOfRangeException();
							}
							if ((uint)num24 >= (uint)num28)
							{
								throw new IndexOutOfRangeException();
							}
							bool flag = IsInputStart(prevInput[(nint)(num24 + -1L)], prevInput[(nint)num24], inputState2);
							num29 = laneResults.Length;
							if (flag)
							{
								if ((uint)((int)num24 + -1) >= (uint)num29)
								{
									throw new IndexOutOfRangeException();
								}
								laneResults[(nint)(num24 + -1L)] = LaneResultState.InVain;
								if ((ulong)num24 < (ulong)(uint)num29)
								{
									laneResultState = LaneResultState.InVain;
									goto IL_0b5c;
								}
								throw new IndexOutOfRangeException();
							}
							num27 = (uint)num29;
						}
						if ((uint)(num26 + -1) >= num27)
						{
							throw new IndexOutOfRangeException();
						}
						laneResults[(nint)(((num24 & 0x3FFFFFFFFFFFFFFFL) + 4611686018427387903L) & 0x3FFFFFFFFFFFFFFFL)] = LaneResultState.None;
						if ((uint)num24 >= num27)
						{
							throw new IndexOutOfRangeException();
						}
						laneResultState = LaneResultState.None;
						num29 = (int)num27;
						IL_0b5c:
						InputState[] prevInput2 = _prevInput;
						laneResults[(nint)num24] = laneResultState;
						if ((uint)((int)num24 + -1) >= (uint)prevInput2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						prevInput2[(nint)(num24 + -1L)] = inputState2;
						prevInput2[(nint)num24] = inputState2;
						num27 = (uint)num29;
					}
					if (num24 + 1L >= (int)num27)
					{
						break;
					}
					num24++;
					num25++;
					num26++;
				}
				_needsInputHistoryReset = false;
			}
			else
			{
				_needsInputHistoryReset = false;
			}
		}

		private void OverrideLaneFromNoteLine(LaneResultState[] laneResults, IReadOnlyLiveExecutorFrameResult executorFrameResult, int timeMs)
		{
			ReadOnlySpan<int> currentFrameUpdateLineIdList = executorFrameResult.GetCurrentFrameUpdateLineIdList();
			if (currentFrameUpdateLineIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				INoteLineState noteLineState = executorFrameResult.GetNoteLineState(currentFrameUpdateLineIdList[(int)num]);
				if (noteLineState != null)
				{
					INoteLine line = noteLineState.Line;
					if (noteLineState.IsPressed(timeMs))
					{
						Vector2 judgementAreaOffset = _offsetProvider.GetJudgementAreaOffset(JudgementAreaOffsetType.Slide, (float)line.LaneStart - (float)line.LaneEnd);
						int laneStart = line.LaneStart;
						int laneEnd = line.LaneEnd;
						int laneCountMax = _laneCountMax;
						int num2;
						if ((float)Math.Floor((float)laneStart - judgementAreaOffset.x) == float.PositiveInfinity)
						{
							num2 = 0;
						}
						else
						{
							float num3 = (float)Math.Floor((float)laneStart - judgementAreaOffset.x);
							uint num4 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? 2147483647u : ((num3 > -2.1474836E+09f) ? ((uint)(int)num3) : 2147483648u)) : 0u);
							float num5 = (float)Math.Floor((float)laneStart - judgementAreaOffset.x);
							num2 = (int)num4 & ~((int)((uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) >> 31 << 31) >> 31);
						}
						int num6;
						if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd) == float.PositiveInfinity)
						{
							num6 = int.MinValue;
						}
						else
						{
							float num7 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd);
							num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
						}
						int num8;
						if (num6 < laneCountMax)
						{
							if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd) == float.PositiveInfinity)
							{
								num8 = int.MinValue;
							}
							else
							{
								float num9 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd);
								num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
							}
						}
						else
						{
							num8 = laneCountMax;
						}
						if (num2 < num8)
						{
							int num10;
							if ((float)Math.Floor((float)laneStart - judgementAreaOffset.x) == float.PositiveInfinity)
							{
								num10 = 0;
							}
							else
							{
								float num11 = (float)Math.Floor((float)laneStart - judgementAreaOffset.x);
								uint num12 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? 2147483647u : ((num11 > -2.1474836E+09f) ? ((uint)(int)num11) : 2147483648u)) : 0u);
								float num13 = (float)Math.Floor((float)laneStart - judgementAreaOffset.x);
								num10 = (int)num12 & ~((int)((uint)((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) >> 31 << 31) >> 31);
							}
							long num14 = (uint)num10;
							while (true)
							{
								laneResults[(nint)num14] = Max(laneResults[(nint)num14], LaneResultState.Long);
								int num15;
								if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd) == float.PositiveInfinity)
								{
									num15 = int.MinValue;
								}
								else
								{
									float num16 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd);
									num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
								}
								int num17;
								if (num15 < laneCountMax)
								{
									if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd) == float.PositiveInfinity)
									{
										num17 = int.MinValue;
									}
									else
									{
										float num18 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEnd);
										num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
									}
								}
								else
								{
									num17 = laneCountMax;
								}
								if (num17 == num14 + 1L)
								{
									break;
								}
								num14++;
							}
						}
						(int, int) tuple = GetInVainClearRange(line.LaneStart, line.LaneEnd, judgementAreaOffset.x, _laneCountMax);
						ClearInVainInLanePair(laneResults, tuple.Item1, tuple.Item2, _laneCountMax);
					}
				}
				if (num + 1L == (uint)currentFrameUpdateLineIdList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void OverrideLaneFromFlick(LaneResultState[] laneResults, IReadOnlyLiveExecutorFrameResult executorFrameResult, int timeMs)
		{
			ReadOnlySpan<int> currentFrameUpdateNoteIdList = executorFrameResult.GetCurrentFrameUpdateNoteIdList();
			if (currentFrameUpdateNoteIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				INoteSimulateResult noteState = executorFrameResult.GetNoteState(currentFrameUpdateNoteIdList[(int)num]);
				if (noteState != null)
				{
					INote note = noteState.Note;
					if (IsFlickOperateType(note.NoteOperateType))
					{
						int timeMs2 = note.MusicScorePosition.TimeMs;
						int nearNoteJudgementMsThreshold = _nearNoteJudgementMsThreshold;
						if (((timeMs2 - timeMs < 0) ? (-(timeMs2 - timeMs)) : (timeMs2 - timeMs)) <= nearNoteJudgementMsThreshold)
						{
							Vector2 judgementAreaOffset = _offsetProvider.GetJudgementAreaOffset(JudgementAreaOffsetType.Flick, note.Width);
							(int, int) tuple = GetInVainClearRange(note.LaneStartIndex, note.LaneEndIndex, judgementAreaOffset.x, _laneCountMax);
							ClearInVainInLanePair(laneResults, tuple.Item1, tuple.Item2, _laneCountMax);
						}
					}
				}
				if (num + 1L == (uint)currentFrameUpdateNoteIdList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void OverrideLaneFromJudgement(LaneResultState[] laneResults, IReadOnlyLiveExecutorFrameResult executorFrameResult)
		{
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = executorFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				INoteSimulateResult noteState = executorFrameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num]);
				if (noteState != null)
				{
					INote note = noteState.Note;
					LaneResultState laneResultState = LaneResultStateUtility.GetLaneResultState(note.NoteOperateType, noteState.JudgementResult.Judgement);
					Vector2 judgementAreaOffset = _offsetProvider.GetJudgementAreaOffset(note.JudgementAreaOffsetType, note.Width);
					float laneStartFloat = note.LaneStartFloat;
					int laneEndIndex = note.LaneEndIndex;
					int laneCountMax = _laneCountMax;
					int num2;
					if ((float)Math.Floor(laneStartFloat - judgementAreaOffset.x) == float.PositiveInfinity)
					{
						num2 = 0;
					}
					else
					{
						float num3 = (float)Math.Floor(laneStartFloat - judgementAreaOffset.x);
						uint num4 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? 2147483647u : ((num3 > -2.1474836E+09f) ? ((uint)(int)num3) : 2147483648u)) : 0u);
						float num5 = (float)Math.Floor(laneStartFloat - judgementAreaOffset.x);
						num2 = (int)num4 & ~((int)((uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) >> 31 << 31) >> 31);
					}
					int num6;
					if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex) == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float num7 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex);
						num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					int num8;
					if (num6 < laneCountMax)
					{
						if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex) == float.PositiveInfinity)
						{
							num8 = int.MinValue;
						}
						else
						{
							float num9 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex);
							num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
						}
					}
					else
					{
						num8 = laneCountMax;
					}
					if (num2 < num8)
					{
						int num10;
						if ((float)Math.Floor(laneStartFloat - judgementAreaOffset.x) == float.PositiveInfinity)
						{
							num10 = 0;
						}
						else
						{
							float num11 = (float)Math.Floor(laneStartFloat - judgementAreaOffset.x);
							uint num12 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? 2147483647u : ((num11 > -2.1474836E+09f) ? ((uint)(int)num11) : 2147483648u)) : 0u);
							float num13 = (float)Math.Floor(laneStartFloat - judgementAreaOffset.x);
							num10 = (int)num12 & ~((int)((uint)((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) >> 31 << 31) >> 31);
						}
						long num14 = (uint)num10;
						while (true)
						{
							laneResults[(nint)num14] = Max(laneResults[(nint)num14], laneResultState);
							int num15;
							if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex) == float.PositiveInfinity)
							{
								num15 = int.MinValue;
							}
							else
							{
								float num16 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex);
								num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
							}
							int num17;
							if (num15 < laneCountMax)
							{
								if ((float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex) == float.PositiveInfinity)
								{
									num17 = int.MinValue;
								}
								else
								{
									float num18 = (float)Math.Ceiling(judgementAreaOffset.x + (float)laneEndIndex);
									num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
								}
							}
							else
							{
								num17 = laneCountMax;
							}
							if (num17 == num14 + 1L)
							{
								break;
							}
							num14++;
						}
					}
				}
				if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				num++;
			}
		}

		internal static bool IsFlickOperateType(NoteOperateType noteOperateType)
		{
			return (uint)(noteOperateType + -40) < 3u;
		}

		internal static (int from, int to) GetInVainClearRange(int laneStartIndex, int laneEndIndex, float xOffset, int laneCountMax)
		{
			float num = (float)Math.Ceiling((float)laneEndIndex + xOffset);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = -2147483647;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) + 1;
			}
			int num4 = num2;
			(int, int) result = default;
			int item;
			if ((float)Math.Floor((float)laneStartIndex - xOffset) == float.PositiveInfinity)
			{
				item = 0;
			}
			else
			{
				float num5 = (float)Math.Floor((float)laneStartIndex - xOffset);
				uint num6 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? 2147483647u : ((num5 > -2.1474836E+09f) ? ((uint)(int)num5) : 2147483648u)) : 0u);
				float num7 = (float)Math.Floor((float)laneStartIndex - xOffset);
				item = (int)num6 & ~((int)((uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) >> 31 << 31) >> 31);
			}
			result = (item, (num4 >= laneCountMax) ? laneCountMax : num4);
			return result;
		}

		private static (int from, int to) AlignToLanePair(int from, int to, int laneCountMax)
		{
			int num = (int)((uint)(to + 1) >> 1 << 1);
			(int, int) result = default;
			result = ((int)((((uint)from >> 1) & (~((uint)((int)((uint)from >> 31 << 31) >> 31) >> 1) & 0x7FFFFFFF) & 0x7FFFFFFF) << 1), (num >= laneCountMax) ? laneCountMax : num);
			return result;
		}

		internal static void ClearInVainInLanePair(LaneResultState[] laneResults, int from, int to, int laneCountMax)
		{
			(int, int) tuple = AlignToLanePair(from, to, laneCountMax);
			if (tuple.Item1 >= tuple.Item2)
			{
				return;
			}
			int num = laneResults.Length;
			(int, int) tuple2 = tuple;
			long num2 = (long)tuple.Item2 - (long)tuple.Item1;
			long num3 = 0L;
			(int, int) tuple3 = tuple2;
			while (true)
			{
				if ((uint)tuple3.Item1 >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				if (laneResults[(nint)(tuple.Item1 + num3)] == LaneResultState.InVain)
				{
					laneResults[(nint)(tuple.Item1 + num3)] = LaneResultState.None;
				}
				if (num2 == 1L)
				{
					break;
				}
				(int, int) tuple4 = new global::System.ValueTuple<int, int>
				{
					Item1 = tuple3.Item1 + 1
				};
				long num4 = num3 + 1L;
				num2 += -1L;
				num3 = num4;
				tuple3 = tuple4;
			}
		}

		private LaneResultState Max(LaneResultState a, LaneResultState b)
		{
			return (LaneResultState)Math.Max((int)a, (int)b);
		}

		private bool IsInputStart(InputState prevInput1, InputState prevInput2, InputState currentInput)
		{
			return ((((prevInput2 | prevInput1) == InputState.None) ? ((((uint)(currentInput + -1) < 2u) ? 1 : 0) & 1) : 0) & 0xFF) != 0;
		}
	}
}
