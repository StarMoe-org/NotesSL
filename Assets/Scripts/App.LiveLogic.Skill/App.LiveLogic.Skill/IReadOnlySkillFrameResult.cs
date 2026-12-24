using System;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillFrameResult
	{
		IReadOnlySkillInput SkillInput { get; }

		int CurrentMusicTimeMillSeconds { get; }

		ReadOnlySpan<IReadOnlySkillState> GetCurrentFrameUpdateSkill();

		ReadOnlySpan<IReadOnlySkillEffectState> GetCurrentFrameUpdateSkillEffect();
	}
}
