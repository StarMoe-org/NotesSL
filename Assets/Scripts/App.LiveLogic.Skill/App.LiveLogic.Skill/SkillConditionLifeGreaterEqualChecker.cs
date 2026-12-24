using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionLifeGreaterEqualChecker : SkillConditionLifeCheckerBase
	{
		protected override bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int num = conditionValues[0];
			hitCount = ((num <= currentLife) ? 1 : 0) & 1;
			return num <= currentLife;
		}
	}
}
