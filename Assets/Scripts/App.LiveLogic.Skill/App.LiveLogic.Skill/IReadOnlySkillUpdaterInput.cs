namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillUpdaterInput
	{
		IReadOnlySkillInput SkillInput { get; }

		int Phase { get; }
	}
}
