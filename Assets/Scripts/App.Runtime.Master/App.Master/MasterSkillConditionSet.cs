using System;
using System.Collections.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillConditionSet : MasterDataModel<long>
	{
		[Header("グループ")]
		[SerializeField]
		private int _group;

		[Header("条件ID")]
		[SerializeField]
		private List<int> _conditionIds;

		public int Group => _group;

		public List<int> ConditionIds => _conditionIds;
	}
}
