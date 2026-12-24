using System;
using System.Linq;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class Character
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private int _exp;

		private bool _isMaxRank;

		public long MasterId => _masterId;

		public MasterCharacterRank MasterRank { get; private set; }

		public ObservableValue<int> Rank { get; private set; }

		public Character(long masterId, int exp = 0)
		{
			_masterId = masterId;
			_exp = exp;
		}

		public void Setup()
		{
			Rank = new ObservableValue<int>(UpdateMasterRank().Rank);
		}

		private MasterCharacterRank UpdateMasterRank()
		{
			MasterRank = (from x in SingletonBase<MasterLoader>.Instance.Get<MasterCharacterRankBox>()
				orderby x.Rank
				select x).Last((MasterCharacterRank x) => x.Exp <= _exp);
			int num = SingletonBase<MasterLoader>.Instance.Get<MasterCharacterRankBox>().Max((MasterCharacterRank x) => x.Rank);
			MasterCharacterRank masterCharacterRank = MasterRank;
			_isMaxRank = num == masterCharacterRank.Rank;
			return masterCharacterRank;
		}
	}
}
