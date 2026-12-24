using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class ComboBonusUpApplier : ISkillApplier, IDisposable
	{
		private readonly IComboBonusHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		public ComboBonusUpApplier(IComboBonusHandle handle)
		{
			_handle = handle;
			_idMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			bool isGekisouSkill = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int executeTimeMs = skillEffectState.ExecuteTimeMs;
				int ownerId = FactorOwnerIdUtility.ConvertOwnerId(skillEffectState);
				int value = _handle.AddComboBonus(ownerId, executeTimeMs, (float)skillEffectState.SkillEffect.EffectValue / 10000f, isGekisouSkill);
				_idMap.Add(skillEffectState.StateId, value);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				int finishTimeMs = skillEffectState.FinishTimeMs;
				Dictionary<long, int> idMap = _idMap;
				_handle.DisableComboBonus(finishTimeMs, idMap[stateId], isGekisouSkill);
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
