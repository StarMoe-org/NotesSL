using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSkillBox : MasterDataModelBox<MasterGekisouSkill, long>
	{
		public static MasterGekisouSkillBox Load()
		{
			return MasterDataModelBox<MasterGekisouSkill, long>.Load<MasterGekisouSkillBox>("MasterGekisouSkill");
		}
	}
}
