using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LifeGuardApplier : ISkillApplier, IDisposable
	{
		private readonly ILifeGuardHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		public LifeGuardApplier(ILifeGuardHandle handle)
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
				int value = _handle.EnableGuard(skillEffectState.ExecuteTimeMs);
				_idMap.Add(skillEffectState.StateId, value);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				_handle.DisableGuard(skillEffectState.FinishTimeMs, _idMap[stateId]);
				_idMap.Remove(stateId);
				break;
			}
			}
		}

		public void Dispose()
		{
			_idMap.Clear();
		}
	}
}
