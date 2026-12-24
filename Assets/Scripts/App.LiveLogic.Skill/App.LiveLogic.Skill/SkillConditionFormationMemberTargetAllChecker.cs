using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionFormationMemberTargetAllChecker : SkillConditionFormationMemberCheckerBase
	{
		public override bool OnInitialize(IReadOnlyList<ISkillMember> memberIndexSortList, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			ValueEnumerable<FromEnumerable<ISkillMember>, ISkillMember> valueEnumerable = memberIndexSortList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillMember>, ISkillMember> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<ISkillMember> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using (FromEnumerable<ISkillMember> fromEnumerable = enumerator2)
			{
				ISkillMember current;
				while (fromEnumerable.TryGetNext(out current))
				{
					ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable2 = targetList.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
					using FromEnumerable<IReadOnlySkillTarget> fromEnumerable2 = valueEnumerable2.Enumerator;
					IReadOnlySkillTarget current2;
					while (fromEnumerable2.TryGetNext(out current2))
					{
						if (!current2.IsTargetMember(current))
						{
							continue;
						}
						num++;
						break;
					}
				}
			}
			return num == memberIndexSortList.Count;
		}
	}
}
