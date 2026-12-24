namespace App.LiveLogic.Skill
{
	public interface ISkillUpdater
	{
		IReadOnlySkillState SkillState { get; }

		void BeginFrame();

		void Execute(SkillExecuteTriggerResult triggerResult, IReadOnlySkillInput input);

		IReadOnlySkillUpdaterResult Update(float deltaTime, IReadOnlySkillUpdaterInput input);
	}
}
