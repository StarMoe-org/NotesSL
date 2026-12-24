using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class AddJustCountApplier : ISkillApplier, IDisposable
	{
		private readonly IAddJustCountHandle _handle;

		public AddJustCountApplier(IAddJustCountHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				_handle.AddJustCount(skillFrameResult.CurrentMusicTimeMillSeconds, skillEffectState.SkillEffect.EffectValue);
			}
		}

		public void Dispose()
		{
		}
	}
}
