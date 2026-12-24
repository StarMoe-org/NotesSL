using App.LiveLogic.Gekisou;

namespace App.Live
{
	public interface IGekisouRankingUpdater
	{
		int UpdateRanking(IReadOnlyGekisouFrameResult gekisouResult, GekisouRankingFrameResult frameResult);
	}
}
