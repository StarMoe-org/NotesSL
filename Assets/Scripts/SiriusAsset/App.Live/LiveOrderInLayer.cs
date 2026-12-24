namespace App.Live
{
	public enum LiveOrderInLayer
	{
		Min = int.MinValue,
		Background = 10,
		BattleLiveMonitor = 25,
		BattleLiveAttackEffect = 26,
		LiveSkill = 30,
		LiveLaneBackground = 40,
		LiveLane = 41,
		LiveLaneCanvas = 42,
		LiveBarLine = 43,
		LiveSkillLine = 44,
		LiveNoteStart = 50,
		LiveNoteEnd = 55,
		LiveEffect = 60,
		BattleLiveDamage = 750,
		BattleLiveChanceSkillButton = 751,
		LiveVideoBackground = 752,
		BattleLiveGekisouLaneBack = 753,
		UIFront = 100,
		UILiveStartCanvas = 200,
		TestLiveSkillCharacter = 101,
		LiveDebugNoteTimingStart = 9100,
		LiveDebugNoteTimingEnd = 9101,
		Max = int.MaxValue
	}
}
