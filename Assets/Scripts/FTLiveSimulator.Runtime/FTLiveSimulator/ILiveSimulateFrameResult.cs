using System;

namespace FTLiveSimulator
{
	public interface ILiveSimulateFrameResult
	{
		IReadOnlyMusicScorePosition SimulatePosition { get; }

		float CurrentBPM { get; }

		bool IsChangeBPM { get; }

		bool IsUpdatedCombo { get; }

		int CurrentFrameAddCombo { get; }

		bool IsAllPerfect { get; }

		bool IsFullCombo { get; }

		bool CurrentFrameResetCombo { get; }

		ReadOnlySpan<int> CurrentFrameUpdateNoteIdList { get; }

		ReadOnlySpan<int> CurrentFrameJudgementNoteIdList { get; }

		ReadOnlySpan<int> CurrentFrameUpdateLineIdList { get; }

		ReadOnlySpan<SkillExecuteEvent> CurrentFrameExecuteSkillEventList { get; }

		ILiveSimulateInput LiveSimulateInput { get; }
	}
}
