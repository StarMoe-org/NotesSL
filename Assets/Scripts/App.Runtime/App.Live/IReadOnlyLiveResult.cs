using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Skill;
using FTLiveSimulator;

namespace App.Live
{
	public interface IReadOnlyLiveResult
	{
		int SoloScore { get; }

		int MaxCombo { get; }

		(int miss, int bad, int good, int great, int perfect, int just) JudgementCountTuple { get; }

		bool IsFullCombo { get; }

		bool IsAllPerfect { get; }

		int Life { get; }

		IReadOnlyDictionary<NoteSimulateJudgement, IReadOnlyDictionary<NoteSimulateJudgementTiming, int>> JudgementTimingCountDictionary { get; }

		int DeckTotalPower { get; }
	}
}
