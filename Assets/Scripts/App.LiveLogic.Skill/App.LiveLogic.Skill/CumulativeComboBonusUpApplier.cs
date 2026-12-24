using System;
using System.Collections.Generic;
using App.LiveBase;
using UnityEngine;

namespace App.LiveLogic.Skill
{
	public class CumulativeComboBonusUpApplier : ISkillApplier, IDisposable
	{
		private readonly IComboBonusHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		private readonly Dictionary<long, bool> _isGekisouSkillMap;

		public CumulativeComboBonusUpApplier(IComboBonusHandle handle)
		{
			_handle = handle;
			_idMap = new Dictionary<long, int>(3);
			_isGekisouSkillMap = new Dictionary<long, bool>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			int currentMusicTimeMillSeconds = skillFrameResult.CurrentMusicTimeMillSeconds;
			IReadOnlySkillEffect skillEffect = skillEffectState.SkillEffect;
			bool flag = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int executeTimeMs = skillEffectState.ExecuteTimeMs;
				int cumulativeCount = skillEffectState.CumulativeCount;
				int effectValue = skillEffect.EffectValue;
				int maxEffectValue = skillEffect.MaxEffectValue;
				int num = ((maxEffectValue >= 1) ? Math.Min(effectValue * cumulativeCount, maxEffectValue) : (effectValue * cumulativeCount));
				int ownerId = FactorOwnerIdUtility.ConvertOwnerId(skillEffectState);
				int value2 = _handle.AddComboBonus(ownerId, executeTimeMs, (float)num / 10000f, flag);
				_idMap.Add(skillEffectState.StateId, value2);
				_isGekisouSkillMap.Add(skillEffectState.StateId, flag);
				break;
			}
			case SkillSimulateState.Executing:
				UpdateCumulativeFactor(skillEffectState, currentMusicTimeMillSeconds);
				break;
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				try
				{
					int finishTimeMs = skillEffectState.FinishTimeMs;
					Dictionary<long, int> idMap = _idMap;
					_handle.DisableComboBonus(finishTimeMs, idMap[stateId], _isGekisouSkillMap[stateId]);
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
				bool flag2 = _idMap.Remove(stateId);
				_isGekisouSkillMap.Remove(stateId);
				break;
			}
			}
		}

		public void Dispose()
		{
			_idMap.Clear();
			_isGekisouSkillMap.Clear();
		}

		private void UpdateCumulativeFactor(IReadOnlySkillEffectState skillEffectState, int timeMs)
		{
			int cumulativeCount = skillEffectState.CumulativeCount;
			int effectValue = skillEffectState.SkillEffect.EffectValue;
			int maxEffectValue = skillEffectState.SkillEffect.MaxEffectValue;
			int num = ((maxEffectValue >= 1) ? Math.Min(effectValue * cumulativeCount, maxEffectValue) : (effectValue * cumulativeCount));
			int factorId = _idMap[skillEffectState.StateId];
			float comboBonusFactor = _handle.GetComboBonusFactor(factorId);
			float num2 = ((!(Math.Abs(comboBonusFactor) > Math.Abs((float)num / 10000f))) ? Math.Abs((float)num / 10000f) : Math.Abs(comboBonusFactor)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (!(Math.Abs((float)num / 10000f - comboBonusFactor) < ((!(num2 > epsilon * 8f)) ? (epsilon * 8f) : num2)))
			{
				bool isGekisouSkill = _isGekisouSkillMap[skillEffectState.StateId];
				_handle.DisableComboBonus(timeMs, factorId, isGekisouSkill);
				int ownerId = FactorOwnerIdUtility.ConvertOwnerId(skillEffectState);
				int value = _handle.AddComboBonus(ownerId, timeMs, (float)num / 10000f, isGekisouSkill);
				_idMap[skillEffectState.StateId] = value;
			}
		}
	}
}
