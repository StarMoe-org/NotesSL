using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.Network;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class SkillInput : IReadOnlySkillInput
	{
		private readonly SkillExecuteEvent[] _currentFrameExecuteLiveSkillEventArray = new SkillExecuteEvent[6];

		private int _currentFrameExecuteLiveSkillEventCount;

		private ChanceNoteLotResult[] _prevFrameLuckLotResults = Array.Empty<ChanceNoteLotResult>();

		private int _prevFrameLuckLotResultCount;

		public int TimeMs { get; private set; }

		public float Progress { get; private set; }

		public IReadOnlyMultiPlayNetworkState MultiPlayNetworkState { get; }

		public IReadOnlyGekisouFrameResult GekisouFrameResult { get; private set; }

		public int CurrentFrameAddCombo { get; private set; }

		public int MyComboCount { get; private set; }

		public int MyPlayerIndex { get; private set; }

		public bool PrevFrameGekisouRankConfirmed { get; private set; }

		public int PrevFrameConfirmedMyGekisouRank { get; private set; }

		public int PrevFrameLuckLotTimeMs { get; private set; }

		public bool IsLiveFinished { get; set; }

		public int MusicLengthMs { get; set; }

		public ReadOnlySpan<SkillExecuteEvent> GetCurrentFrameExecuteLiveSkillEventList()
		{
			SkillExecuteEvent[] currentFrameExecuteLiveSkillEventArray = _currentFrameExecuteLiveSkillEventArray;
			int currentFrameExecuteLiveSkillEventCount = _currentFrameExecuteLiveSkillEventCount;
			if (currentFrameExecuteLiveSkillEventArray != null)
			{
				if ((uint)currentFrameExecuteLiveSkillEventCount > (uint)currentFrameExecuteLiveSkillEventArray.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				return new ReadOnlySpan<SkillExecuteEvent>(currentFrameExecuteLiveSkillEventArray, 0, currentFrameExecuteLiveSkillEventCount);
			}
			if (currentFrameExecuteLiveSkillEventCount != 0)
			{
				throw new global::System.ArgumentOutOfRangeException();
				throw null;
			}
			return default;
		}

		public ReadOnlySpan<ChanceNoteLotResult> GetPrevFrameLuckLotResultList()
		{
			ChanceNoteLotResult[] prevFrameLuckLotResults = _prevFrameLuckLotResults;
			int prevFrameLuckLotResultCount = _prevFrameLuckLotResultCount;
			if (prevFrameLuckLotResults != null)
			{
				if ((uint)prevFrameLuckLotResultCount > (uint)prevFrameLuckLotResults.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				return new ReadOnlySpan<ChanceNoteLotResult>(prevFrameLuckLotResults, 0, prevFrameLuckLotResultCount);
			}
			if (prevFrameLuckLotResultCount != 0)
			{
				throw new global::System.ArgumentOutOfRangeException();
				throw null;
			}
			return default;
		}

		public SkillInput(IReadOnlyMultiPlayNetworkState multiPlayNetworkState)
		{
			MultiPlayNetworkState = multiPlayNetworkState;
		}

		public void SetInput(int musicTimeMs, float progress, int currentFrameCombo, int combo, int myPlayerIndex, ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = default(ReadOnlySpan<SkillExecuteEvent>), IReadOnlyGekisouFrameResult gekisouFrameResult = null, bool prevFrameGekisouRankConfirmed = false, int prevFrameConfirmedMyGekisouRank = -1, ReadOnlySpan<ChanceNoteLotResult> prevFrameLuckLotResults = default(ReadOnlySpan<ChanceNoteLotResult>), int prevFrameLuckLotTimeMs = 0)
		{
			TimeMs = musicTimeMs;
			SkillExecuteEvent[] currentFrameExecuteLiveSkillEventArray = _currentFrameExecuteLiveSkillEventArray;
			Progress = progress;
			CurrentFrameAddCombo = currentFrameCombo;
			MyComboCount = combo;
			MyPlayerIndex = myPlayerIndex;
			if ((_currentFrameExecuteLiveSkillEventCount = Math.Min(currentFrameExecuteLiveSkillEventList.Length, currentFrameExecuteLiveSkillEventArray.Length)) >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)currentFrameExecuteLiveSkillEventList.Length == num)
					{
						throw new IndexOutOfRangeException();
					}
					SkillExecuteEvent[] currentFrameExecuteLiveSkillEventArray2 = _currentFrameExecuteLiveSkillEventArray;
					if ((uint)num >= (uint)currentFrameExecuteLiveSkillEventArray2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					currentFrameExecuteLiveSkillEventArray2[(nint)num] = currentFrameExecuteLiveSkillEventList[(int)num];
					if (num + 1L >= _currentFrameExecuteLiveSkillEventCount)
					{
						break;
					}
					num++;
				}
			}
			GekisouFrameResult = gekisouFrameResult;
			PrevFrameConfirmedMyGekisouRank = prevFrameConfirmedMyGekisouRank;
			PrevFrameGekisouRankConfirmed = prevFrameGekisouRankConfirmed;
			_prevFrameLuckLotResultCount = prevFrameLuckLotResults.Length;
			if (prevFrameLuckLotResults.Length >= 1)
			{
				ChanceNoteLotResult[] prevFrameLuckLotResults2 = _prevFrameLuckLotResults;
				int num2 = prevFrameLuckLotResults2.Length;
				if (prevFrameLuckLotResults.Length > num2)
				{
					_prevFrameLuckLotResults = new ChanceNoteLotResult[prevFrameLuckLotResults.Length];
					prevFrameLuckLotResults2 = _prevFrameLuckLotResults;
				}
				Span<ChanceNoteLotResult> destination = prevFrameLuckLotResults2;
				((ReadOnlySpan<ChanceNoteLotResult>)prevFrameLuckLotResults).CopyTo(destination);
			}
			PrevFrameLuckLotTimeMs = prevFrameLuckLotTimeMs;
		}

		public void Clear()
		{
			GekisouFrameResult = null;
			_currentFrameExecuteLiveSkillEventCount = 0;
			CurrentFrameAddCombo = 0;
			MyComboCount = 0;
			PrevFrameGekisouRankConfirmed = false;
			PrevFrameConfirmedMyGekisouRank = -1;
			_prevFrameLuckLotResultCount = 0;
			PrevFrameLuckLotTimeMs = 0;
			IsLiveFinished = false;
		}
	}
}
