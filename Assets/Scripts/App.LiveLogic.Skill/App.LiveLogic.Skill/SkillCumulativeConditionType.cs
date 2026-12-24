namespace App.LiveLogic.Skill
{
	public enum SkillCumulativeConditionType
	{
		None = 0,
		NoteJudgementTargetEqualsPerN = 1000,
		NoteJudgementTargetGreaterEqualsPerN = 1001,
		NoteJudgementTargetLessEqualsPerN = 1002,
		IntCurrentLifePerN = 2000,
		IntLifeLimitPerN = 2001,
		FormationMemberTargetMemberPerN = 3000,
		FormationMemberTargetMemberPerNIgnoreSelfMember = 3001,
		FormationMemberSameBandPerN = 3002,
		FormationMemberIgnoreBandPerN = 3003,
		FormationMemberBandPerN = 3004,
		FormationMemberMemberTypePerN = 3005,
		ElapsedTimePerN = 6000,
		GekisouJustCountPerN = 7000,
		GekisouComboPerN = 7001
	}
}
