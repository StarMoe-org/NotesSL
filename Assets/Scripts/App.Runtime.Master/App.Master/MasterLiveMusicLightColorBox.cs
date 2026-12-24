using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicLightColorBox : MasterDataModelBox<MasterLiveMusicLightColor, long>
	{
		public static MasterLiveMusicLightColorBox Load()
		{
			return MasterDataModelBox<MasterLiveMusicLightColor, long>.Load<MasterLiveMusicLightColorBox>("MasterLiveMusicLightColor");
		}
	}
}
