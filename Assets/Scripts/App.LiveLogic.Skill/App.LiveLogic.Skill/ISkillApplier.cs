using System;

namespace App.LiveLogic.Skill
{
	public interface ISkillApplier : IDisposable
	{
		void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler);
	}
}
