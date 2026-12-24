using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardLevelLimit : MasterDataModel<long>
	{
		[Header("レアリティ")]
		[SerializeField]
		private CardRarity _rarity;

		[Header("覚醒回数")]
		[SerializeField]
		private int _awakeCount;

		[Header("上限レベル")]
		[SerializeField]
		private int _limitLevel;

		public CardRarity Rarity => _rarity;

		public int AwakeCount => _awakeCount;

		public int LimitLevel => _limitLevel;
	}
}
