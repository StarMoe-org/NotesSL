using System;
using System.Collections.Generic;
using App.Utility;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemoryMusicGroup : MasterDataModel<long>, IPeriodMaster
	{
		[SerializeField]
		private List<long> _skillTargetIds;

		public List<long> SkillTargetIds => _skillTargetIds;
	}
}
