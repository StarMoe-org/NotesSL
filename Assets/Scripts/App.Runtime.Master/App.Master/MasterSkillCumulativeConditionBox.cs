using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillCumulativeConditionBox : MasterDataModelBox<MasterSkillCumulativeCondition, long>
	{
		public static MasterSkillCumulativeConditionBox Load()
		{
			return MasterDataModelBox<MasterSkillCumulativeCondition, long>.Load<MasterSkillCumulativeConditionBox>("MasterSkillCumulativeCondition");
		}
	}
}
