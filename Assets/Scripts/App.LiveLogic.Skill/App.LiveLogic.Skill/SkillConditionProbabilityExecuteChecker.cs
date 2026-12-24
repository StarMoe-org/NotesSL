using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionProbabilityExecuteChecker : ISkillConditionChecker
	{
		private readonly float _rate;

		private readonly Func<float> _randomProvider;

		public SkillConditionProbabilityExecuteChecker(IReadOnlyList<int> conditionValues, Func<float> randomProvider)
		{
			_randomProvider = randomProvider;
			_rate = (float)conditionValues[0] / 100f;
		}

		public bool Check(out int hitCount)
		{
			Func<float> randomProvider = _randomProvider;
			hitCount = 0;
			return randomProvider() < _rate;
		}

		public virtual void Reset()
		{
		}
	}
}
