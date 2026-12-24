using FTLiveSimulator;

namespace App.Live
{
	public static class JudgementViewPriority
	{
		public static int Get(NoteSimulateJudgement judgement)
		{
			if ((uint)(judgement + -1) <= 5u)
			{
				return (judgement + -1 == NoteSimulateJudgement.Wait) ? 1 : ((judgement + -1 == NoteSimulateJudgement.Miss) ? 2 : ((judgement + -1 == NoteSimulateJudgement.Bad) ? 3 : ((judgement + -1 == NoteSimulateJudgement.Good) ? 5 : ((judgement + -1 != NoteSimulateJudgement.Great) ? 20 : 10))));
			}
			return 0;
		}
	}
}
