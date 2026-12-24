using System;
using FTLiveSimulator;
using UnityEngine;

namespace App
{
	[Serializable]
	public sealed class LiveJudgementTimingUnit : IJudgementTimingUnit
	{
		[SerializeField]
		private int _judgementPriority;

		[SerializeField]
		private NoteJudgementType _judgementType;

		[SerializeField]
		private NoteSimulateJudgement _judgement;

		[SerializeField]
		private int _beforeJudgeTimeMs;

		[SerializeField]
		private int _afterJudgeTimeMs;

		public int JudgementPriority
		{
			get
			{
				return _judgementPriority;
			}
			set
			{
				_judgementPriority = value;
			}
		}

		public NoteJudgementType JudgementType => _judgementType;

		public NoteSimulateJudgement Judgement => _judgement;

		public int BeforeJudgeTimeMs => _beforeJudgeTimeMs;

		public int AfterJudgeTimeMs => _afterJudgeTimeMs;

		public LiveJudgementTimingUnit(int judgementPriority, NoteJudgementType judgementType, NoteSimulateJudgement judgement, int beforeJudgeTimeMs, int afterJudgeTimeMs)
		{
			_judgementPriority = judgementPriority;
			_judgementType = judgementType;
			_judgement = judgement;
			_beforeJudgeTimeMs = beforeJudgeTimeMs;
			_afterJudgeTimeMs = afterJudgeTimeMs;
		}
	}
}
