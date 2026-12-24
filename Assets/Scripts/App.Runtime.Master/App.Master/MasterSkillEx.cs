using Fwk.Generic;
using Fwk.Localization;

namespace App.Master
{
	public static class MasterSkillEx
	{
		public static string GetName(this IMasterSkill masterSkill)
		{
			return SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(masterSkill.NameTextID);
		}
	}
}
