using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSeBox : MasterDataModelBox<MasterLiveSe, long>
	{
		public static MasterLiveSeBox Load()
		{
			return MasterDataModelBox<MasterLiveSe, long>.Load<MasterLiveSeBox>("MasterLiveSe");
		}
	}
}
