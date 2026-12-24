namespace FTLiveSimulator
{
	public interface INoteSimulateJudgementResult
	{
		INote Note { get; }

		NoteJudgementType JudgementType { get; }

		NoteSimulateJudgement OriginJudgement { get; }

		NoteSimulateJudgement Judgement { get; }

		NoteSimulateJudgementTiming Timing { get; }

		int JudgementTimeMs { get; }

		bool DirectionMissMatch { get; }

		int JudgementDiffTimeMs { get; }

		int OriginJudgementDiffTimeMs { get; }

		bool IsEasyFlickJudgement { get; }
	}
}
