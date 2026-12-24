using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveDialogueFixedPairBox : MasterDataModelBox<MasterLiveDialogueFixedPair, long>
	{
		public static MasterLiveDialogueFixedPairBox Load()
		{
			return MasterDataModelBox<MasterLiveDialogueFixedPair, long>.Load<MasterLiveDialogueFixedPairBox>("MasterLiveDialogueFixedPair");
		}
	}
}
