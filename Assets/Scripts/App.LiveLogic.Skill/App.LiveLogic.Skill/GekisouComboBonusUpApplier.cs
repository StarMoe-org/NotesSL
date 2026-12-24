using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class GekisouComboBonusUpApplier : ISkillApplier, IDisposable
	{
		private readonly IGekisouComboBonusHandle _bonusHandle;

		private readonly Dictionary<long, int> _idMap;

		public GekisouComboBonusUpApplier(IGekisouComboBonusHandle bonusHandle)
		{
			_bonusHandle = bonusHandle;
			_idMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int executeTimeMs = skillEffectState.ExecuteTimeMs;
				int value = _bonusHandle.AddGekisouComboBonus(executeTimeMs, skillEffectState.SkillEffect.EffectValue);
				_idMap.Add(skillEffectState.StateId, value);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				int finishTimeMs = skillEffectState.FinishTimeMs;
				Dictionary<long, int> idMap = _idMap;
				_bonusHandle.SubtractGekisouComboBonus(finishTimeMs, idMap[stateId]);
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
