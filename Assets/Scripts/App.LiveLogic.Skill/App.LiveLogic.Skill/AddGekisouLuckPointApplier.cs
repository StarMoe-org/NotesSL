using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class AddGekisouLuckPointApplier : ISkillApplier, IDisposable
	{
		private readonly IAddLuckPointHandle _handle;

		public AddGekisouLuckPointApplier(IAddLuckPointHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				_handle.AddLuckPoint(skillFrameResult.CurrentMusicTimeMillSeconds, skillEffectState.SkillEffect.EffectValue);
			}
		}

		public void Dispose()
		{
		}
	}
}
