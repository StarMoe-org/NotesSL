using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public static class SkillConditionNoteJudgementUtility
	{
		private static readonly Dictionary<NoteSimulateJudgement, int> _judgementMap = new Dictionary<NoteSimulateJudgement, int>
		{
			{
				NoteSimulateJudgement.Miss,
				0
			},
			{
				NoteSimulateJudgement.Bad,
				1
			},
			{
				NoteSimulateJudgement.Good,
				2
			},
			{
				NoteSimulateJudgement.Great,
				3
			},
			{
				NoteSimulateJudgement.Perfect,
				4
			},
			{
				NoteSimulateJudgement.Just,
				5
			}
		};

		public static bool GreaterEqual(this NoteSimulateJudgement judgement, NoteSimulateJudgement target)
		{
			return _judgementMap[judgement] <= _judgementMap[target];
		}

		public static bool LessEqual(this NoteSimulateJudgement judgement, NoteSimulateJudgement target)
		{
			return _judgementMap[judgement] >= _judgementMap[target];
		}
	}
}
