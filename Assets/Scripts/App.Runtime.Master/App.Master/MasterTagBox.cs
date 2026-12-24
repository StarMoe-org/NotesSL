using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterTagBox : MasterDataModelBox<MasterTag, long>
	{
		public static MasterTagBox Load()
		{
			return MasterDataModelBox<MasterTag, long>.Load<MasterTagBox>("MasterTag");
		}
	}
}
