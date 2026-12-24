using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionFormationMemberMemberTypePerNChecker : SkillCumulativeConditionFormationMemberCheckerBase
	{
		protected override int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			HashSet<SkillTargetMemberType> hashSet = new HashSet<SkillTargetMemberType>();
			ValueEnumerable<FromEnumerable<ISkillMember>, ISkillMember> valueEnumerable = memberSkillOrderSortList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillMember>, ISkillMember> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<ISkillMember> fromEnumerable = valueEnumerable.Enumerator)
			{
				ISkillMember current;
				while (fromEnumerable.TryGetNext(out current))
				{
					bool flag = hashSet.Add(current.MemberType);
				}
			}
			return hashSet.Count;
		}
	}
}
