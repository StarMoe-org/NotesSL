using System;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class SkillFrameResult : IReadOnlySkillFrameResult
	{
		private readonly IReadOnlySkillStatus _skillStatus;

		private readonly SpanList<IReadOnlySkillState> _currentFrameUpdateSkill = new SpanList<IReadOnlySkillState>(32);

		private readonly SpanList<IReadOnlySkillEffectState> _currentFrameUpdateSkillEffect = new SpanList<IReadOnlySkillEffectState>(32);

		public IReadOnlySkillInput SkillInput { get; set; }

		public int CurrentMusicTimeMillSeconds { get; set; }

		public SkillFrameResult(IReadOnlySkillStatus skillStatus)
		{
			_skillStatus = skillStatus;
		}

		public ReadOnlySpan<IReadOnlySkillState> GetCurrentFrameUpdateSkill()
		{
			return _currentFrameUpdateSkill.AsSpan();
		}

		public ReadOnlySpan<IReadOnlySkillEffectState> GetCurrentFrameUpdateSkillEffect()
		{
			return _currentFrameUpdateSkillEffect.AsSpan();
		}

		public void AddCurrentFrameUpdateSkillState(IReadOnlySkillState skillState)
		{
			_currentFrameUpdateSkill.Add(skillState);
		}

		public void AddCurrentFrameUpdateSkillEffectState(IReadOnlySkillEffectState skillEffectState)
		{
			_currentFrameUpdateSkillEffect.Add(skillEffectState);
		}

		public void Clear()
		{
			SkillInput = null;
			_currentFrameUpdateSkill.Clear();
			_currentFrameUpdateSkillEffect.Clear();
		}

		public void ClearEffectStates()
		{
			_currentFrameUpdateSkillEffect.Clear();
		}

		public void ClearSkillStates()
		{
			_currentFrameUpdateSkill.Clear();
		}
	}
}
