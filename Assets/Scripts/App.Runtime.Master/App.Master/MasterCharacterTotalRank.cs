using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterCharacterTotalRank : MasterDataModel<long>
	{
		[Header("トータルランク")]
		[SerializeField]
		private int _totalRank;

		[Header("ボーナス")]
		[SerializeField]
		private int _bonus;

		public int TotalRank => _totalRank;

		public int Bonus => _bonus;
	}
}
