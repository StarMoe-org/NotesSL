using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Gekisou
{
	public class GekisouLiveSettings : IReadOnlyGekisouLiveSettings
	{
		public IReadOnlyList<int[]> RankingScoreBonusFactors { get; }

		public int JudgementAccuracyOnePercentMs { get; }

		public int JustTimingSkillBaseFactor { get; }

		public int CompleteDelayMilliSeconds { get; }

		public ILuckNoteConfig LuckNoteConfig { get; }

		public int LuckGaugeMax { get; }

		public int LuckGaugeMaxRush { get; }

		public int LuckScoreBonusInRushPercent { get; }

		public GekisouCallType CallSe { get; }

		public int LastNoteSlowJudgeDelayMilliSeconds { get; }

		public GekisouLiveSettings(IReadOnlyList<int[]> gekisouRankingScoreBonusFactors, int gekisouJudgementAccuracyOnePercentMs, int gekisouJustTimingSkillBaseFactor, int completeDelayMilliSeconds, ILuckNoteConfig luckNoteConfig, int luckGaugeMax, int luckGaugeMaxRush, int luckScoreBonusInRushPercent, GekisouCallType callSe, int lastNoteSlowJudgeDelayMilliSeconds)
		{
			RankingScoreBonusFactors = gekisouRankingScoreBonusFactors;
			LuckNoteConfig = luckNoteConfig;
			JudgementAccuracyOnePercentMs = gekisouJudgementAccuracyOnePercentMs;
			JustTimingSkillBaseFactor = gekisouJustTimingSkillBaseFactor;
			CompleteDelayMilliSeconds = completeDelayMilliSeconds;
			LuckGaugeMax = luckGaugeMax;
			LuckGaugeMaxRush = luckGaugeMaxRush;
			LuckScoreBonusInRushPercent = luckScoreBonusInRushPercent;
			CallSe = callSe;
			LastNoteSlowJudgeDelayMilliSeconds = lastNoteSlowJudgeDelayMilliSeconds;
		}
	}
}
