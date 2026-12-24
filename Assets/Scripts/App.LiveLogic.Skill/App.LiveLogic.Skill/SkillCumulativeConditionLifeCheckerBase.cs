using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillCumulativeConditionLifeCheckerBase : ISkillCumulativeConditionChecker
	{
		private Func<int> _lifeGetter;

		private Func<int> _lifeLimitGetter;

		private IReadOnlyList<int> _conditionValues;

		private int _maxCount;

		public virtual int InitCumulativeValue { get; protected set; }

		public void Initialize(Func<int> lifeGetter, Func<int> lifeLimitGetter, IReadOnlyList<int> conditionValues, int maxCount)
		{
			string paramName;
			if (lifeGetter != null)
			{
				_lifeGetter = lifeGetter;
				if (lifeLimitGetter != null)
				{
					_lifeLimitGetter = lifeLimitGetter;
					_conditionValues = conditionValues;
					_maxCount = maxCount;
					InitCumulativeValue = OnInitialize(lifeGetter, lifeLimitGetter, conditionValues);
					return;
				}
				paramName = "lifeLimitGetter";
			}
			else
			{
				paramName = "lifeGetter";
			}
			throw new ArgumentNullException(paramName);
		}

		protected virtual int OnInitialize(Func<int> lifeGetter, Func<int> lifeLimitGetter, IReadOnlyList<int> conditionValues)
		{
			return 0;
		}

		public int UpdateCumulativeCount()
		{
			int num = UpdateCumulativeCount(_lifeGetter(), _lifeLimitGetter(), _conditionValues);
			int maxCount = _maxCount;
			return (num >= maxCount) ? maxCount : num;
		}

		public abstract void Reset();

		protected abstract int UpdateCumulativeCount(int life, int lifeLimit, IReadOnlyList<int> conditionValues);
	}
}
