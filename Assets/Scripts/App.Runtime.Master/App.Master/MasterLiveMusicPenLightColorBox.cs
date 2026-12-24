using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicPenLightColorBox : MasterDataModelBox<MasterLiveMusicPenLightColor, long>
	{
		public static MasterLiveMusicPenLightColorBox Load()
		{
			return MasterDataModelBox<MasterLiveMusicPenLightColor, long>.Load<MasterLiveMusicPenLightColorBox>("MasterLiveMusicPenLightColor");
		}
	}
}
