using System;
using System.Collections.Generic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;

namespace App.Live
{
	public class SkillActivationRecorder
	{
		private readonly List<SkillEffectActivationInfo> _skillEffectActivationHistory = new List<SkillEffectActivationInfo>();

		private readonly HashSet<long> _recordedSkillEffectStateIds = new HashSet<long>();

		private readonly Dictionary<long, SkillEffectActivationInfo> _openActivations = new Dictionary<long, SkillEffectActivationInfo>();

		public IReadOnlyList<SkillEffectActivationInfo> GetSkillActivationHistory()
		{
			return _skillEffectActivationHistory;
		}

		public void RecordSkillActivations(IReadOnlySkillFrameResult liveSkillFrameResult, IReadOnlyList<int> skillOrderIndexList)
		{
			if (liveSkillFrameResult == null)
			{
				return;
			}
			ReadOnlySpan<IReadOnlySkillEffectState> currentFrameUpdateSkillEffect = liveSkillFrameResult.GetCurrentFrameUpdateSkillEffect();
			ReadOnlySpan<IReadOnlySkillEffectState> readOnlySpan = null;
			if (currentFrameUpdateSkillEffect == readOnlySpan)
			{
				return;
			}
			int currentMusicTimeMillSeconds = liveSkillFrameResult.CurrentMusicTimeMillSeconds;
			if (currentFrameUpdateSkillEffect.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				IReadOnlySkillEffectState readOnlySkillEffectState = currentFrameUpdateSkillEffect[(int)num];
				SkillSimulateState simulateState = readOnlySkillEffectState.SimulateState;
				HashSet<long> recordedSkillEffectStateIds = _recordedSkillEffectStateIds;
				if (simulateState == SkillSimulateState.ExecuteFrame)
				{
					if (!recordedSkillEffectStateIds.Contains(readOnlySkillEffectState.StateId))
					{
						IReadOnlySkillEffect skillEffect = readOnlySkillEffectState.SkillEffect;
						IReadOnlySkillState parentSkillState = readOnlySkillEffectState.ParentSkillState;
						if (parentSkillState != null)
						{
							IReadOnlySkill skill = parentSkillState.Skill;
							if (skill != null && skill.Type != SkillType.Leader)
							{
								SkillEffectActivationInfo skillEffectActivationInfo = new SkillEffectActivationInfo((byte)(skillOrderIndexList[skill.MemberSkillIndex] & 0xFF), (byte)(skill.Type & (SkillType)0xFF), skillEffect.DataId, (byte)(skillEffect.Level & 0xFF), skillEffect.ParentSkillDataId, currentMusicTimeMillSeconds);
								_skillEffectActivationHistory.Add(skillEffectActivationInfo);
								bool flag = _recordedSkillEffectStateIds.Add(readOnlySkillEffectState.StateId);
								_openActivations[readOnlySkillEffectState.StateId] = skillEffectActivationInfo;
							}
						}
					}
				}
				else
				{
					bool flag2 = recordedSkillEffectStateIds.Remove(readOnlySkillEffectState.StateId);
					if (readOnlySkillEffectState.SimulateState == SkillSimulateState.EndFrame)
					{
						RecordEnd(readOnlySkillEffectState);
					}
				}
				if (num + 1L == (uint)currentFrameUpdateSkillEffect.Length)
				{
					break;
				}
				num++;
			}
		}

		private void RecordEnd(IReadOnlySkillEffectState skillEffectState)
		{
			if (_openActivations.Remove(skillEffectState.StateId, out var value))
			{
				int finishTimeMs = skillEffectState.FinishTimeMs;
				value.EndTimeMs = finishTimeMs;
			}
		}

		public void Clear()
		{
			_skillEffectActivationHistory.Clear();
			_recordedSkillEffectStateIds.Clear();
			_openActivations.Clear();
		}
	}
}
