namespace FTLiveSimulator
{
	public interface IJudgementTimingUnit
	{
		int JudgementPriority { get; }

		NoteJudgementType JudgementType { get; }

		NoteSimulateJudgement Judgement { get; }

		int BeforeJudgeTimeMs { get; }

		int AfterJudgeTimeMs { get; }
	}
}
