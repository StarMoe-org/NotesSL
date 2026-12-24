using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public interface IReadOnlyLiveExecutorFrameResult : IGekisouUpdateParameter, INoteParameterGetter, ISkillConditionLiveFrameResult
	{
		int NoteBeforePlayingTimeMsOffset { get; }

		bool IsChangeBPM { get; }

		bool IsAllPerfect { get; }

		bool IsFullCombo { get; }

		new int CurrentScore { get; }

		int CurrentCombo { get; }

		int CurrentLife { get; }

		bool FinishedAllNoteUpdate { get; }

		int JudgedJudgementNoteCount { get; }

		new LiveScoreRank CurrentScoreRank { get; }

		new INoteSimulateResult GetNoteState(int noteId);

		new ReadOnlySpan<int> GetCurrentFrameJudgementNoteIdList();

		int GetSimulateTimeMs();

		IReadOnlyMusicScorePosition GetSimulatePosition();

		float GetCurrentBPM();

		ILiveSimulateInput GetCurrentInput();

		INoteLineState GetNoteLineState(int noteLineId);

		new ReadOnlySpan<int> GetCurrentFrameUpdateNoteIdList();

		ReadOnlySpan<int> GetCurrentFrameUpdateLineIdList();

		bool IsUpdatedCombo();

		int GetCurrentFrameAddCombo();

		bool GetCurrentFrameResetCombo();
	}
}
