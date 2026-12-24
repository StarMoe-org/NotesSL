using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillTargetBox : MasterDataModelBox<MasterSkillTarget, long>
	{
		public static MasterSkillTargetBox Load()
		{
			return MasterDataModelBox<MasterSkillTarget, long>.Load<MasterSkillTargetBox>("MasterSkillTarget");
		}
	}
}
