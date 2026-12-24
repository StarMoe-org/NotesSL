using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionFormationMemberCheckerBase : ISkillConditionChecker
	{
		public bool IsCheckerEnabled { get; internal set; }

		public abstract bool OnInitialize(IReadOnlyList<ISkillMember> memberIndexSortList, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList);

		public bool Check(out int hitCount)
		{
			bool flag = IsCheckerEnabled;
			hitCount = (flag ? 1 : 0);
			return flag;
		}

		public virtual void Reset()
		{
		}
	}
}
