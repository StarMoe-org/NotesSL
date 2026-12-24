using System;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardLevel : MasterDataModel<long>
	{
		[Header("レベルテーブルを1つのグループにまとめたグループID")]
		[SerializeField]
		private int _group;

		[Header("レベル")]
		[SerializeField]
		private int _level;

		[Header("レベルに到達するのに必要な経験値（累積値）")]
		[SerializeField]
		private int _exp;

		[Header("パフォーマンスの補正値")]
		[SerializeField]
		private int _performanceRate;

		[Header("テクニックの補正値")]
		[SerializeField]
		private int _technicRate;

		[Header("ビジュアルの補正値")]
		[SerializeField]
		private int _visualRate;

		public int Group => _group;

		public int Level => _level;

		public int Exp => _exp;

		public int PerformanceRate => _performanceRate;

		public int TechnicRate => _technicRate;

		public int VisualRate => _visualRate;
	}
}
