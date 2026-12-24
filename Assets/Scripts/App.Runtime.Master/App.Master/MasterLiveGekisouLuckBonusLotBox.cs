using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouLuckBonusLotBox : MasterDataModelBox<MasterLiveGekisouLuckBonusLot, long>
	{
		public static MasterLiveGekisouLuckBonusLotBox Load()
		{
			return MasterDataModelBox<MasterLiveGekisouLuckBonusLot, long>.Load<MasterLiveGekisouLuckBonusLotBox>("MasterLiveGekisouLuckBonusLot");
		}
	}
}
