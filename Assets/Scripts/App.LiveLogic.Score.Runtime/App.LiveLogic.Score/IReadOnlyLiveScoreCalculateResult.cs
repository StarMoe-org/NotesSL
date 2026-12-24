using System.Collections.Generic;

namespace App.LiveLogic.Score
{
	public interface IReadOnlyLiveScoreCalculateResult
	{
		int CurrentScore { get; }
	}
}
