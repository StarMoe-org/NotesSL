using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveJudgementParameterBox : MasterDataModelBox<MasterLiveJudgementParameter, long>
	{
		public static MasterLiveJudgementParameterBox Load()
		{
			return MasterDataModelBox<MasterLiveJudgementParameter, long>.Load<MasterLiveJudgementParameterBox>("MasterLiveJudgementParameter");
		}
	}
}
