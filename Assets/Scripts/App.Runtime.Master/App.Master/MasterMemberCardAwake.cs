using System;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardAwake : MasterDataModel<long>
	{
		[Header("覚醒テーブルを1つのグループにまとめたグループID")]
		[SerializeField]
		private int _group;

		[Header("覚醒回数")]
		[SerializeField]
		private int _awakeCount;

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

		public int AwakeCount => _awakeCount;

		public int PerformanceRate => _performanceRate;

		public int TechnicRate => _technicRate;

		public int VisualRate => _visualRate;
	}
}
