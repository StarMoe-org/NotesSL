using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillCumulativeConditionFormationMemberCheckerBase : ISkillCumulativeConditionChecker
	{
		public int InitCumulativeValue { get; private set; }

		public void Initialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList, int countMax)
		{
			int num = OnInitialize(memberSkillOrderSortList, conditionValues, memberSkillIndex, targetList);
			InitCumulativeValue = ((num >= countMax) ? countMax : num);
		}

		protected abstract int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList);

		public int UpdateCumulativeCount()
		{
			return InitCumulativeValue;
		}

		public void Reset()
		{
		}
	}
}
