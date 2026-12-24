using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LifeDamageApplier : ISkillApplier, IDisposable
	{
		private readonly ILifeDamageHandle _damageHandle;

		public LifeDamageApplier(ILifeDamageHandle handle)
		{
			_damageHandle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				_damageHandle.Damage(skillEffectState.ExecuteTimeMs, effectValue, safety: true);
			}
		}

		public void Dispose()
		{
		}
	}
}
