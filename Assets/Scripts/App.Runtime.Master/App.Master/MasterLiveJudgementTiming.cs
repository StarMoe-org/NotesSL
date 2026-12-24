using System;
using FTLiveSimulator;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveJudgementTiming : MasterDataModel<long>
	{
		[Header("アシストレベル")]
		[SerializeField]
		private int _assistLevel;

		[Header("判定の優先度")]
		[SerializeField]
		private int _judgementPriority;

		[Header("判定の種類")]
		[SerializeField]
		private NoteJudgementType _noteJudgementType;

		[Header("判定シミュレートの種類")]
		[SerializeField]
		private NoteSimulateJudgement _noteSimulateJudgement;

		[Header("判定のタイミング(前)")]
		[SerializeField]
		private int _beforeMs;

		[Header("判定のタイミング(後)")]
		[SerializeField]
		private int _afterMs;

		public int AssistLevel => _assistLevel;

		public int JudgementPriority => _judgementPriority;

		public NoteJudgementType NoteJudgementType => _noteJudgementType;

		public NoteSimulateJudgement NoteSimulateJudgement => _noteSimulateJudgement;

		public int BeforeMs => _beforeMs;

		public int AfterMs => _afterMs;
	}
}
