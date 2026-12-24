using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Score
{
	public class LiveScoreSettings : IReadOnlyLiveScoreSettings
	{
		public float ScoreAdjustmentFactor { get; }

		public float NoteScoreLifeOnusFactor { get; }

		public IReadOnlyDictionary<LiveJudgementScoreType, int> JudgementScoreFactorPercentDictionary { get; }

		public IReadOnlyDictionary<NoteOperateType, int> NoteFactorPercentDictionary { get; }

		public LiveScoreSettings(float scoreAdjustmentFactor, float noteScoreLifeOnusFactor, IReadOnlyDictionary<LiveJudgementScoreType, int> judgementScoreFactorPercentDictionary, IReadOnlyDictionary<NoteOperateType, int> noteFactorPercentDictionary)
		{
			ScoreAdjustmentFactor = scoreAdjustmentFactor;
			NoteScoreLifeOnusFactor = noteScoreLifeOnusFactor;
			JudgementScoreFactorPercentDictionary = judgementScoreFactorPercentDictionary;
			NoteFactorPercentDictionary = noteFactorPercentDictionary;
		}
	}
}
