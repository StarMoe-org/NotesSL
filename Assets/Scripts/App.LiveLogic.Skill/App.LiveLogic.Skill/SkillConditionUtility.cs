using System;

namespace App.LiveLogic.Skill
{
	public static class SkillConditionUtility
	{
		public static SkillConditionCheckerType ConvertCheckerType(SkillConditionType conditionType)
		{
			if (conditionType > SkillConditionType.NoteJudgementTargetContinueCount)
			{
				if ((uint)conditionType > 4012u)
				{
					if ((uint)conditionType > 5022u)
					{
						if ((uint)(conditionType + -7000) <= 21u && (((1 << (int)(conditionType + -7000)) & 0xFF) | (int)((((uint)(1 << (int)(conditionType + -7000)) >> 10) & 0xF) << 10) | (int)((((uint)(1 << (int)(conditionType + -7000)) >> 20) & 3) << 20)) != 0)
						{
							return SkillConditionCheckerType.Gekisou;
						}
						if (conditionType == SkillConditionType.ScoreRankUp)
						{
							return SkillConditionCheckerType.ScoreRank;
						}
					}
					else
					{
						if ((uint)(conditionType + -5020) < 3u)
						{
							return SkillConditionCheckerType.SnapMember;
						}
						if (conditionType == SkillConditionType.SnapMemberTarget)
						{
							return SkillConditionCheckerType.SnapMember;
						}
					}
				}
				else
				{
					if ((uint)(conditionType + -2005) > 4294967290u)
					{
						return SkillConditionCheckerType.Life;
					}
					if ((((uint)conditionType >> 1) & 0x7FF) << 1 == 3000)
					{
						return SkillConditionCheckerType.FormationMember;
					}
					if ((uint)(conditionType + -4000) < 13u && ((8071u >> (int)(conditionType + -4000)) & 1) != 0)
					{
						return (conditionType + -4000 == SkillConditionType.None) ? SkillConditionCheckerType.TimeMs : ((conditionType + -4000 == (SkillConditionType)1) ? SkillConditionCheckerType.Combo : ((conditionType + -4000 == (SkillConditionType)2) ? SkillConditionCheckerType.Combo : ((conditionType + -4000 == (SkillConditionType)3) ? SkillConditionCheckerType.TimeMs : ((conditionType + -4000 == (SkillConditionType)4) ? SkillConditionCheckerType.TimeMs : ((conditionType + -4000 == (SkillConditionType)5) ? SkillConditionCheckerType.TimeMs : ((conditionType + -4000 == (SkillConditionType)6) ? SkillConditionCheckerType.TimeMs : ((conditionType + -4000 == (SkillConditionType)7) ? SkillConditionCheckerType.Life : ((conditionType + -4000 == (SkillConditionType)8) ? SkillConditionCheckerType.Life : ((conditionType + -4000 == (SkillConditionType)9) ? SkillConditionCheckerType.Life : ((conditionType + -4000 == (SkillConditionType)10) ? SkillConditionCheckerType.SkillIndex : ((conditionType + -4000 == (SkillConditionType)11) ? SkillConditionCheckerType.Normal : SkillConditionCheckerType.MusicType)))))))))));
					}
				}
			}
			else if (conditionType > SkillConditionType.NoteJudgementGreaterEqualTarget)
			{
				if ((uint)(conditionType + -1020) <= 20u && (((1 << (int)(conditionType + -1020)) & 1) | (int)((((uint)(1 << (int)(conditionType + -1020)) >> 10) & 1) << 10) | (int)((((uint)(1 << (int)(conditionType + -1020)) >> 20) & 1) << 20)) != 0)
				{
					return SkillConditionCheckerType.NoteJudgement;
				}
			}
			else
			{
				switch (conditionType)
				{
				case SkillConditionType.NoteJudgementTarget:
					return SkillConditionCheckerType.NoteJudgement;
				case SkillConditionType.NoteJudgementGreaterEqualTarget:
					return SkillConditionCheckerType.NoteJudgement;
				}
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}
	}
}
