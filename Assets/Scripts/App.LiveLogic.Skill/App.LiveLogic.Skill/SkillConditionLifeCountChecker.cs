using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionLifeCountChecker : SkillConditionLifeCheckerBase
	{
		private int _currentLife;

		protected override void OnInitialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
			_currentLife = lifeGetter();
		}

		protected override bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int currentLife2 = _currentLife;
			_currentLife = currentLife;
			return currentLife2 != currentLife;
		}

		public override void Reset()
		{
			_currentLife = 0;
		}
	}
}
