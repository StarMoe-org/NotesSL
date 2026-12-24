using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class CumulativeJustCountBonusUpApplier : ISkillApplier, IDisposable
	{
		private readonly ICumulativeJustCountBonusHandle _handle;

		private readonly Dictionary<long, int> _ruleIdMap;

		public CumulativeJustCountBonusUpApplier(ICumulativeJustCountBonusHandle handle)
		{
			_handle = handle;
			_ruleIdMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
				RegisterRule(skillEffectState);
				break;
			case SkillSimulateState.EndFrame:
				RemoveRule(skillEffectState);
				break;
			}
		}

		public void Dispose()
		{
			_ruleIdMap.Clear();
		}

		private void RegisterRule(IReadOnlySkillEffectState skillEffectState)
		{
			long stateId = skillEffectState.StateId;
			if (!_ruleIdMap.ContainsKey(stateId))
			{
				IReadOnlySkillEffect skillEffect = skillEffectState.SkillEffect;
				int value = _handle.AddCumulativeJustCountBonus(skillEffectState.CumulativeUnitCount, skillEffect.EffectValue, skillEffectState.CumulativeMaxCount, skillEffect.MaxEffectValue);
				_ruleIdMap[stateId] = value;
			}
		}

		private void RemoveRule(IReadOnlySkillEffectState skillEffectState)
		{
			long stateId = skillEffectState.StateId;
			if (_ruleIdMap.TryGetValue(stateId, out var value))
			{
				_handle.DisableCumulativeJustCountBonus(skillEffectState.FinishTimeMs, value);
				bool flag = _ruleIdMap.Remove(stateId);
			}
		}
	}
}
