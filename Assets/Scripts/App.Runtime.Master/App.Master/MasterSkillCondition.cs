using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillCondition : MasterDataModel<long>, ISkillConditionData
	{
		[Header("条件")]
		[SerializeField]
		private SkillConditionType _conditionType;

		[Header("条件値")]
		[SerializeField]
		private List<int> _conditionValues;

		[Header("条件が正の条件か")]
		[SerializeField]
		private bool _isPositive;

		[Header("条件対象ID")]
		[SerializeField]
		private List<long> _conditionTargetIDs;

		private MasterSkillTarget[] _conditionTargets;

		public SkillConditionType ConditionType => _conditionType;

		public List<int> ConditionValues => _conditionValues;

		public List<long> ConditionTargetIDs => _conditionTargetIDs;

		public long ID => GetMasterID();

		SkillConditionType ISkillConditionData.ConditionType => _conditionType;

		IReadOnlyList<int> ISkillConditionData.ConditionValues => _conditionValues;

		bool ISkillConditionData.IsPositive => _isPositive;

		public IReadOnlyList<IReadOnlySkillTarget> ConditionTargets
		{
			get
			{
				MasterSkillTarget[] array = _conditionTargets;
				if (array == null)
				{
					array = (_conditionTargets = MasterSkillTarget.GetTargetsAlloc(_conditionTargetIDs));
				}
				return array;
			}
		}
	}
}
