using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportSkillBox : MasterDataModelBox<MasterSupportSkill, long>
	{
		public static MasterSupportSkillBox Load()
		{
			return MasterDataModelBox<MasterSupportSkill, long>.Load<MasterSupportSkillBox>("MasterSupportSkill");
		}
	}
}
