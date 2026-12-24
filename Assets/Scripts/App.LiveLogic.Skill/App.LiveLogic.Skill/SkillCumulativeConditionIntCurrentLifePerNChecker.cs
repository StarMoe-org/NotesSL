using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionIntCurrentLifePerNChecker : SkillCumulativeConditionLifeCheckerBase
	{
		private int _currentCount;

		protected override int OnInitialize(Func<int> lifeGetter, Func<int> lifeLimitGetter, IReadOnlyList<int> conditionValues)
		{
			int num = conditionValues[0];
			float num2 = (float)Math.Floor((float)lifeGetter() / (float)num);
			int currentCount;
			if (num2 == float.PositiveInfinity)
			{
				currentCount = int.MinValue;
			}
			else
			{
				float num3 = num2;
				currentCount = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return _currentCount = currentCount;
		}

		public override void Reset()
		{
			_currentCount = 0;
		}

		protected override int UpdateCumulativeCount(int life, int lifeLimit, IReadOnlyList<int> conditionValues)
		{
			float num = (float)Math.Floor((float)life / (float)conditionValues[0]);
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
