using System;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public interface ISkillConditionLiveFrameResult
	{
		NoteSimulateJudgement GetNoteJudgement(int noteId);

		ReadOnlySpan<int> GetCurrentFrameJudgementNoteIdList();

		ReadOnlySpan<SkillExecuteEvent> GetCurrentFrameExecuteLiveSkillEventList();

		int GetCurrentSimulateTimeMs();

		int GetNoteTimeMs(int noteId);

		int GetCurrentCombo();
	}
}
