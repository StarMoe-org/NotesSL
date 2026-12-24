using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public class SlideComboNote : IComboNote, INote, IEquatable<INote>
	{
		private int _LaneStartIndex;

		private int _LaneEndIndex;

		[CompilerGenerated]
		private IFever Fever__BackingField;

		[CompilerGenerated]
		private readonly int ParentNoteId__BackingField;

		[CompilerGenerated]
		private readonly ILineBeginNote LineBeginNote__BackingField;

		[CompilerGenerated]
		private readonly ILineEndNote LineEndNote__BackingField;

		public int Id { get; }

		public IReadOnlyMusicScorePosition MusicScorePosition { get; }

		public int MusicScoreLaneCount { get; }

		public int LaneStartIndex => _LaneStartIndex;

		public int LaneEndIndex => _LaneEndIndex;

		public float LaneStartFloat { get; }

		public float LaneEndFloat { get; }

		public float Width { get; }

		public NoteOperateType NoteOperateType { get; protected set; }

		public bool SlideAlong { get; }

		public bool IsCritical { get; }

		public IFever Fever
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				Fever__BackingField = value;
			}
		}

		public NoteDirection Direction { get; }

		public IReadOnlyList<int> LineIdList { get; }

		public NoteLineEaseType LineEaseType { get; }

		public NoteLineEaseType LineEaseTypeR { get; }

		public int PairNoteId { get; }

		public bool ContainsPairNote { get; }

		public JudgementAreaOffsetType JudgementAreaOffsetType { get; }

		public SlideComboNote(int id, IReadOnlyList<int> lineIdList, int musicScoreLaneCount, float laneStart, float laneEnd, IReadOnlyMusicScorePosition pos, ILineBeginNote lineBeginNote, ILineEndNote lineEndNote, JudgementAreaOffsetType offsetType)
		{
			Id = id;
			LineIdList = lineIdList;
			MusicScorePosition = pos;
			MusicScoreLaneCount = musicScoreLaneCount;
			int laneStartIndex;
			if ((float)Math.Floor(laneStart) == float.PositiveInfinity)
			{
				laneStartIndex = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(laneStart);
				laneStartIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			_LaneStartIndex = laneStartIndex;
			NoteOperateType = NoteOperateType.Combo;
			LaneStartFloat = laneStart;
			LaneEndFloat = laneEnd;
			IsCritical = false;
			Direction = NoteDirection.Normal;
			LineEaseType = NoteLineEaseType.Linear;
			LineEaseTypeR = NoteLineEaseType.Linear;
			ParentNoteId__BackingField = 0;
			PairNoteId = 0;
			ContainsPairNote = false;
			int laneEndIndex;
			if ((float)Math.Ceiling(laneEnd) == float.PositiveInfinity)
			{
				laneEndIndex = int.MinValue;
			}
			else
			{
				float num2 = (float)Math.Ceiling(laneEnd);
				laneEndIndex = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			_LaneEndIndex = laneEndIndex;
			Width = laneEnd - laneStart + 1f;
			JudgementAreaOffsetType = offsetType;
			LineBeginNote__BackingField = lineBeginNote;
			LineEndNote__BackingField = lineEndNote;
		}
	}
}
