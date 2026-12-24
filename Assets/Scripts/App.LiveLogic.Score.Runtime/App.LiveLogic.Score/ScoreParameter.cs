namespace App.LiveLogic.Score
{
	public class ScoreParameter : IReadOnlyScoreParameter
	{
		private int _finalScore = -1;

		public int CurrentScore { get; private set; }

		public int FinalScore => _finalScore;

		public void SetScore(int score)
		{
			CurrentScore = score & ~((int)((uint)score >> 31 << 31) >> 31);
		}

		public void SetFinalScore(int score)
		{
			_finalScore = score;
		}

		public ScoreParameter(int initScore)
		{
			CurrentScore = initScore;
		}
	}
}
