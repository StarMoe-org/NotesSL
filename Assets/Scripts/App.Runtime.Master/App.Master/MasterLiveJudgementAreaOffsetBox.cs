using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveJudgementAreaOffsetBox : MasterDataModelBox<MasterLiveJudgementAreaOffset, long>
	{
		public static MasterLiveJudgementAreaOffsetBox Load()
		{
			return MasterDataModelBox<MasterLiveJudgementAreaOffset, long>.Load<MasterLiveJudgementAreaOffsetBox>("MasterLiveJudgementAreaOffset");
		}
	}
}
