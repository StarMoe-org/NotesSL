using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionFormationMemberBandPerNChecker : SkillCumulativeConditionFormationMemberCheckerBase
	{
		protected override int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			HashSet<long> hashSet = new HashSet<long>();
			ValueEnumerable<FromEnumerable<ISkillMember>, ISkillMember> valueEnumerable = memberSkillOrderSortList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillMember>, ISkillMember> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<ISkillMember> fromEnumerable = valueEnumerable.Enumerator)
			{
				ISkillMember current;
				while (fromEnumerable.TryGetNext(out current))
				{
					bool flag = hashSet.Add(current.BandID);
				}
			}
			return hashSet.Count;
		}
	}
}
