using System;
using App.LiveBase;
using FTLiveSimulator;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouLuckBasePoint : MasterDataModel<long>, IUniqueKey<(NoteCategory, NoteSimulateJudgement)>
	{
		[Header("ノーツのカテゴリ")]
		[SerializeField]
		private NoteCategory _noteCategory;

		[Header("判定")]
		[SerializeField]
		private NoteSimulateJudgement _noteSimulateJudgement;

		[Header("ウェイト")]
		[SerializeField]
		private int _weight;

		[Header("基礎ポイント獲得量")]
		[SerializeField]
		private int _basePoint;

		public NoteCategory NoteCategory => _noteCategory;

		public NoteSimulateJudgement NoteSimulateJudgement => _noteSimulateJudgement;

		public int Weight => _weight;

		public int BasePoint => _basePoint;

		public (NoteCategory, NoteSimulateJudgement) Key
		{
			get
			{
				NoteCategory noteCategory = _noteCategory;
				NoteSimulateJudgement noteSimulateJudgement = _noteSimulateJudgement;
				(NoteCategory, NoteSimulateJudgement) tuple = default;
				return (noteCategory, noteSimulateJudgement);
			}
		}
	}
}
