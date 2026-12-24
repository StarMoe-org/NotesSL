using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillCumulativeCondition : MasterDataModel<long>, ISkillCumulativeConditionData
	{
		[Header("条件")]
		[SerializeField]
		private SkillCumulativeConditionType _skillCumulativeConditionType;

		[Header("条件値")]
		[SerializeField]
		private List<int> _conditionValues;

		[Header("条件対象ID")]
		[SerializeField]
		private List<long> _conditionTargetIDs;

		[Header("最大累積数")]
		[SerializeField]
		private int _maxCumulativeCount;

		private IReadOnlyList<IReadOnlySkillTarget> _conditionTargetList;

		public SkillCumulativeConditionType SkillCumulativeConditionType => _skillCumulativeConditionType;

		public List<int> ConditionValues => _conditionValues;

		public List<long> ConditionTargetIDs => _conditionTargetIDs;

		public int MaxCumulativeCount => _maxCumulativeCount;

		public long ID => GetMasterID();

		public IReadOnlyList<int> ConditionValueList => _conditionValues;

		public IReadOnlyList<long> ConditionTargetIDList => _conditionTargetIDs;

		public IReadOnlyList<IReadOnlySkillTarget> ConditionTargets
		{
			get
			{
				IReadOnlyList<IReadOnlySkillTarget> readOnlyList = _conditionTargetList;
				if (readOnlyList == null)
				{
					readOnlyList = (_conditionTargetList = GetConditionTargetsAlloc(_conditionTargetIDs));
				}
				return readOnlyList;
			}
		}

		private static IReadOnlyList<IReadOnlySkillTarget> GetConditionTargetsAlloc(IReadOnlyList<long> targetIdList)
		{
			if (targetIdList != null)
			{
				if (targetIdList.Count == 0)
				{
					return Array.Empty<IReadOnlySkillTarget>();
				}
				MasterLoader instance = SingletonBase<MasterLoader>.Instance;
				List<IReadOnlySkillTarget> list = new List<IReadOnlySkillTarget>(targetIdList.Count);
				ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = targetIdList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					MasterSkillTarget skillTarget = instance.GetSkillTarget(current);
					if (skillTarget != null)
					{
						list.Add(skillTarget);
					}
				}
				return list;
			}
			return Array.Empty<IReadOnlySkillTarget>();
		}
	}
}
