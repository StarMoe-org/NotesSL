using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveCharacterOptionBox : MasterDataModelBox<MasterLiveCharacterOption, long>
	{
		public static MasterLiveCharacterOptionBox Load()
		{
			return MasterDataModelBox<MasterLiveCharacterOption, long>.Load<MasterLiveCharacterOptionBox>("MasterLiveCharacterOption");
		}
	}
}
