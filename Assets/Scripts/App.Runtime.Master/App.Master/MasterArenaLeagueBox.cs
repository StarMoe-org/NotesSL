using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterArenaLeagueBox : MasterDataModelBox<MasterArenaLeague, long>
	{
		public static MasterArenaLeagueBox Load()
		{
			return MasterDataModelBox<MasterArenaLeague, long>.Load<MasterArenaLeagueBox>("MasterArenaLeague");
		}
	}
}
