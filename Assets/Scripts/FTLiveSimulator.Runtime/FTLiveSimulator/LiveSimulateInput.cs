using System;

namespace FTLiveSimulator
{
	public class LiveSimulateInput : ILiveSimulateInput
	{
		private readonly LiveUseSimulateInputUnitPair _tempPair = new LiveUseSimulateInputUnitPair();

		public int CurrentMusicTimeMs { get; set; }

		public int CurrentFrameRealtimeSinceStartupMs { get; set; }

		public LiveSimulateInputUnit[] InputStateArray { get; }

		public LiveSimulateFlickInputUnit[] CurrentFrameFlickStateArray { get; }

		public LiveSimulateFlickInputUnit[] CurrentFrameChanceFlickStateArray { get; }

		public ILiveSimulateAutoInput AutoInput { get; private set; }

		public LiveSimulateInput(int laneCount, ILiveSimulateAutoInput autoInput)
		{
			InputStateArray = new LiveSimulateInputUnit[laneCount];
			AutoInput = autoInput;
			CurrentFrameFlickStateArray = new LiveSimulateFlickInputUnit[laneCount];
			CurrentFrameChanceFlickStateArray = new LiveSimulateFlickInputUnit[laneCount];
			if (laneCount < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				LiveSimulateInputUnit[] array = InputStateArray;
				LiveSimulateInputUnit liveSimulateInputUnit = new LiveSimulateInputUnit(num);
				object obj = liveSimulateInputUnit;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				array[(nint)num2] = liveSimulateInputUnit;
				LiveSimulateFlickInputUnit[] array2 = CurrentFrameFlickStateArray;
				LiveSimulateFlickInputUnit liveSimulateFlickInputUnit = new LiveSimulateFlickInputUnit(num);
				object obj2 = liveSimulateFlickInputUnit;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
				{
					throw new ArrayTypeMismatchException();
				}
				array2[(nint)num2] = liveSimulateFlickInputUnit;
				LiveSimulateFlickInputUnit[] array3 = CurrentFrameChanceFlickStateArray;
				LiveSimulateFlickInputUnit liveSimulateFlickInputUnit2 = new LiveSimulateFlickInputUnit(num);
				object obj3 = liveSimulateFlickInputUnit2;
				if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
				{
					throw new ArrayTypeMismatchException();
				}
				array3[(nint)num2] = liveSimulateFlickInputUnit2;
				if ((uint)laneCount == num2 + 1L)
				{
					return;
				}
				num++;
				num2++;
			}
			throw new ArrayTypeMismatchException();
		}

		public void Clear()
		{
			LiveSimulateInputUnit[] array = InputStateArray;
			CurrentFrameRealtimeSinceStartupMs = -1;
			Span<LiveSimulateInputUnit> span = array.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].Clear();
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
			Span<LiveSimulateFlickInputUnit> span2 = CurrentFrameFlickStateArray.AsSpan();
			if (span2.Length >= 1)
			{
				int num3 = span2.Length;
				int num4 = 0;
				while (true)
				{
					span2[num4].Clear();
					if (num3 == 1)
					{
						break;
					}
					num4++;
					num3 += -1;
				}
			}
			Span<LiveSimulateFlickInputUnit> span3 = CurrentFrameChanceFlickStateArray.AsSpan();
			if (span3.Length < 1)
			{
				return;
			}
			int num5 = span3.Length;
			int num6 = 0;
			while (true)
			{
				span3[num6].Clear();
				if (num5 == 1)
				{
					break;
				}
				num6++;
				num5 += -1;
			}
		}

		public int GetMusicScoreTimeMs(int inputTimeMs)
		{
			int num = CurrentMusicTimeMs;
			return inputTimeMs - CurrentFrameRealtimeSinceStartupMs + num;
		}

