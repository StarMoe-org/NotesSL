using System;
using Fwk.Master;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterSoundBox : MasterDataModelBox<MasterSound, long>
	{
		public static MasterSoundBox Load()
		{
			return MasterDataModelBox<MasterSound, long>.Load<MasterSoundBox>("MasterSound");
		}
	}
}
