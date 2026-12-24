using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillConditionBox : MasterDataModelBox<MasterSkillCondition, long>
	{
		public static MasterSkillConditionBox Load()
		{
			return MasterDataModelBox<MasterSkillCondition, long>.Load<MasterSkillConditionBox>("MasterSkillCondition");
		}
	}
}
