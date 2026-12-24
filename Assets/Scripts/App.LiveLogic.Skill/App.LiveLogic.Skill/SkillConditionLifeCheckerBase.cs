using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionLifeCheckerBase : ISkillConditionChecker
	{
		protected Func<int> _lifeGetter;

		private IReadOnlyList<int> _conditionValues;

		public void Initialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
			_lifeGetter = lifeGetter;
			_conditionValues = conditionValues;
			OnInitialize(lifeGetter, conditionValues);
		}

		protected virtual void OnInitialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
		}

		public bool Check(out int hitCount)
		{
			Func<int> lifeGetter = _lifeGetter;
			if (lifeGetter != null)
			{
				return Check(lifeGetter(), _conditionValues, out hitCount);
			}
			throw new InvalidOperationException("Life getter is not initialized.");
		}

		public virtual void Reset()
		{
		}

		protected abstract bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount);
	}
}
