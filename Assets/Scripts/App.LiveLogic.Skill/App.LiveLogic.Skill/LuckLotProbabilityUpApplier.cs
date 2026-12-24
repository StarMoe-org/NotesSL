using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LuckLotProbabilityUpApplier : ISkillApplier, IDisposable
	{
		private readonly ILuckGekisouFactorHandle _factorHandle;

		private readonly Dictionary<long, int> _idMap;

		public LuckLotProbabilityUpApplier(ILuckGekisouFactorHandle factorHandle)
		{
			_factorHandle = factorHandle;
			_idMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int value = _factorHandle.AddLuckLotProbabilityUp(skillEffectState.ExecuteTimeMs, (float)skillEffectState.SkillEffect.EffectValue / 10000f);
				_idMap.Add(skillEffectState.StateId, value);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				_factorHandle.SubtractLuckLotProbabilityUp(skillEffectState.FinishTimeMs, _idMap[stateId]);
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
