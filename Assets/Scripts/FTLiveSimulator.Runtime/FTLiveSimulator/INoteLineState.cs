using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface INoteLineState
	{
		int LineId { get; }

		INoteLine Line { get; }

		NoteLineSimulateState State { get; }

		bool Enabled { get; }

		bool Missed { get; }

		IReadOnlyDictionary<int, INoteSimulateResult> NoteResultDictionary { get; }

		IReadOnlyList<INote> NoteSortedList { get; }

		IReadOnlyList<INoteLineConnectUnit> LineConnectUnitSortedList { get; }

		bool IsPressed(int currentTimeMs);
	}
}
