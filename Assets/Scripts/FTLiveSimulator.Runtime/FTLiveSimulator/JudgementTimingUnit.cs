using System;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class JudgementTimingUnit : IJudgementTimingUnit
	{
		private readonly IJudgementTimingUnit _baseUnit;

		[SerializeField]
		internal bool _isEnabled;

		[SerializeField]
		private int _beforeJudgeTimeMs;

		[SerializeField]
		private int _afterJudgeTimeMs;

		public int JudgementPriority => _baseUnit.JudgementPriority;

		public NoteJudgementType JudgementType => _baseUnit.JudgementType;

		public NoteSimulateJudgement Judgement => _baseUnit.Judgement;

		public int BeforeJudgeTimeMs
		{
			get
			{
				if (_isEnabled)
				{
					return _beforeJudgeTimeMs;
				}
				return -1;
			}
		}

		public int DynamicBeforeJudgeTimeMs
		{
			get
			{
				return _beforeJudgeTimeMs;
			}
			set
			{
				_beforeJudgeTimeMs = value;
			}
		}

		public int AfterJudgeTimeMs
		{
			get
			{
				if (_isEnabled)
				{
					return _afterJudgeTimeMs;
				}
				return -1;
			}
		}

		public int DynamicAfterJudgeTimeMs
		{
			get
			{
				return _afterJudgeTimeMs;
			}
			set
			{
				_afterJudgeTimeMs = value;
			}
		}

		public int BaseBeforeJudgeTimeMs => _baseUnit.BeforeJudgeTimeMs;

		public int BaseAfterJudgeTimeMs => _baseUnit.AfterJudgeTimeMs;

		public JudgementTimingUnit(IJudgementTimingUnit baseUnit)
		{
			_baseUnit = baseUnit;
			_isEnabled = true;
			ResetParam();
		}

		public void SetEnabled(bool isEnabled)
		{
			_isEnabled = isEnabled;
		}

		public void ResetParam()
		{
			int beforeJudgeTimeMs = _baseUnit.BeforeJudgeTimeMs;
			IJudgementTimingUnit baseUnit = _baseUnit;
			_beforeJudgeTimeMs = beforeJudgeTimeMs;
			_afterJudgeTimeMs = baseUnit.AfterJudgeTimeMs;
		}
	}
}
