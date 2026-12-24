using System;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionFormationMemberTargetMemberPerNIgnoreSelfMemberChecker : SkillCumulativeConditionFormationMemberCheckerBase
	{
		protected override int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			int num = 0;
			int num2 = 0;
			while (num < memberSkillOrderSortList.Count)
			{
				if (num != memberSkillIndex)
				{
					ISkillMember member = memberSkillOrderSortList[num];
					ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable = targetList.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					FromEnumerable<IReadOnlySkillTarget> enumerator2 = valueEnumerable.Enumerator;
					Exception ex2;
					while (true)
					{
						bool flag;
						try
						{
							if (enumerator2.TryGetNext(out var current))
							{
								flag = current.IsTargetMember(member);
								goto IL_00ec;
							}
						}
						catch (Exception ex)
						{
							ex2 = ex;
							break;
						}
						goto IL_0121;
						IL_00ec:
						if (!flag)
						{
							continue;
						}
						num2++;
						IL_0121:
						ex2 = null;
						break;
					}
					enumerator2.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				num++;
			}
			return num2;
		}
	}
}
