using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteSkinBox : MasterDataModelBox<MasterLiveNoteSkin, long>
	{
		public static MasterLiveNoteSkinBox Load()
		{
			return MasterDataModelBox<MasterLiveNoteSkin, long>.Load<MasterLiveNoteSkinBox>("MasterLiveNoteSkin");
		}
	}
}
