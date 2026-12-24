using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSkillBox : MasterDataModelBox<MasterLiveSkill, long>
	{
		public static MasterLiveSkillBox Load()
		{
			return MasterDataModelBox<MasterLiveSkill, long>.Load<MasterLiveSkillBox>("MasterLiveSkill");
		}
	}
}
