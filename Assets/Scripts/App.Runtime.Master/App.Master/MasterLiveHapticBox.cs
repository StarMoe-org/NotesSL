using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveHapticBox : MasterDataModelBox<MasterLiveHaptic, long>
	{
		public static MasterLiveHapticBox Load()
		{
			return MasterDataModelBox<MasterLiveHaptic, long>.Load<MasterLiveHapticBox>("MasterLiveHaptic");
		}
	}
}
