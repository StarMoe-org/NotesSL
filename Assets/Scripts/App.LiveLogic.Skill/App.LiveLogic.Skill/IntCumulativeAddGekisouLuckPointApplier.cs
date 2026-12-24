using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class IntCumulativeAddGekisouLuckPointApplier : ISkillApplier, IDisposable
	{
		private readonly IAddLuckPointHandle _handle;

		public IntCumulativeAddGekisouLuckPointApplier(IAddLuckPointHandle handle)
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
				int addPoint = ((maxEffectValue >= 1) ? Math.Min(effectValue * cumulativeCount, maxEffectValue) : (effectValue * cumulativeCount));
				_handle.AddLuckPoint(skillFrameResult.CurrentMusicTimeMillSeconds, addPoint);
			}
		}

		public void Dispose()
		{
		}
	}
}
