using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicBox : MasterDataModelBox<MasterLiveMusic, long>
	{
		private readonly List<long> _favoriteSongTagIDsCache = new List<long>();

		public static MasterLiveMusicBox Load()
		{
			return MasterDataModelBox<MasterLiveMusic, long>.Load<MasterLiveMusicBox>("MasterLiveMusic");
		}

		protected override void OnChange()
		{
			_favoriteSongTagIDsCache.Clear();
		}
	}
}
