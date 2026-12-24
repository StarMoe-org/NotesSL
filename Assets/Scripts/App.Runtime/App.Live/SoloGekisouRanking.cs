using System;
using System.Collections.Generic;
using App.LiveBase;
using App.Network;

namespace App.Live
{
	public class SoloGekisouRanking : IReadOnlyGekisouRanking
	{
		public int GekisouIndex { get; set; }

		public GekisouMissionType GekisouMissionType { get; set; }

		public IReadOnlyList<List<int>> RankingGroupedPlayerIndexList { get; } = new List<List<int>>
		{
			new List<int> { 0 },
			new List<int> { 0 },
			new List<int> { 0 }
		};
	}
}
