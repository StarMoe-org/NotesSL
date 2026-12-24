using App.LiveLogic.Skill;

namespace App.LiveLogic
{
	public interface IMemberData : ISkillMember
	{
		MemberRarity Rarity { get; }
	}
}
