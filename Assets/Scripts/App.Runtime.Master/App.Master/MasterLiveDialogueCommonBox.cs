using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveDialogueCommonBox : MasterDataModelBox<MasterLiveDialogueCommon, long>
	{
		public static MasterLiveDialogueCommonBox Load()
		{
			return MasterDataModelBox<MasterLiveDialogueCommon, long>.Load<MasterLiveDialogueCommonBox>("MasterLiveDialogueCommon");
		}
	}
}
