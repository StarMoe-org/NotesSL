using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class JudgementRelaxPercentGreaterEqualsApplier : ISkillApplier, IDisposable
	{
		private readonly INoteJudgementHandle _handle;

		private readonly Dictionary<long, int> _idMap = new Dictionary<long, int>(3);

		public JudgementRelaxPercentGreaterEqualsApplier(INoteJudgementHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				IReadOnlyList<IReadOnlySkillTarget> skillTargets = skillEffectState.SkillEffect.SkillTargets;
				NoteSimulateJudgement minimumJudgement = ((skillTargets == null) ? NoteSimulateJudgement.Good : ((skillTargets.Count >= 1) ? skillTargets[0].Judgement : NoteSimulateJudgement.Good));
				bool isGekisouSkill = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
				int value2 = _handle.EnableJudgementRelaxPercentGreaterEquals((float)effectValue / 10000f, minimumJudgement, isGekisouSkill);
				_idMap.Add(skillEffectState.StateId, value2);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				long stateId = skillEffectState.StateId;
				if (_idMap.TryGetValue(stateId, out var value))
				{
					_handle.DisableJudgementRelaxPercentGreaterEquals(value);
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
