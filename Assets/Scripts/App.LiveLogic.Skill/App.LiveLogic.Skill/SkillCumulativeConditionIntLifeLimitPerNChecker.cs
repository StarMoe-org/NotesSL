using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionIntLifeLimitPerNChecker : SkillCumulativeConditionLifeCheckerBase
	{
		private int _currentCount;

		public override void Reset()
		{
			_currentCount = 0;
		}

		protected override int UpdateCumulativeCount(int life, int lifeLimit, IReadOnlyList<int> conditionValues)
		{
			float num = (float)Math.Floor((float)lifeLimit / (float)conditionValues[0]);
			int currentCount;
			if (num == float.PositiveInfinity)
			{
				currentCount = int.MinValue;
			}
			else
			{
				float num2 = num;
				currentCount = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return _currentCount = currentCount;
		}
	}
}
