using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class IntCumulativeAddJustCountApplier : ISkillApplier, IDisposable
	{
		private readonly IAddJustCountHandle _handle;

		public IntCumulativeAddJustCountApplier(IAddJustCountHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				IReadOnlySkillEffect skillEffect = skillEffectState.SkillEffect;
				int cumulativeCount = skillEffectState.CumulativeCount;
				int effectValue = skillEffect.EffectValue;
				int maxEffectValue = skillEffect.MaxEffectValue;
				int addCount = ((maxEffectValue >= 1) ? Math.Min(effectValue * cumulativeCount, maxEffectValue) : (effectValue * cumulativeCount));
				_handle.AddJustCount(skillFrameResult.CurrentMusicTimeMillSeconds, addCount);
			}
		}

		public void Dispose()
		{
		}
	}
}
