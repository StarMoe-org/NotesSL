using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class AddGekisouComboApplier : ISkillApplier, IDisposable
	{
		private readonly IAddGekisouComboHandle _handle;

		public AddGekisouComboApplier(IAddGekisouComboHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				_handle.AddGekisouCombo(skillFrameResult.CurrentMusicTimeMillSeconds, skillEffectState.SkillEffect.EffectValue);
			}
		}

		public void Dispose()
		{
		}
	}
}
