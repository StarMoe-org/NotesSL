using System;
using Fwk.Master;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterTextBox : MasterDataModelBox<MasterText, string>
	{
		public static MasterTextBox Load()
		{
			return MasterDataModelBox<MasterText, string>.Load<MasterTextBox>("MasterText");
		}
	}
}
