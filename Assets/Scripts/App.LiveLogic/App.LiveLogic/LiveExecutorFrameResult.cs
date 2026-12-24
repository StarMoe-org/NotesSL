using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public class LiveExecutorFrameResult : IReadOnlyLiveExecutorFrameResult, IGekisouUpdateParameter, INoteParameterGetter, ISkillConditionLiveFrameResult
	{
		private readonly IReadOnlySimulatorStatus _status;

		private readonly ILiveSimulateFrameResult _simulateFrameResult;

		private readonly IReadOnlyDictionary<int, LiveNoteParameter> _noteParameterDictionary;

		public bool IsChangeBPM => _simulateFrameResult.IsChangeBPM;

		bool IReadOnlyLiveExecutorFrameResult.IsAllPerfect => _simulateFrameResult.IsAllPerfect;

		bool IReadOnlyLiveExecutorFrameResult.IsFullCombo => _simulateFrameResult.IsFullCombo;

		public int CurrentCombo { get; set; }

		public int CurrentLife { get; set; }

		public int NoteBeforePlayingTimeMsOffset { get; set; }

		public int CurrentScore { get; set; }

		public int CurrentSoloScore { get; set; }

		public LiveScoreRank CurrentScoreRank { get; set; }

		public IReadOnlyLiveScoreCalculateResult ScoreCalculateResult { get; set; }

		public IFeverSimulateFrameResult FeverSimulateFrameResult { get; set; }

		public int AssistLevel { get; set; }

		public int AssistPoint { get; set; }

		public int PerfectContinueCount { get; set; }

		public bool FinishedAllNoteUpdate => _status.FinishedAllNoteUpdate;

		public int JudgedJudgementNoteCount { get; set; }

		public IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> JudgementTimingDictionary { get; }

		public int GetSimulateTimeMs()
		{
			return _simulateFrameResult.SimulatePosition.TimeMs;
		}

		public IReadOnlyMusicScorePosition GetSimulatePosition()
		{
			return _simulateFrameResult.SimulatePosition;
		}

		public float GetCurrentBPM()
		{
			return _simulateFrameResult.CurrentBPM;
		}

		public ILiveSimulateInput GetCurrentInput()
		{
			return _simulateFrameResult.LiveSimulateInput;
		}

		public INoteSimulateResult GetNoteState(int noteId)
		{
			return _status.NoteSimulateResultDictionary.GetValueOrDefault(noteId);
		}

		public INoteLineState GetNoteLineState(int noteLineId)
		{
			return _status.NoteLineStateDictionary.GetValueOrDefault(noteLineId);
		}

		public ReadOnlySpan<SkillExecuteEvent> GetCurrentFrameExecuteLiveSkillEventList()
		{
			return _simulateFrameResult.CurrentFrameExecuteSkillEventList;
		}

		public ReadOnlySpan<int> GetCurrentFrameUpdateNoteIdList()
		{
			return _simulateFrameResult.CurrentFrameUpdateNoteIdList;
		}

		public ReadOnlySpan<int> GetCurrentFrameUpdateLineIdList()
		{
			return _simulateFrameResult.CurrentFrameUpdateLineIdList;
		}

		public NoteSimulateJudgement GetNoteJudgement(int noteId)
		{
			return GetNoteState(noteId).JudgementResult.Judgement;
		}

		public ReadOnlySpan<int> GetCurrentFrameJudgementNoteIdList()
		{
			return _simulateFrameResult.CurrentFrameJudgementNoteIdList;
		}

		public int GetCurrentSimulateTimeMs()
		{
			return _simulateFrameResult.SimulatePosition.TimeMs;
		}

		public int GetNoteTimeMs(int noteId)
		{
			return GetNoteState(noteId).Note.MusicScorePosition.TimeMs;
		}

		public int GetCurrentCombo()
		{
			return CurrentCombo;
		}

		public bool IsUpdatedCombo()
		{
			return _simulateFrameResult.IsUpdatedCombo;
		}

		public int GetCurrentFrameAddCombo()
		{
			return _simulateFrameResult.CurrentFrameAddCombo;
		}

		public bool GetCurrentFrameResetCombo()
		{
			return _simulateFrameResult.CurrentFrameResetCombo;
		}

		public ILiveNoteParameter GetNoteParameter(int noteId)
		{
			return _noteParameterDictionary[noteId];
		}

		public LiveExecutorFrameResult(IReadOnlySimulatorStatus status, ILiveSimulateFrameResult simulateFrameResult, int initLife, IReadOnlyDictionary<int, LiveNoteParameter> noteParameterDictionary, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementTimingDictionary)
		{
			_status = status;
			_simulateFrameResult = simulateFrameResult;
			_noteParameterDictionary = noteParameterDictionary;
			JudgementTimingDictionary = judgementTimingDictionary;
			CurrentLife = initLife;
		}
	}
}
