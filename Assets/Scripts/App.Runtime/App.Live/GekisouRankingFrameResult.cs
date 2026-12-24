namespace App.Live
{
	public class GekisouRankingFrameResult : IReadOnlyGekisouRankingFrameResult
	{
		public bool CurrentFrameConfirm { get; set; }

		public IReadOnlyGekisouRanking CurrentFrameConfirmGekisouRanking { get; set; }

		public int MyPlayerRanking { get; set; }

		public int ScoreBonusGetPoint { get; set; }

		public int ScoreBonusPercent { get; set; }

		public void Clear()
		{
			CurrentFrameConfirmGekisouRanking = null;
			CurrentFrameConfirm = false;
			MyPlayerRanking = 0;
			ScoreBonusGetPoint = 0;
			ScoreBonusPercent = 0;
		}
	}
}
