using System;

namespace App.LiveLogic.Skill
{
	public static class SkillCumulativeConditionUtility
	{
		public static SkillCumulativeConditionCheckerType ConvertCheckerType(SkillCumulativeConditionType conditionType)
		{
			if (conditionType > SkillCumulativeConditionType.IntLifeLimitPerN)
			{
				if ((uint)(conditionType + -3006) > 4294967289u)
				{
					return SkillCumulativeConditionCheckerType.FormationMember;
				}
				if (conditionType == SkillCumulativeConditionType.ElapsedTimePerN)
				{
					return SkillCumulativeConditionCheckerType.Time;
				}
				if ((((uint)conditionType >> 1) & 0x3FFFFFFF) << 1 == 7000)
				{
					return SkillCumulativeConditionCheckerType.Gekisou;
				}
			}
			else if (conditionType != SkillCumulativeConditionType.None)
			{
				if ((uint)(conditionType + -1003) > 4294967292u)
				{
					return SkillCumulativeConditionCheckerType.NoteJudgement;
				}
				if ((uint)conditionType >> 1 << 1 == 2000)
				{
					return SkillCumulativeConditionCheckerType.Life;
				}
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}
	}
}
