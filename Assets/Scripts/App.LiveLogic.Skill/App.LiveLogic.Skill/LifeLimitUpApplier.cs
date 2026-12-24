using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LifeLimitUpApplier : ISkillApplier, IDisposable
	{
		private readonly ILifeLimitHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		public LifeLimitUpApplier(ILifeLimitHandle handle)
		{
			_handle = handle;
			_idMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int value = _handle.AddLifeLimit(skillFrameResult.CurrentMusicTimeMillSeconds, skillEffectState.SkillEffect.EffectValue);
				_idMap.Add(skillEffectState.StateId, value);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				_handle.SubtractLifeLimit(skillFrameResult.CurrentMusicTimeMillSeconds, _idMap[stateId]);
				_idMap.Remove(stateId);
				break;
			}
			}
		}

		public void Dispose()
		{
		}
	}
}
