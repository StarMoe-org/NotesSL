using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillEffectSettingBox : MasterDataModelBox<MasterSkillEffectSetting, long>
	{
		public static MasterSkillEffectSettingBox Load()
		{
			return MasterDataModelBox<MasterSkillEffectSetting, long>.Load<MasterSkillEffectSettingBox>("MasterSkillEffectSetting");
		}
	}
}
