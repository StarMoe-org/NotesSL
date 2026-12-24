using System;
using Fwk.Master;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterSoundCueSheetBox : MasterDataModelBox<MasterSoundCueSheet, long>
	{
		public static MasterSoundCueSheetBox Load()
		{
			return MasterDataModelBox<MasterSoundCueSheet, long>.Load<MasterSoundCueSheetBox>("MasterSoundCueSheet");
		}
	}
}
