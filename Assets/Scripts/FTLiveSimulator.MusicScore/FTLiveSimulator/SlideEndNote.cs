using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideEndNote : NoteBase, ISlideNoteEnd, ILineEndNote, INote, IEquatable<INote>
	{
		private readonly List<ILineBeginNote> _beginList = new List<ILineBeginNote>(3);

		private readonly List<INote> _comboList = new List<INote>(128);

		public IReadOnlyList<INote> ComboNoteList => _comboList;

		public SlideEndNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}

		public void AddBeginNote(SlideBeginNote slideBeginNote)
		{
			_beginList.Add(slideBeginNote);
			_comboList.AddRange((List<SlideComboNote>)slideBeginNote.ComboNoteList);
		}
	}
}
