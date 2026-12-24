namespace App.LiveLogic.Skill
{
	public interface ISkillEffectUpdater
	{
		IReadOnlySkillEffectState EffectState { get; }

		int Phase { get; set; }

		void Stay();

		bool UpdateCumulativeValueOnly();

		bool Update(float deltaTime, IReadOnlySkillInput input, SkillExecuteTriggerResult triggerResult, bool finishFrame = false);
	}
}
