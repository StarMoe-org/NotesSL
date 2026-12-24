using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Gekisou
{
	public class GekisouFrameResult : IReadOnlyGekisouFrameResult, IGekisouNoteParameterGetter
	{
		private readonly SpanList _currentFrameStateUpdateRangeIndexList;

		private readonly SpanList _currentFrameParameterUpdateRangeIndexList;

		private readonly IReadOnlyList<IReadOnlyGekisouRange> _gekisouRanges;

		private readonly IReadOnlyList<IReadOnlyGekisouRangeState> _gekisouRangeStates;

		private readonly IReadOnlyDictionary<int, GekisouNoteParameter> _gekisouNoteParameters;

		private readonly LuckEventFrameResult _currentLuckEventFrameResult;

		private readonly GekisouComboEventFrameResult _currentComboEventFrameResult;

		private readonly GekisouJustCountEventFrameResult _currentJustCountEventFrameResult;

		public int SimulateTimeMs { get; set; }

		public bool IsUpdateCurrentFrame { get; private set; }

		public int CurrentPlayingGekisouRangeIndex { get; set; }

		public int CompletedGekisouCount { get; set; }

		public float CurrentLuckBonusPointFactor { get; set; }

		public float CurrentComboBonus { get; set; }

		public float CurrentJustCountBonus { get; set; }

		public ReadOnlySpan<int> CurrentFrameStateUpdateRangeIndexList => _currentFrameStateUpdateRangeIndexList.AsSpan();

		public ReadOnlySpan<int> CurrentFrameParameterUpdateRangeIndexList => _currentFrameParameterUpdateRangeIndexList.AsSpan();

		public LuckEventFrameResult LuckEvent => _currentLuckEventFrameResult;

		public GekisouComboEventFrameResult ComboEvent => _currentComboEventFrameResult;

		public GekisouJustCountEventFrameResult JustCountEvent => _currentJustCountEventFrameResult;

		public IGekisouNoteParameter GetGekisouNoteParameter(int noteId)
		{
			return _gekisouNoteParameters[noteId];
		}

		public GekisouFrameResult(IReadOnlyList<IReadOnlyGekisouRange> gekisouRanges, IReadOnlyList<IReadOnlyGekisouRangeState> gekisouRangeStates, IReadOnlyDictionary<int, GekisouNoteParameter> gekisouNoteParameters, int performanceCount)
		{
			_gekisouRanges = gekisouRanges;
			_gekisouRangeStates = gekisouRangeStates;
			_gekisouNoteParameters = gekisouNoteParameters;
			_currentFrameStateUpdateRangeIndexList = new SpanList(performanceCount);
			_currentFrameParameterUpdateRangeIndexList = new SpanList(performanceCount);
			_currentLuckEventFrameResult = new LuckEventFrameResult();
			_currentComboEventFrameResult = new GekisouComboEventFrameResult();
			_currentJustCountEventFrameResult = new GekisouJustCountEventFrameResult();
		}

		public int GetGekisouStartTimeMs(int index)
		{
			return _gekisouRanges[index].StartPosition.TimeMs;
		}

		public int GetGekisouEndTimeMs(int index)
		{
			return _gekisouRanges[index].EndPosition.TimeMs;
		}

		public IReadOnlyGekisouRangeState GetGekisouRangeState(int index)
		{
			return _gekisouRangeStates[index];
		}

		public GekisouRangeSimulateState GetGekisouSimulateState(int index)
		{
			return _gekisouRangeStates[index].SimulateState;
		}

		public GekisouMissionType GetGekisouMissionType(int index)
		{
			return _gekisouRanges[index].GekisouMissionType;
		}

		public void AddCurrentFrameStateUpdateRangeIndex(int index)
		{
			if (!_currentFrameStateUpdateRangeIndexList.Contains(index))
			{
				_currentFrameStateUpdateRangeIndexList.Add(index);
				IsUpdateCurrentFrame = true;
			}
		}

		public void AddCurrentFrameParameterUpdateRangeIndex(int index)
		{
			if (!_currentFrameParameterUpdateRangeIndexList.Contains(index))
			{
				_currentFrameParameterUpdateRangeIndexList.Add(index);
				IsUpdateCurrentFrame = true;
			}
		}

		public void Clear()
		{
			_currentFrameStateUpdateRangeIndexList.Clear();
			_currentFrameParameterUpdateRangeIndexList.Clear();
			_currentLuckEventFrameResult.Clear();
			GekisouComboEventFrameResult currentComboEventFrameResult = _currentComboEventFrameResult;
			GekisouJustCountEventFrameResult currentJustCountEventFrameResult = _currentJustCountEventFrameResult;
			currentComboEventFrameResult.Clear();
			currentJustCountEventFrameResult.Clear();
			IsUpdateCurrentFrame = false;
			CurrentPlayingGekisouRangeIndex = -1;
		}
	}
}
