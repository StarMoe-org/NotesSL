using System;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionFormationMemberSameBandPerNChecker : SkillCumulativeConditionFormationMemberCheckerBase
	{
		protected override int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			long bandID = memberSkillOrderSortList[memberSkillIndex].BandID;
			ValueEnumerator<FromEnumerable<ISkillMember>, ISkillMember> enumerator = memberSkillOrderSortList.AsValueEnumerable().GetEnumerator<FromEnumerable<ISkillMember>, ISkillMember>();
			int num = 0;
			try
			{
				while (true)
				{
					bool flag = enumerator.MoveNext();
					ISkillMember current = enumerator.Current;
					if (!flag)
					{
						break;
					}
					num = ((current.BandID == bandID) ? (num + 1) : num);
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
