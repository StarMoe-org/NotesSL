using System;
using FTLiveSimulator;

namespace App.LiveLogic.Score
{
	public static class LiveScoreUtility
	{
		public static LiveJudgementScoreType ConvertScoreType(NoteSimulateJudgement judgement)
		{
			if ((uint)(judgement + 1) < 9u)
			{
				return (judgement + 1 != NoteSimulateJudgement.Wait) ? ((judgement + 1 != NoteSimulateJudgement.Miss) ? ((judgement + 1 == NoteSimulateJudgement.Bad) ? LiveJudgementScoreType.Miss : ((judgement + 1 == NoteSimulateJudgement.Good) ? LiveJudgementScoreType.Bad : ((judgement + 1 == NoteSimulateJudgement.Great) ? LiveJudgementScoreType.Good : ((judgement + 1 == NoteSimulateJudgement.Perfect) ? LiveJudgementScoreType.Great : ((judgement + 1 != NoteSimulateJudgement.Just) ? ((LiveJudgementScoreType)(((judgement + 1 == NoteSimulateJudgement.Pass) ? 1 : 0) & 1)) : LiveJudgementScoreType.Perfect))))) : LiveJudgementScoreType.None) : LiveJudgementScoreType.None;
			}
			throw new ArgumentOutOfRangeException("judgement", judgement, null);
		}
	}
}
