using System;
using App.Utility;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterArenaLeagueRegulationBox : MasterDataModelBox<MasterArenaLeagueRegulation, long>
	{
		public static MasterArenaLeagueRegulationBox Load()
		{
			return MasterDataModelBox<MasterArenaLeagueRegulation, long>.Load<MasterArenaLeagueRegulationBox>("MasterArenaLeagueRegulation");
		}

		public MasterArenaLeagueRegulation GetLatest(long leagueId)
		{
			return (from x in this.AsValueEnumerable()
				where x.LeagueId == leagueId && x.StartAtUtc <= AppTime.UtcNow
				select x).MaxBy((MasterArenaLeagueRegulation x) => x.StartAtUtc);
		}
	}
}
