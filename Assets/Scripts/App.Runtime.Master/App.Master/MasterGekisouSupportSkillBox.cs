using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSupportSkillBox : MasterDataModelBox<MasterGekisouSupportSkill, long>
	{
		public static MasterGekisouSupportSkillBox Load()
		{
			return MasterDataModelBox<MasterGekisouSupportSkill, long>.Load<MasterGekisouSupportSkillBox>("MasterGekisouSupportSkill");
		}
	}
}
