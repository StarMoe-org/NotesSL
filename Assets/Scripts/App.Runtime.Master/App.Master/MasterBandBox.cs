using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterBandBox : MasterDataModelBox<MasterBand, long>
	{
		public static MasterBandBox Load()
		{
			return MasterDataModelBox<MasterBand, long>.Load<MasterBandBox>("MasterBand");
		}
	}
}
