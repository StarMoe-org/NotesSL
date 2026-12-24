namespace App.LiveBase
{
	public interface IReadOnlyLiveScoreRankTable
	{
		int GetScoreThreshold(LiveScoreRank rank);

		LiveScoreRank GetRank(int score);
	}
}
