using System;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportCardRank : MasterDataModel<long>
	{
		[Header("ランクアップテーブルを1つのグループにまとめたグループID")]
		[SerializeField]
		private int _group;

		[Header("ランクアップ回数(初期値1)")]
		[SerializeField]
		private int _rank;

		[Header("サポートスキル01レベル")]
		[SerializeField]
		private int _supportSkill01Level;

		[Header("サポートスキル02レベル")]
		[SerializeField]
		private int _supportSkill02Level;

		[Header("撃奏サポートスキル01レベル")]
		[SerializeField]
		private int _gekisouSupportSkill01Level;

		[Header("撃奏サポートスキル02レベル")]
		[SerializeField]
		private int _gekisouSupportSkill02Level;

		[Header("カードタイプリンクボーナス")]
		[SerializeField]
		private int _cardTypeLinkBonusRate;

		public int Group => _group;

		public int Rank => _rank;

		public int SupportSkill01Level => _supportSkill01Level;

		public int SupportSkill02Level => _supportSkill02Level;

		public int GekisouSupportSkill01Level => _gekisouSupportSkill01Level;

		public int GekisouSupportSkill02Level => _gekisouSupportSkill02Level;

		public int CardTypeLinkBonusRate => _cardTypeLinkBonusRate;
	}
}
