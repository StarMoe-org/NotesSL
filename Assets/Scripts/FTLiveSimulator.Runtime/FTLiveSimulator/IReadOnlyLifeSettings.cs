using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface IReadOnlyLifeSettings
	{
		int BaseLife { get; }

		int DangerLife { get; }

		IReadOnlyDictionary<NoteSimulateJudgement, int> JudgementDamageDictionary { get; }
	}
}
