using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LifeDamageReductionPercentApplier : ISkillApplier, IDisposable
	{
		private readonly ILifeDamageReductionHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		public LifeDamageReductionPercentApplier(ILifeDamageReductionHandle handle)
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
				int value2 = _handle.EnableDamageReduction(skillEffectState.ExecuteTimeMs, skillEffectState.SkillEffect.EffectValue);
				_idMap.Add(skillEffectState.StateId, value2);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				if (_idMap.TryGetValue(stateId, out var value))
				{
					_handle.DisableDamageReduction(skillEffectState.FinishTimeMs, value);
					bool flag = _idMap.Remove(stateId);
				}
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
