using System;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Gekisou
{
	public interface IGekisouUpdateParameter
	{
		int CurrentScore { get; }

		ReadOnlySpan<int> GetCurrentFrameJudgementNoteIdList();

		INoteSimulateResult GetNoteState(int noteId);
	}
}
