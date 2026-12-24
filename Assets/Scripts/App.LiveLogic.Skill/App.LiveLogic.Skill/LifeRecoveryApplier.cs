using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LifeRecoveryApplier : ISkillApplier, IDisposable
	{
		private readonly ILifeRecoveryHandle _recoveryHandle;

		public LifeRecoveryApplier(ILifeRecoveryHandle handle)
		{
			_recoveryHandle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				_recoveryHandle.Recovery(skillEffectState.ExecuteTimeMs, effectValue, allowOverHeal: true);
			}
		}

		public void Dispose()
		{
		}
	}
}
