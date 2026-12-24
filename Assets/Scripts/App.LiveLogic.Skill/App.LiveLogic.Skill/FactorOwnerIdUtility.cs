using System;

namespace App.LiveLogic.Skill
{
	public static class FactorOwnerIdUtility
	{
		public static int ConvertOwnerId(IReadOnlySkillEffectState skillEffectState)
		{
			IReadOnlySkill skill = skillEffectState.ParentSkillState.Skill;
			int memberSkillIndex = skill.MemberSkillIndex;
			SkillType type = skill.Type;
			int num = (((uint)(type + -1) <= 4u) ? ((type + -1 == SkillType.Leader) ? 1 : ((type + -1 != SkillType.Live) ? ((type + -1 == (SkillType)2) ? 2 : ((type + -1 == SkillType.Support) ? 1 : 2)) : 0)) : 0);
			int num2 = ConvertOwnerNum((SkillFactorOwnerType)num);
			return num | (memberSkillIndex * 100);
		}

		public static bool IsGekisouSkill(IReadOnlySkillEffectState skillEffectState)
		{
			return (uint)skillEffectState.ParentSkillState.Skill.Type >> 1 << 1 == 4;
		}

		private static int ConvertOwnerNum(SkillFactorOwnerType ownerType)
		{
			if ((uint)ownerType < 3u)
			{
				return (int)ownerType;
			}
			throw new ArgumentOutOfRangeException("ownerType", ownerType, null);
		}
	}
}
