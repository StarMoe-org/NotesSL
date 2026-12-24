using System;
using FTLiveSimulator;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveJudgementParameter : MasterDataModel<long>
	{
		[Header("判定シミュレートの種類")]
		[SerializeField]
		private NoteSimulateJudgement _noteSimulateJudgement;

		[Header("スコア加算率")]
		[SerializeField]
		private int _scorePercent;

		[Header("ダメージ値")]
		[SerializeField]
		private int _damage;

		public NoteSimulateJudgement NoteSimulateJudgement => _noteSimulateJudgement;

		public int ScorePercent => _scorePercent;

		public int Damage => _damage;
	}
}
