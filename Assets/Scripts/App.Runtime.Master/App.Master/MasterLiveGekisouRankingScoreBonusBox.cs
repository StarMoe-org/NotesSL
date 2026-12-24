using System;
using System.Collections.Generic;
using App.LiveBase;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouRankingScoreBonusBox : MasterDataModelBox<MasterLiveGekisouRankingScoreBonus, long>
	{
		private readonly Dictionary<GekisouMissionPattern, IReadOnlyList<MasterLiveGekisouRankingScoreBonus>> _bonusesByMissionPatternCache = new Dictionary<GekisouMissionPattern, IReadOnlyList<MasterLiveGekisouRankingScoreBonus>>();

		public static MasterLiveGekisouRankingScoreBonusBox Load()
		{
			return MasterDataModelBox<MasterLiveGekisouRankingScoreBonus, long>.Load<MasterLiveGekisouRankingScoreBonusBox>("MasterLiveGekisouRankingScoreBonus");
		}

		protected override void OnChange()
		{
			_bonusesByMissionPatternCache.Clear();
		}

		public IReadOnlyList<MasterLiveGekisouRankingScoreBonus> GetByMissionPattern(GekisouMissionPattern missionPattern)
		{
			Dictionary<GekisouMissionPattern, IReadOnlyList<MasterLiveGekisouRankingScoreBonus>> bonusesByMissionPatternCache = _bonusesByMissionPatternCache;
			GekisouMissionPattern missionPattern2 = missionPattern;
			object obj;
			if (bonusesByMissionPatternCache.TryGetValue(missionPattern, out var value))
			{
				obj = value;
			}
			else
			{
				List<MasterLiveGekisouRankingScoreBonus> list = (from x in this.AsValueEnumerable()
					where x.MissionPattern == missionPattern2
					select x).ToList();
				obj = ((list.Count <= 0) ? ((object)Array.Empty<MasterLiveGekisouRankingScoreBonus>()) : ((object)list));
				_bonusesByMissionPatternCache.Add(missionPattern2, (IReadOnlyList<MasterLiveGekisouRankingScoreBonus>)obj);
			}
			return (IReadOnlyList<MasterLiveGekisouRankingScoreBonus>)obj;
		}
	}
}
