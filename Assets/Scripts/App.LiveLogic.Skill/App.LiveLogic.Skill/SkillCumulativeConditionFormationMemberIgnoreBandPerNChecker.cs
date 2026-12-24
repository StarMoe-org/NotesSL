using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionFormationMemberIgnoreBandPerNChecker : SkillCumulativeConditionFormationMemberCheckerBase
	{
		private readonly List<long> _cache = new List<long>(5);

		protected override int OnInitialize(IReadOnlyList<ISkillMember> memberSkillOrderSortList, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			long bandID = memberSkillOrderSortList[memberSkillIndex].BandID;
			List<long> cache = _cache;
			if (cache == null)
			{
				throw new NullReferenceException();
			}
			if (cache == null)
			{
				throw new NullReferenceException();
			}
			Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<long>>(cache)._size = 0;
			cache.Add(bandID);
			ValueEnumerable<FromEnumerable<ISkillMember>, ISkillMember> valueEnumerable = memberSkillOrderSortList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillMember>, ISkillMember> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<ISkillMember> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using FromEnumerable<ISkillMember> fromEnumerable = enumerator2;
			while (true)
			{
				int num2 = num;
				if (!fromEnumerable.TryGetNext(out var current))
				{
					break;
				}
				num2 = num;
				List<long> cache2 = _cache;
				num2 = num;
				long bandID2 = current.BandID;
				num2 = num;
				num2 = num;
				if (!cache2.Contains(bandID2))
				{
					List<long> cache3 = _cache;
					num2 = num + 1;
					long bandID3 = current.BandID;
					num2 = num + 1;
					num2 = num + 1;
					cache3.Add(bandID3);
					num = num2;
				}
			}
			return num;
		}
	}
}
