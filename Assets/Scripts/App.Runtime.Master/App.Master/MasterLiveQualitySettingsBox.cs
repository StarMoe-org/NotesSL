using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveQualitySettingsBox : MasterDataModelBox<MasterLiveQualitySettings, long>
	{
		public static MasterLiveQualitySettingsBox Load()
		{
			return MasterDataModelBox<MasterLiveQualitySettings, long>.Load<MasterLiveQualitySettingsBox>("MasterLiveQualitySettings");
		}
	}
}
