namespace FTLiveSimulator
{
	public interface ILiveSimulateAutoInput
	{
		bool IsAutoJudgement { get; }

		NoteSimulateJudgement Judgement { get; }

		bool IsAutoOverrideJudgementDiffTimeMs { get; }

		int AutoOverrideJudgementDiffTimeMs { get; }

		bool IsEasyFlick { get; }

		NoteSimulateJudgement MinimumJudgement { get; }
	}
}
