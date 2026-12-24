using App.LiveLogic.Skill;

namespace App.Master
{
	public static class SkillTargetCardTypeExtensions
	{
		public static SkillTargetMemberType ToLiveLogicDefine(this CardType cardType)
		{
			return (SkillTargetMemberType)(((uint)(cardType + -1) < 5u) ? cardType : CardType.None);
		}
	}
}
