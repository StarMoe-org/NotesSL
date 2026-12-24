using System;
using App.Local;
using App.Master;
using Fwk.Generic;
using ZLinq;

namespace App.Utility
{
	public static class ArenaLiveUtility
	{
		public static long GetBandIdFromLeagueId(long leagueId)
		{
			return SingletonBase<MasterLoader>.Instance.GetArenaLeague(leagueId).BandId;
		}

		public static long GetArenaDeckIdFromLeagueId(long leagueId)
		{
			return leagueId;
		}
	}
}
