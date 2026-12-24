using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public class SimulatorStatus : IReadOnlySimulatorStatus
	{
		[CompilerGenerated]
		private readonly IReadOnlyMusicScore CurrentMusicScore__BackingField;

		public IReadOnlyMusicScorePosition CurrentPosition { get; }

		public IReadOnlyComboParameter ComboParameter { get; }

		public IReadOnlyDictionary<int, INoteSimulateResult> NoteSimulateResultDictionary { get; }

		public IReadOnlyDictionary<int, INoteLineState> NoteLineStateDictionary { get; }

		public IReadOnlyList<IFeverSimulateResult> FeverSimulateResultList { get; }

		public bool FinishedAllNoteUpdate { get; private set; }

		internal void SetFinishedAllNoteUpdate(bool value)
		{
			FinishedAllNoteUpdate = value;
		}

		public SimulatorStatus(IReadOnlyMusicScore currentMusicScore, IReadOnlyMusicScorePosition currentPosition, IReadOnlyComboParameter comboParameter, IReadOnlyDictionary<int, INoteSimulateResult> noteSimulateResultDictionary, IReadOnlyDictionary<int, INoteLineState> noteLineStateDictionary, IReadOnlyList<IFeverSimulateResult> feverSimulateResultList)
		{
			CurrentMusicScore__BackingField = currentMusicScore;
			CurrentPosition = currentPosition;
			ComboParameter = comboParameter;
			NoteSimulateResultDictionary = noteSimulateResultDictionary;
			NoteLineStateDictionary = noteLineStateDictionary;
			FeverSimulateResultList = feverSimulateResultList;
		}
	}
}
