using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic
{
	public class EmptyGekisouLiveSettings : IReadOnlyGekisouLiveSettings
	{
		public IReadOnlyList<int[]> RankingScoreBonusFactors { get; } = Array.Empty<int[]>();

		public int JudgementAccuracyOnePercentMs { get; } = 1;

		public int JustTimingSkillBaseFactor { get; } = 1;

		public int CompleteDelayMilliSeconds { get; } = 500;

		public ILuckNoteConfig LuckNoteConfig { get; } = new EmptyLuckNoteConfig();

		public int LuckGaugeMax { get; } = 100;

		public int LuckGaugeMaxRush { get; } = 50;

		public int LuckScoreBonusInRushPercent { get; } = 100;

		public GekisouCallType CallSe => GekisouCallType.None;

		public int LastNoteSlowJudgeDelayMilliSeconds { get; }
	}
}
