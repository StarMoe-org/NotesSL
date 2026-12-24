using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class ScoreRankUpChecker : ISkillConditionChecker
	{
		private readonly Func<LiveScoreRank> _scoreRankGetter;

		private LiveScoreRank _previousRank;

		private bool _initialized;

		public ScoreRankUpChecker(Func<LiveScoreRank> scoreRankGetter, IReadOnlyList<int> conditionValues)
		{
			_scoreRankGetter = scoreRankGetter;
			_previousRank = LiveScoreRank.None;
			_initialized = false;
		}

		public bool Check(out int hitCount)
		{
			Func<LiveScoreRank> scoreRankGetter = _scoreRankGetter;
			hitCount = 0;
			LiveScoreRank liveScoreRank = scoreRankGetter();
			if (_initialized)
			{
				LiveScoreRank previousRank = _previousRank;
				if (liveScoreRank > previousRank)
				{
					hitCount = liveScoreRank - previousRank;
					_previousRank = liveScoreRank;
					return true;
				}
				return false;
			}
			_previousRank = liveScoreRank;
			_initialized = true;
			return false;
		}

		public void Reset()
		{
			_previousRank = LiveScoreRank.None;
			_initialized = false;
		}
	}
}
