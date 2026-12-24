using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionTimeCheckerBase : ISkillConditionChecker
	{
		protected Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		public void Initialize(Func<ISkillConditionLiveFrameResult> resultGetter, IReadOnlyList<int> conditionValues)
		{
			_frameResultGetter = resultGetter;
			_conditionValues = conditionValues;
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

		public bool Check(out int hitCount)
		{
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			if (frameResultGetter != null)
			{
				return Check(frameResultGetter().GetCurrentSimulateTimeMs(), _conditionValues, out hitCount);
			}
			throw new InvalidOperationException("Time getter is not initialized.");
		}

		public virtual void Reset()
		{
		}

		protected abstract bool Check(int currentTime, IReadOnlyList<int> conditionValues, out int hitCount);
	}
}
