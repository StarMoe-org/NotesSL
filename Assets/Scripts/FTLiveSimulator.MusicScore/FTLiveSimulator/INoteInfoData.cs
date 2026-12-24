using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface INoteInfoData
	{
		int Bar { get; }

		int Rhythm { get; }

		int RhythmicUnit { get; }

		float BarProgress { get; }

		int MusicScoreLaneCount { get; }

		int LaneIndex { get; }

		float LaneIndexFloat { get; }

		IReadOnlyList<int> LineIndexList { get; }

		NoteOperateType OperateType { get; }

		NoteDirection NoteDirection { get; }

		NoteLineEaseType NoteLineEaseType { get; }

		NoteLineEaseType NoteLineEaseTypeR { get; }

		int Width { get; }

		float WidthFloat { get; }

		bool IsCritical { get; }

		bool SlideAlong { get; }
	}
}
