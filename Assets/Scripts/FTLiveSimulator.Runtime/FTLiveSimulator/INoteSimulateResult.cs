namespace FTLiveSimulator
{
	public interface INoteSimulateResult
	{
		int NoteId { get; }

		INote Note { get; }

		NoteSimulateState State { get; }

		INoteSimulateJudgementResult JudgementResult { get; }

		float Progress { get; }

		int OffsetJudgementTimeMs { get; }

		NoteOperateType GetNoteOperateType();
	}
}
