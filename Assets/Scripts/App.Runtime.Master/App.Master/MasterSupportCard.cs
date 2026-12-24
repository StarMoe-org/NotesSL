using System;
using System.Collections.Generic;
using App.Utility;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportCard : MasterDataModel<long>, IPeriodMaster
	{
		[Header("参照するアセットID")]
		[SerializeField]
		private long _assetID;

		[Header("カードタイプ")]
		[SerializeField]
		private CardType _cardType;

		[Header("レベルテーブルのグループ番号")]
		[SerializeField]
		private int _supportCardLevelGroup;

		[Header("ランクテーブルのグループ番号")]
		[SerializeField]
		private int _supportCardRankGroup;

		[Header("パフォーマンス値（レベル最大時）")]
		[SerializeField]
		private int _performancePowerMax;

		[Header("テクニック値（レベル最大時）")]
		[SerializeField]
		private int _technicPowerMax;

		[Header("ビジュアル値（レベル最大時）")]
		[SerializeField]
		private int _visualPowerMax;

		[Header("サポートスキルID1")]
		[SerializeField]
		private long _supportSkillId01;

		[Header("サポートスキルID2")]
		[SerializeField]
		private long _supportSkillId02;

		[Header("撃奏サポートスキルID1")]
		[SerializeField]
		private long _gekisouSupportSkillId01;

		[Header("撃奏サポートスキルID2")]
		[SerializeField]
		private long _gekisouSupportSkillId02;

		private string? _mainSpriteAddressableKey;

		public long AssetID => _assetID;

		public CardType CardType => _cardType;

		public int SupportCardLevelGroup => _supportCardLevelGroup;

		public int SupportCardRankGroup => _supportCardRankGroup;

		public int PerformancePowerMax => _performancePowerMax;

		public int TechnicPowerMax => _technicPowerMax;

		public int VisualPowerMax => _visualPowerMax;

		public long SupportSkillId01 => _supportSkillId01;

		public long SupportSkillId02 => _supportSkillId02;

		public long GekisouSupportSkillId01 => _gekisouSupportSkillId01;

		public long GekisouSupportSkillId02 => _gekisouSupportSkillId02;

		public string MainSpriteAddressableKey
		{
			get
			{
				string text = _mainSpriteAddressableKey;
				if (text == null)
				{
					text = (_mainSpriteAddressableKey = string.Format(SupportCardAssetPathFormat.SnapFullSpriteAddressFormat, _assetID));
				}
				return text;
			}
		}
	}
}
