using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveComboScoreBonusBox : MasterDataModelBox<MasterLiveComboScoreBonus, long>
	{
		public static MasterLiveComboScoreBonusBox Load()
		{
			return MasterDataModelBox<MasterLiveComboScoreBonus, long>.Load<MasterLiveComboScoreBonusBox>("MasterLiveComboScoreBonus");
		}
	}
}
