using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Score
{
	public interface IReadOnlyLiveScoreSettings
	{
		float ScoreAdjustmentFactor { get; }

		float NoteScoreLifeOnusFactor { get; }

		IReadOnlyDictionary<LiveJudgementScoreType, int> JudgementScoreFactorPercentDictionary { get; }

		IReadOnlyDictionary<NoteOperateType, int> NoteFactorPercentDictionary { get; }
	}
}
