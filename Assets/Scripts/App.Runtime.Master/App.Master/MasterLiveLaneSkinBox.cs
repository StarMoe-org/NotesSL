using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveLaneSkinBox : MasterDataModelBox<MasterLiveLaneSkin, long>
	{
		public static MasterLiveLaneSkinBox Load()
		{
			return MasterDataModelBox<MasterLiveLaneSkin, long>.Load<MasterLiveLaneSkinBox>("MasterLiveLaneSkin");
		}
	}
}
