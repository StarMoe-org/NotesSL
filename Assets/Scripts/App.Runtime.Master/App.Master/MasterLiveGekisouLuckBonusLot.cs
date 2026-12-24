using System;
using App.LiveBase;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouLuckBonusLot : MasterDataModel<long>, IUniqueKey<ChanceLotType>
	{
		[Header("チャンスノーツタイプ")]
		[SerializeField]
		private ChanceLotType _chanceLotType;

		[Header("抽選結果")]
		[SerializeField]
		private ChanceNoteLotResult _lotResult;

		[Header("ウェイト")]
		[SerializeField]
		private int _weight;

		public ChanceLotType ChanceLotType => _chanceLotType;

		public ChanceNoteLotResult LotResult => _lotResult;

		public int Weight => _weight;

		public ChanceLotType Key => _chanceLotType;
	}
}
