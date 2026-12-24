using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class LiveSimulateFrameResult : ILiveSimulateFrameResult
	{
		private readonly MusicScorePosition _musicScorePosition;

		private readonly SpanList _currentFrameUpdateNoteIdList;

		private readonly SpanList _currentFrameUpdateStateNoteIdList;

		private readonly SpanList _currentFrameJudgementNoteIdList;

		private readonly SpanList _currentFrameUpdateLineIdList;

		private readonly SpanList _currentFrameUpdateStateLineIdList;

		private readonly SpanList _currentFrameChangeEnableLineIdList;

		private readonly SkillExecuteEvent[] _currentFrameExecuteSkillEventArray = new SkillExecuteEvent[6];

		private int _currentFrameExecuteSkillEventCount;

		public IReadOnlyMusicScorePosition SimulatePosition => _musicScorePosition;

		public float CurrentBPM { get; set; }

		public bool IsChangeBPM { get; set; }

		public bool IsUpdatedCombo { get; internal set; }

		public int CurrentFrameAddCombo { get; internal set; }

		public bool IsAllPerfect { get; set; } = true;

		public bool IsFullCombo { get; set; } = true;

		public bool CurrentFrameResetCombo { get; private set; }

		public ReadOnlySpan<int> CurrentFrameUpdateNoteIdList => _currentFrameUpdateNoteIdList.AsSpan();

		public ReadOnlySpan<int> CurrentFrameJudgementNoteIdList => _currentFrameJudgementNoteIdList.AsSpan();

		public ReadOnlySpan<int> CurrentFrameUpdateLineIdList => _currentFrameUpdateLineIdList.AsSpan();

		public ReadOnlySpan<SkillExecuteEvent> CurrentFrameExecuteSkillEventList
		{
			get
			{
				SkillExecuteEvent[] currentFrameExecuteSkillEventArray = _currentFrameExecuteSkillEventArray;
				int currentFrameExecuteSkillEventCount = _currentFrameExecuteSkillEventCount;
				if (currentFrameExecuteSkillEventArray != null)
				{
					if ((uint)currentFrameExecuteSkillEventCount > (uint)currentFrameExecuteSkillEventArray.Length)
					{
						throw new global::System.ArgumentOutOfRangeException();
						throw null;
					}
					return new ReadOnlySpan<SkillExecuteEvent>(currentFrameExecuteSkillEventArray, 0, currentFrameExecuteSkillEventCount);
				}
				if (currentFrameExecuteSkillEventCount != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				return default;
			}
		}

		public ILiveSimulateInput LiveSimulateInput { get; private set; }

		public void SetLaneInput(ILiveSimulateInput simulateInput)
		{
			LiveSimulateInput = simulateInput;
		}

		public void SetResetCombo(bool resetCombo)
		{
			CurrentFrameAddCombo = 0;
			CurrentFrameResetCombo = resetCombo;
		}

		public void AddCurrentFrameUpdateNote(int noteId)
		{
			AddId(_currentFrameUpdateNoteIdList, noteId);
		}

		public void AddCurrentFrameUpdateStateNote(int noteId)
		{
			AddId(_currentFrameUpdateStateNoteIdList, noteId);
		}

		public void AddCurrentFrameJudgementNoteId(int noteId)
		{
			AddId(_currentFrameJudgementNoteIdList, noteId);
		}

		public void AddCurrentFrameUpdateLine(int lineId)
		{
			AddId(_currentFrameUpdateLineIdList, lineId);
		}

		public void AddCurrentFrameUpdateStateLine(int lineId)
		{
			AddId(_currentFrameUpdateStateLineIdList, lineId);
		}

		public void AddCurrentFrameChangeEnableLine(int lineId)
		{
			AddId(_currentFrameChangeEnableLineIdList, lineId);
		}

		public void AddCurrentFrameExecuteSkill(int skillIndex, int eventTimeMs)
		{
			SkillExecuteEvent[] currentFrameExecuteSkillEventArray = _currentFrameExecuteSkillEventArray;
			int currentFrameExecuteSkillEventCount = _currentFrameExecuteSkillEventCount;
			if (currentFrameExecuteSkillEventCount < currentFrameExecuteSkillEventArray.Length)
			{
				currentFrameExecuteSkillEventArray[currentFrameExecuteSkillEventCount] = new SkillExecuteEvent(skillIndex, eventTimeMs);
				_currentFrameExecuteSkillEventCount++;
			}
		}

		public void ClearFrameParameter()
		{
			_currentFrameUpdateNoteIdList.Clear();
			_currentFrameUpdateStateNoteIdList.Clear();
			_currentFrameJudgementNoteIdList.Clear();
			_currentFrameUpdateLineIdList.Clear();
			_currentFrameUpdateStateLineIdList.Clear();
			_currentFrameChangeEnableLineIdList.Clear();
			_currentFrameExecuteSkillEventCount = 0;
			IsUpdatedCombo = false;
			CurrentFrameAddCombo = 0;
			CurrentFrameResetCombo = false;
		}

		public LiveSimulateFrameResult(IReadOnlyDictionary<int, INote> noteDictionary, IReadOnlyDictionary<int, INoteLine> longNoteLineDictionary)
		{
			_musicScorePosition = new MusicScorePosition();
			LiveSimulateInput = new LiveSimulateInput(0, new DefaultLiveSimulateAutoInput());
			int count = noteDictionary.Count;
			_currentFrameUpdateNoteIdList = new SpanList(count);
			_currentFrameUpdateStateNoteIdList = new SpanList(count);
			_currentFrameJudgementNoteIdList = new SpanList(count);
			int count2 = longNoteLineDictionary.Count;
			_currentFrameUpdateLineIdList = new SpanList(count2);
			_currentFrameUpdateStateLineIdList = new SpanList(count2);
			_currentFrameChangeEnableLineIdList = new SpanList(count2);
		}

		private static void AddId(SpanList list, int id)
		{
			if (!list.Contains(id))
			{
				list.Add(id);
			}
		}
	}
}
