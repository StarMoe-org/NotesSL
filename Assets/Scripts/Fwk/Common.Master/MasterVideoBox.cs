using System;
using Fwk.Master;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterVideoBox : MasterDataModelBox<MasterVideo, long>
	{
		public static MasterVideoBox Load()
		{
			return MasterDataModelBox<MasterVideo, long>.Load<MasterVideoBox>("MasterVideo");
		}
	}
}
