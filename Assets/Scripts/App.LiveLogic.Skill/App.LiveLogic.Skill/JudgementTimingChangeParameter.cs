using System;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public struct JudgementTimingChangeParameter : IJudgementTimingChangeParameter
	{
		internal Action<INoteSimulateResult> _judgementCallback;

		internal NoteSimulateJudgement _TargetJudgement;

		internal int _AddBeforeJudgeTimeMs;

		internal int _AddAfterJudgeTimeMs;

		public readonly NoteSimulateJudgement TargetJudgement => _TargetJudgement;

		public readonly int AddBeforeJudgeTimeMs => _AddBeforeJudgeTimeMs;

		public readonly int AddAfterJudgeTimeMs => _AddAfterJudgeTimeMs;

		public void OnJudgement(int factorId, INoteSimulateResult result)
		{
			_judgementCallback?.Invoke(result);
		}
	}
}
