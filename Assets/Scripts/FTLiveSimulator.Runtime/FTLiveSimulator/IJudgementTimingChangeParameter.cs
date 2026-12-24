namespace FTLiveSimulator
{
	public interface IJudgementTimingChangeParameter
	{
		NoteSimulateJudgement TargetJudgement { get; }

		int AddBeforeJudgeTimeMs { get; }

		int AddAfterJudgeTimeMs { get; }

		void OnJudgement(int factorId, INoteSimulateResult result);
	}
}
