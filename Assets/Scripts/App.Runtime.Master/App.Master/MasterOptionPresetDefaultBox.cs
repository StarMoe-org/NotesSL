using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionPresetDefaultBox : MasterDataModelBox<MasterOptionPresetDefault, long>
	{
		public static MasterOptionPresetDefaultBox Load()
		{
			return MasterDataModelBox<MasterOptionPresetDefault, long>.Load<MasterOptionPresetDefaultBox>("MasterOptionPresetDefault");
		}
	}
}
