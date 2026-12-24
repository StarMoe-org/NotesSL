using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface INoteLine
	{
		int LineId { get; }

		NoteLineType LineType { get; }

		int LaneStart { get; }

		int LaneEnd { get; }

		ILineBeginNote StartNote { get; }

		ILineEndNote EndNote { get; }

		IReadOnlyMusicScorePosition StartPosition { get; }

		IReadOnlyMusicScorePosition EndPosition { get; }

		IReadOnlyList<INote> NoteSortedList { get; }

		IReadOnlyList<INote> ViewNoteSortedList { get; }

		IReadOnlyList<INoteLineConnectUnit> LineConnectUnitSortedList { get; }
	}
}
