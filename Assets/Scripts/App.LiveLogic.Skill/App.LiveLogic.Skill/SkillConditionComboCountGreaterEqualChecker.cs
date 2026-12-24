using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionComboCountGreaterEqualChecker : SkillConditionComboCheckerBase
	{
		private int _threshold;

		protected override void OnInitialize(int combo, IReadOnlyList<int> conditionValues)
		{
			_threshold = conditionValues[0];
		}

		protected override bool Check(int combo, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int threshold = _threshold;
			hitCount = ((threshold > 0 && threshold <= combo) ? 1 : 0) & 1;
			return threshold > 0 && threshold <= combo;
		}
	}
}
