using System.Collections.Generic;
using App.LiveBase;
using App.Network;

namespace App.Live
{
	public interface IReadOnlyGekisouRanking
	{
		int GekisouIndex { get; }

		GekisouMissionType GekisouMissionType { get; }

		IReadOnlyList<List<int>> RankingGroupedPlayerIndexList { get; }
	}
}
