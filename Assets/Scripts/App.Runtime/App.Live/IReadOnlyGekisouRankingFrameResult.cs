namespace App.Live
{
	public interface IReadOnlyGekisouRankingFrameResult
	{
		bool CurrentFrameConfirm { get; }

		IReadOnlyGekisouRanking CurrentFrameConfirmGekisouRanking { get; }

		int MyPlayerRanking { get; }

		int ScoreBonusGetPoint { get; }

		int ScoreBonusPercent { get; }
	}
}
