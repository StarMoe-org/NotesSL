using System;
using System.Collections.Generic;
using FTLiveSimulator;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveJudgementTimingBox : MasterDataModelBox<MasterLiveJudgementTiming, long>
	{
		private HashSet<NoteJudgementType>? _justCapableJudgementTypeCache;

		public static MasterLiveJudgementTimingBox Load()
		{
			return MasterDataModelBox<MasterLiveJudgementTiming, long>.Load<MasterLiveJudgementTimingBox>("MasterLiveJudgementTiming");
		}

		protected override void OnChange()
		{
			_justCapableJudgementTypeCache = null;
		}
	}
}
