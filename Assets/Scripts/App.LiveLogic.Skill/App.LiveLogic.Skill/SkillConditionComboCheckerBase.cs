using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionComboCheckerBase : ISkillConditionChecker
	{
		private Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		public void Initialize(Func<ISkillConditionLiveFrameResult> resultGetter, IReadOnlyList<int> conditionValues)
		{
			_frameResultGetter = resultGetter;
			_conditionValues = conditionValues;
			int combo;
			if (resultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = resultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					combo = 0;
				}
				else
				{
					int currentCombo = skillConditionLiveFrameResult.GetCurrentCombo();
					int? num = null;
					combo = new int?(currentCombo).GetValueOrDefault();
				}
			}
			else
			{
				combo = 0;
			}
			OnInitialize(combo, conditionValues);
		}

		protected virtual void OnInitialize(int combo, IReadOnlyList<int> conditionValues)
		{
		}

		public bool Check(out int hitCount)
		{
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			if (frameResultGetter != null)
			{
				return Check(frameResultGetter().GetCurrentCombo(), _conditionValues, out hitCount);
			}
			throw new InvalidOperationException("Time getter is not initialized.");
		}

		public virtual void Reset()
		{
		}

		protected abstract bool Check(int combo, IReadOnlyList<int> conditionValues, out int hitCount);
	}
}
