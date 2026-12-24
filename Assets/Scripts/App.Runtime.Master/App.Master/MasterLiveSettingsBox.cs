using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSettingsBox : MasterDataModelBox<MasterLiveSettings, long>
	{
		public static MasterLiveSettingsBox Load()
		{
			return MasterDataModelBox<MasterLiveSettings, long>.Load<MasterLiveSettingsBox>("MasterLiveSettings");
		}
	}
}
