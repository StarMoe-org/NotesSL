using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicScoreBox : MasterDataModelBox<MasterLiveMusicScore, long>
	{
		public static MasterLiveMusicScoreBox Load()
		{
			return MasterDataModelBox<MasterLiveMusicScore, long>.Load<MasterLiveMusicScoreBox>("MasterLiveMusicScore");
		}
	}
}