		public LiveUseSimulateInputUnitPair GetUseSimulateInputUnitPair(NoteOperateType operateType, NoteDirection direction, float minLane, float maxLane, float bodyMinLane, float bodyMaxLane)
		{
			_tempPair.Set(null, null);
			bool flag = NoteOperateTypeUtility.IsFlickType(operateType);
			Span<LiveSimulateInputUnit> span = InputStateArray.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				LiveSimulateInputUnit liveSimulateInputUnit = null;
				int num2 = 0;
				while (true)
				{
					LiveSimulateInputUnit liveSimulateInputUnit2 = span[num2];
					float lane = liveSimulateInputUnit2.Lane;
					if (((flag ? 1 : 0) & ((!(lane <= maxLane)) ? 1 : (((!(lane >= minLane)) ? 1 : 0) & 1))) == 1)
					{
						LiveSimulateFlickInputUnit liveSimulateFlickInputUnit = CurrentFrameFlickStateArray[liveSimulateInputUnit2.UnitIndex];
						if (liveSimulateFlickInputUnit.IsFlickedCurrentFrame)
						{
							float beginLane = liveSimulateFlickInputUnit.BeginLane;
							if (beginLane >= minLane && beginLane <= maxLane)
							{
								goto IL_01de;
							}
							goto IL_02da;
						}
					}
					if ((((!(lane <= maxLane)) ? 1 : (((!(lane >= minLane)) ? 1 : 0) & 1)) & 1) == 0)
					{
						goto IL_01de;
					}
					IL_02da:
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
					continue;
					IL_01de:
					if (liveSimulateInputUnit != null)
					{
						(LiveSimulateInputUnit, LiveSimulateFlickInputUnit) higherPriorityInputUnit = GetHigherPriorityInputUnit(operateType, NoteDirection.Normal, liveSimulateInputUnit, liveSimulateInputUnit2, bodyMinLane, bodyMaxLane);
						_tempPair.Set(higherPriorityInputUnit.Item1, higherPriorityInputUnit.Item2);
						(liveSimulateInputUnit, _) = higherPriorityInputUnit;
					}
					else
					{
						LiveSimulateFlickInputUnit[] array = CurrentFrameFlickStateArray;
						int unitIndex = liveSimulateInputUnit2.UnitIndex;
						int num3 = array.Length;
						_tempPair.Set(liveSimulateInputUnit2, array[unitIndex]);
						liveSimulateInputUnit = liveSimulateInputUnit2;
					}
					goto IL_02da;
				}
				return _tempPair;
			}
			return _tempPair;
		}

		private (LiveSimulateInputUnit, LiveSimulateFlickInputUnit) GetHigherPriorityInputUnit(NoteOperateType operateType, NoteDirection direction, LiveSimulateInputUnit mainUnit, LiveSimulateInputUnit subUnit, float bodyMinLane, float bodyMaxLane)
		{
			LiveSimulateInputUnit item;
			LiveSimulateFlickInputUnit liveSimulateFlickInputUnit;
			(LiveSimulateInputUnit, LiveSimulateFlickInputUnit) tuple;
			if (operateType > NoteOperateType.SlideConnectionTrace)
			{
				if ((uint)operateType <= 82u)
				{
					if ((operateType | (NoteOperateType)2) == NoteOperateType.HiddenSlideEnd)
					{
						item = mainUnit;
						liveSimulateFlickInputUnit = null;
						tuple = default;
						return (item, liveSimulateFlickInputUnit);
					}
					throw new ArgumentOutOfRangeException("operateType", operateType, null);
				}
				if (operateType > NoteOperateType.GuideBeginFlick)
				{
					if ((uint)(operateType + -104) >= 2u)
					{
						if (operateType == NoteOperateType.GuideEnd)
						{
							item = mainUnit;
							liveSimulateFlickInputUnit = null;
							tuple = default;
							return (item, liveSimulateFlickInputUnit);
						}
						if (operateType != NoteOperateType.Combo)
						{
							goto IL_012b;
						}
					}
					goto IL_03e2;
				}
				if (operateType == NoteOperateType.GuideBegin)
				{
					item = mainUnit;
					liveSimulateFlickInputUnit = null;
					tuple = default;
					return (item, liveSimulateFlickInputUnit);
				}
				if (operateType != NoteOperateType.GuideBeginNormal)
				{
					if (operateType != NoteOperateType.GuideBeginFlick)
					{
						goto IL_012b;
					}
					goto IL_02ad;
				}
			}
			else
			{
				if (operateType > NoteOperateType.SlideBegin)
				{
					if ((uint)(operateType + -23) <= 4294967293u)
					{
						if ((uint)(operateType + -43) > 4294967292u)
						{
							goto IL_02ad;
						}
						if ((((uint)operateType >> 2) & 0x1FFFFFFF) << 2 != 60)
						{
							throw new ArgumentOutOfRangeException("operateType", operateType, null);
						}
					}
					goto IL_03e2;
				}
				if (operateType != NoteOperateType.Normal && operateType != NoteOperateType.SlideBegin)
				{
					throw new ArgumentOutOfRangeException("operateType", operateType, null);
				}
			}
			InputState inputState = subUnit.InputState;
			if (mainUnit.InputState != InputState.PressEnter)
			{
				LiveSimulateInputUnit liveSimulateInputUnit = ((inputState == InputState.PressEnter) ? subUnit : mainUnit);
				liveSimulateFlickInputUnit = null;
				item = liveSimulateInputUnit;
			}
			else if (inputState != InputState.PressEnter)
			{
				item = mainUnit;
				liveSimulateFlickInputUnit = null;
			}
			else
			{
				float lane = mainUnit.Lane;
				float lane2 = subUnit.Lane;
				LiveSimulateInputUnit liveSimulateInputUnit2 = (((((lane <= bodyMaxLane && lane >= bodyMinLane) ? 1 : 0) & 1 & ((!(lane2 <= bodyMaxLane)) ? 1 : (((!(lane2 >= bodyMinLane)) ? 1 : 0) & 1))) == 0) ? subUnit : mainUnit);
				liveSimulateFlickInputUnit = null;
				item = liveSimulateInputUnit2;
			}
			tuple = default;
			return (item, liveSimulateFlickInputUnit);
			IL_012b:
			if ((uint)(operateType + -124) >= 4294967293u)
			{
				item = mainUnit;
				liveSimulateFlickInputUnit = null;
				tuple = default;
				return (item, liveSimulateFlickInputUnit);
			}
			throw new ArgumentOutOfRangeException("operateType", operateType, null);
			IL_03e2:
			LiveSimulateInputUnit liveSimulateInputUnit3 = ((subUnit.InputState != InputState.Press) ? mainUnit : subUnit);
			liveSimulateFlickInputUnit = null;
			item = liveSimulateInputUnit3;
			tuple = default;
			return (item, liveSimulateFlickInputUnit);
			IL_02ad:
			LiveSimulateFlickInputUnit[] array = CurrentFrameFlickStateArray;
			int unitIndex = mainUnit.UnitIndex;
			int num = array.Length;
			if ((uint)unitIndex >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			int unitIndex2 = subUnit.UnitIndex;
			if ((uint)unitIndex2 >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			liveSimulateFlickInputUnit = array[unitIndex];
			bool isFlickedCurrentFrame = liveSimulateFlickInputUnit.IsFlickedCurrentFrame;
			LiveSimulateFlickInputUnit liveSimulateFlickInputUnit2 = array[unitIndex2];
			if (isFlickedCurrentFrame)
			{
				if (liveSimulateFlickInputUnit2 == null)
				{
					throw new NullReferenceException();
				}
				item = mainUnit;
			}
			else
			{
				bool isFlickedCurrentFrame2 = liveSimulateFlickInputUnit2.IsFlickedCurrentFrame;
				LiveSimulateInputUnit liveSimulateInputUnit4 = (isFlickedCurrentFrame2 ? subUnit : mainUnit);
				liveSimulateFlickInputUnit = (isFlickedCurrentFrame2 ? liveSimulateFlickInputUnit2 : null);
				item = liveSimulateInputUnit4;
			}
			tuple = default;
			return (item, liveSimulateFlickInputUnit);
		}
	}
}
