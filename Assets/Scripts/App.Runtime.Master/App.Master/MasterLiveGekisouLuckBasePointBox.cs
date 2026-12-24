using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouLuckBasePointBox : MasterDataModelBox<MasterLiveGekisouLuckBasePoint, long>
	{
		public static MasterLiveGekisouLuckBasePointBox Load()
		{
			return MasterDataModelBox<MasterLiveGekisouLuckBasePoint, long>.Load<MasterLiveGekisouLuckBasePointBox>("MasterLiveGekisouLuckBasePoint");
		}
	}
}
