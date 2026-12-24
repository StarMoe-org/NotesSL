using System;
using App.CardParameter;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardRank : MasterDataModel<long>, IMemberRankBonus, IComparable<MasterMemberCardRank>
	{
		[Header("ランクアップテーブルを1つのグループにまとめたグループID")]
		[SerializeField]
		private int _group;

		[Header("ランクアップ回数(初期値1)")]
		[SerializeField]
		private int _rank;

		[Header("パフォーマンスの補正値")]
		[SerializeField]
		private int _performanceRate;

		[Header("テクニックの補正値")]
		[SerializeField]
		private int _technicRate;

		[Header("ビジュアルの補正値")]
		[SerializeField]
		private int _visualRate;

		[Header("リーダスキルレベル")]
		[SerializeField]
		private int _leaderSkillLevel;

		[Header("楽曲タイプボーナス倍率上昇")]
		[SerializeField]
		private int _musicTypeBonusRate;

		[Header("得意楽曲ボーナス倍率上昇")]
		[SerializeField]
		private int _musicTagBonusRate;

		public int Group => _group;

		public int Rank => _rank;

		public int PerformanceRate => _performanceRate;

		public int TechnicRate => _technicRate;

		public int VisualRate => _visualRate;

		public int LeaderSkillLevel => _leaderSkillLevel;

		public long BPMusicTypeBonus => _musicTypeBonusRate;

		public long BPTagBonus => _musicTagBonusRate;

		public int CompareTo(MasterMemberCardRank other)
		{
			int rank = _rank;
			int rank2 = other._rank;
			return (rank != rank2) ? ((rank > rank2) ? 1 : (-1)) : 0;
		}
	}
}
