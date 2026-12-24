using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillCumulativeConditionTimeCheckerBase : ISkillCumulativeConditionChecker
	{
		private Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		private int _maxCount;

		public int InitCumulativeValue { get; }

		public void Initialize(Func<ISkillConditionLiveFrameResult> resultGetter, IReadOnlyList<int> conditionValues, int maxCount)
		{
			_frameResultGetter = resultGetter;
			_conditionValues = conditionValues;
			_maxCount = maxCount;
			int currentTimeMs;
			if (resultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = resultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					currentTimeMs = 0;
				}
				else
				{
					int currentSimulateTimeMs = skillConditionLiveFrameResult.GetCurrentSimulateTimeMs();
					int? num = null;
					currentTimeMs = new int?(currentSimulateTimeMs).GetValueOrDefault();
				}
			}
			else
			{
				currentTimeMs = 0;
			}
			OnInitialize(currentTimeMs, conditionValues);
		}

		protected virtual void OnInitialize(int currentTimeMs, IReadOnlyList<int> conditionValues)
		{
		}

		public int UpdateCumulativeCount()
		{
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			if (frameResultGetter != null)
			{
				int num = UpdateCumulativeCount(frameResultGetter().GetCurrentSimulateTimeMs(), _conditionValues);
				int maxCount = _maxCount;
				return (num >= maxCount) ? maxCount : num;
			}
			throw new InvalidOperationException("Time getter is not initialized.");
		}

		protected abstract int UpdateCumulativeCount(int currentTime, IReadOnlyList<int> conditionValues);

		public abstract void Reset();
	}
}
