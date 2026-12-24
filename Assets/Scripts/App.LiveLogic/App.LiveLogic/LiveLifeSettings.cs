using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public sealed class LiveLifeSettings : IReadOnlyLifeSettings
	{
		public int BaseLife { get; }

		public int DangerLife { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, int> JudgementDamageDictionary { get; }

		public LiveLifeSettings(int baseLife, int dangerLife, IReadOnlyDictionary<NoteSimulateJudgement, int> judgementDamageDictionary)
		{
			JudgementDamageDictionary = judgementDamageDictionary;
			BaseLife = baseLife;
			DangerLife = dangerLife;
		}
	}
}
