namespace App.LiveLogic.Skill
{
	public interface ISkillData
	{
		SkillType SkillType { get; }

		long Id { get; }

		string NameText { get; }

		string GetEffectDescriptionByLevel(int level);
	}
}
