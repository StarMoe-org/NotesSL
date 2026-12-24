namespace App.LiveLogic.Score
{
	public interface IReadOnlyScoreParameter
	{
		int CurrentScore { get; }

		int FinalScore { get; }
	}
}
