using System;

namespace App.LiveLogic.Skill
{
	public class LiveSkillDurationExtensionApplier : ISkillApplier, IDisposable
	{
		private readonly ISkillDurationExtensionHandle _handle;

		public LiveSkillDurationExtensionApplier(ISkillDurationExtensionHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				int memberSkillIndex = skillEffectState.ParentSkillState.Skill.MemberSkillIndex;
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				_handle.ExtendMemberLiveSkillDuration(memberSkillIndex, effectValue);
			}
		}

		public void Dispose()
		{
		}
	}
}
