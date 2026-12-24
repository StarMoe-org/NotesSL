using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Gekisou
{
	public interface IReadOnlyGekisouLiveSettings
	{
		IReadOnlyList<int[]> RankingScoreBonusFactors { get; }

		int JudgementAccuracyOnePercentMs { get; }

		int JustTimingSkillBaseFactor { get; }

		int CompleteDelayMilliSeconds { get; }

		ILuckNoteConfig LuckNoteConfig { get; }

		int LuckGaugeMax { get; }

		int LuckGaugeMaxRush { get; }

		int LuckScoreBonusInRushPercent { get; }

		GekisouCallType CallSe { get; }

		int LastNoteSlowJudgeDelayMilliSeconds { get; }
	}
}
