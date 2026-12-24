using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterCharacterRank : MasterDataModel<long>
	{
		[Header("ランク")]
		[SerializeField]
		private int _rank;

		[Header("Exp")]
		[SerializeField]
		private int _exp;

		[Header("ボーナス")]
		[SerializeField]
		private int _bonus;

		public int Rank => _rank;

		public int Exp => _exp;

		public int Bonus => _bonus;
	}
}
