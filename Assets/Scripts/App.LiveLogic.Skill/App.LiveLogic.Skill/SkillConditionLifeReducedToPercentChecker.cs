using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionLifeReducedToPercentChecker : SkillConditionLifeCheckerBase
	{
		private int _initLife;

		private float _percentThreshold;

		private int _prevCheckLife;

		protected override void OnInitialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
			_initLife = lifeGetter();
			_percentThreshold = (float)conditionValues[0] / 10f;
		}

		protected override bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int initLife = _initLife;
			float percentThreshold = _percentThreshold;
			float num = (float)Math.Ceiling(percentThreshold * (float)initLife);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			int prevCheckLife = _prevCheckLife;
			if (prevCheckLife > num4 && num4 >= currentLife)
			{
				hitCount = 1;
			}
			float num5 = (float)Math.Ceiling(percentThreshold * (float)initLife);
			int num6;
			if (num5 == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float num7 = num5;
				num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			int num8 = num6;
			_prevCheckLife = currentLife;
			return prevCheckLife > num8 && num8 >= currentLife;
		}
	}
}
