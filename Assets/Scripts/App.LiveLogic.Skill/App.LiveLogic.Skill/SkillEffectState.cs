using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class SkillEffectState : IReadOnlySkillEffectState, IEquatable<IReadOnlySkillEffectState>
	{
		public long StateId { get; }

		public IReadOnlySkillState ParentSkillState { get; private set; }

		public IReadOnlySkillEffect SkillEffect { get; }

		public int ParentSkillStateIndex { get; }

		public SkillSimulateState SimulateState { get; private set; }

		public int ExecuteTimeMs { get; private set; } = -1;

		public int FinishTimeMs { get; private set; } = -1;

		public float ElapsedTimeMs { get; private set; }

		public int CumulativeCount { get; private set; }

		public int CumulativeUnitCount { get; private set; }

		public int CumulativeMaxCount { get; private set; }

		public float ExtendedTimeMs { get; private set; }

		public SkillEffectState(long stateId, IReadOnlySkillEffect skillEffect, int stateIndex)
		{
			SkillEffect = skillEffect;
			StateId = stateId;
			ParentSkillStateIndex = stateIndex;
			SimulateState = SkillSimulateState.Stay;
		}

		public void SetSimulateState(SkillSimulateState simulateState)
		{
			SimulateState = simulateState;
		}

		public void SetExecuteTimeMs(int executeTimeMs)
		{
			ExecuteTimeMs = executeTimeMs;
		}

		public void SetFinishTimeMs(int finishTimeMs)
		{
			FinishTimeMs = finishTimeMs;
		}

		public void SetParentSkillState(IReadOnlySkillState parentSkillState)
		{
			ParentSkillState = parentSkillState;
		}

		public void SetElapsedTimeMs(float elapsedTimeMs)
		{
			ElapsedTimeMs = elapsedTimeMs;
		}

		public void SetCumulativeCount(int cumulativeCount)
		{
			CumulativeCount = cumulativeCount;
		}

		public void SetCumulativeConditionInfo(int unitCount, int maxCount)
		{
			CumulativeUnitCount = unitCount;
			CumulativeMaxCount = maxCount;
		}

		public void AddExtendedTimeMs(float extensionMs)
		{
			ExtendedTimeMs += extensionMs;
		}

		public bool Equals(IReadOnlySkillEffectState other)
		{
			return other == this;
		}
	}
}
