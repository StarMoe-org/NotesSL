using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLeaderSkillBox : MasterDataModelBox<MasterLeaderSkill, long>
	{
		public static MasterLeaderSkillBox Load()
		{
			return MasterDataModelBox<MasterLeaderSkill, long>.Load<MasterLeaderSkillBox>("MasterLeaderSkill");
		}
	}
}
