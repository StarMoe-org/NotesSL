using System;
using System.Collections.Generic;
using System.Linq;
using App.LiveBase;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveScoreRankBox : MasterDataModelBox<MasterLiveScoreRank, long>
	{
		private Dictionary<int, List<MasterLiveScoreRank>> _sortedLiveScoreRankLevelsGroupLookup = new Dictionary<int, List<MasterLiveScoreRank>>();

		private Dictionary<int, IReadOnlyDictionary<LiveScoreRank, int>> _scoresByRankGroupLookup = new Dictionary<int, IReadOnlyDictionary<LiveScoreRank, int>>();

		public static MasterLiveScoreRankBox Load()
		{
			return MasterDataModelBox<MasterLiveScoreRank, long>.Load<MasterLiveScoreRankBox>("MasterLiveScoreRank");
		}

		protected override void OnChange()
		{
			_sortedLiveScoreRankLevelsGroupLookup.Clear();
			_scoresByRankGroupLookup.Clear();
		}

		public IEnumerable<MasterLiveScoreRank> GetByGroup(int group)
		{
			Dictionary<int, List<MasterLiveScoreRank>> sortedLiveScoreRankLevelsGroupLookup = _sortedLiveScoreRankLevelsGroupLookup;
			int group2 = group;
			List<MasterLiveScoreRank> list;
			if (sortedLiveScoreRankLevelsGroupLookup.TryGetValue(group, out var value))
			{
				list = value;
			}
			else
			{
				list = (from x in this
					where x.Group == group2
					orderby x.RequiredScore
					select x).ToList();
				_sortedLiveScoreRankLevelsGroupLookup[group2] = list;
			}
			return list;
		}
	}
}
