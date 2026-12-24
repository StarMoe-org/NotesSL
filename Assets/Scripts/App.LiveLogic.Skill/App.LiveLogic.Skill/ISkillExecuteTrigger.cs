namespace App.LiveLogic.Skill
{
	public interface ISkillExecuteTrigger
	{
		SkillExecuteTriggerResult Update(IReadOnlySkillInput input);
	}
}
