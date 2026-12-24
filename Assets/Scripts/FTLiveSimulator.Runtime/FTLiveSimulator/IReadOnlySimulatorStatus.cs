using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface IReadOnlySimulatorStatus
	{
		IReadOnlyMusicScorePosition CurrentPosition { get; }

		IReadOnlyDictionary<int, INoteSimulateResult> NoteSimulateResultDictionary { get; }

		IReadOnlyDictionary<int, INoteLineState> NoteLineStateDictionary { get; }

		IReadOnlyList<IFeverSimulateResult> FeverSimulateResultList { get; }

		bool FinishedAllNoteUpdate { get; }
	}
}
