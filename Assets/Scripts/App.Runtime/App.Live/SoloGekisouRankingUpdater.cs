using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.Live
{
	public class SoloGekisouRankingUpdater : IGekisouRankingUpdater
	{
		private readonly LiveStateProperty _property;

		private readonly int _myPlayerIndex;

		private readonly IReadOnlyList<int[]> _rankingScoreBonusPercents;

		public SoloGekisouRankingUpdater(LiveStateProperty property, int myPlayerIndex, IReadOnlyList<int[]> rankingScoreBonusPercents)
		{
			_property = property;
			_rankingScoreBonusPercents = rankingScoreBonusPercents;
			_myPlayerIndex = myPlayerIndex;
		}

		public int UpdateRanking(IReadOnlyGekisouFrameResult gekisouResult, GekisouRankingFrameResult frameResult)
		{
			LiveStateProperty property = _property;
			return GekisouLogic.ConfirmSoloGekisouRanking(gekisouResult, _myPlayerIndex, _rankingScoreBonusPercents, property.GekisouController, property.LiveExecutor, frameResult);
		}
	}
}
