using System;
using System.Collections.Generic;
using App.LiveBase;
using UnityEngine;

namespace App.LiveLogic.Gekisou
{
	[Serializable]
	public class GekisouRangeState : IReadOnlyGekisouRangeState
	{
		[SerializeField]
		private LuckScore _luckScore;

		public IReadOnlyGekisouRange GekisouRange { get; }

		public GekisouRangeSimulateState SimulateState { get; set; }

		public int TimeToGekisouRangeMs { get; set; }

		public bool IsAllPerfect { get; set; }

		public int JudgedNoteCount { get; set; }

		public int NotJudgedNoteCount { get; set; }

		public int PerfectJudgedNoteCount { get; set; }

		public int JustJudgedNoteCount { get; set; }

		public int RawJustJudgementCount { get; set; }

		public int CumulativeLevelBaseJustCount { get; set; }

		public int GreatGraterJudgedNoteCount { get; set; }

		public LuckScore LuckScore => _luckScore;

		public int Combo { get; set; }

		public int MaxCombo { get; set; }

		public int StartTimingScore { get; set; }

		public int EndTimingScore { get; set; }

		public int Score
		{
			get
			{
				int num = StartTimingScore;
				return EndTimingScore - num;
			}
		}

		public int LastJustJudgedNoteTimeMs { get; set; } = -1;

		public int LastComboJudgedNoteTimeMs { get; set; } = -1;

		private readonly List<int> _lastUpdateJudgedNoteTimeMsList = new List<int>();

		private readonly List<int> _lastUpdateComboBeforeJudgementList = new List<int>();

		private readonly List<int> _lastUpdateComboAfterJudgementList = new List<int>();

		public bool HasTapInput { get; set; }

		public GekisouRangeState(IReadOnlyGekisouRange gekisouRange)
		{
			GekisouRange = gekisouRange;
			SimulateState = GekisouRangeSimulateState.Wait;
			IsAllPerfect = true;
			_luckScore = new LuckScore();
		}

		public void ClearLastUpdateJudgements()
		{
			List<int> lastUpdateJudgedNoteTimeMsList = _lastUpdateJudgedNoteTimeMsList;
			List<int> lastUpdateComboBeforeJudgementList = _lastUpdateComboBeforeJudgementList;
			lastUpdateJudgedNoteTimeMsList.Clear();
			List<int> lastUpdateComboAfterJudgementList = _lastUpdateComboAfterJudgementList;
			lastUpdateComboBeforeJudgementList.Clear();
			lastUpdateComboAfterJudgementList.Clear();
		}

		public void AddLastUpdateJudgement(int noteTimeMs, int comboBeforeJudgement, int comboAfterJudgement)
		{
			_lastUpdateJudgedNoteTimeMsList.Add(noteTimeMs);
			_lastUpdateComboBeforeJudgementList.Add(comboBeforeJudgement);
			_lastUpdateComboAfterJudgementList.Add(comboAfterJudgement);
		}

		public bool TryGetComboReachedNoteTimeMsInLastUpdate(int threshold, out int noteTimeMs)
		{
			List<int> lastUpdateComboAfterJudgementList = _lastUpdateComboAfterJudgementList;
			noteTimeMs = -1;
			int count = lastUpdateComboAfterJudgementList.Count;
			if (count != 0)
			{
				if (lastUpdateComboAfterJudgementList[count + -1] >= threshold)
				{
					int num = count + -1;
					while (num >= 1 && _lastUpdateComboAfterJudgementList[num + -1] >= threshold)
					{
						num += -1;
					}
					if (_lastUpdateComboBeforeJudgementList[num] >= threshold)
					{
						return false;
					}
					noteTimeMs = _lastUpdateJudgedNoteTimeMsList[num];
					return true;
				}
				return false;
			}
			return false;
		}
	}
}
