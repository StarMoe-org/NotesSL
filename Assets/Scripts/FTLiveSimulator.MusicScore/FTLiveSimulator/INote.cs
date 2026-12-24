using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface INote : IEquatable<INote>
	{
		int Id { get; }

		IReadOnlyMusicScorePosition MusicScorePosition { get; }

		int MusicScoreLaneCount { get; }

		int LaneStartIndex { get; }

		int LaneEndIndex { get; }

		float LaneStartFloat { get; }

		float LaneEndFloat { get; }

		float Width { get; }

		NoteOperateType NoteOperateType { get; }

		bool SlideAlong { get; }

		bool IsCritical { get; }

		NoteDirection Direction { get; }

		IReadOnlyList<int> LineIdList { get; }

		NoteLineEaseType LineEaseType { get; }

		NoteLineEaseType LineEaseTypeR { get; }

		int PairNoteId { get; }

		bool ContainsPairNote { get; }

		JudgementAreaOffsetType JudgementAreaOffsetType { get; }

		bool IEquatable<INote>.Equals(INote note)
		{
			if (note != null)
			{
				return Id == note.Id;
			}
			return false;
		}
	}
}
