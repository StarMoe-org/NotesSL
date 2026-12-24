using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideBeginNote : NoteBase, ILineBeginNote, INote, IEquatable<INote>
	{
		private readonly List<INote> _viewNoteList = new List<INote>(8);

		private readonly List<ILineEndNote> _endNoteList = new List<ILineEndNote>(3);

		private readonly List<SlideComboNote> _comboNoteList = new List<SlideComboNote>(8);

		private readonly List<ConnectionNote> _connectNoteList = new List<ConnectionNote>(8);

		private readonly List<HiddenNote> _hiddenNoteList = new List<HiddenNote>(8);

		public IReadOnlyList<INote> ViewNoteList => _viewNoteList;

		public IReadOnlyList<INote> ComboNoteList => _comboNoteList;

		public SlideBeginNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}

		public void AddCombo(SlideComboNote combo)
		{
			_comboNoteList.Add(combo);
		}

		public void AddConnection(ConnectionNote connection)
		{
			_connectNoteList.Add(connection);
			_viewNoteList.Add(connection);
			connection.SetBeginNote(this);
		}

		public void AddHidden(HiddenNote hiddenNote)
		{
			_hiddenNoteList.Add(hiddenNote);
			_viewNoteList.Add(hiddenNote);
		}

		public void AddEndNote(ILineEndNote lineEndNote)
		{
			_viewNoteList.Add(lineEndNote);
			_endNoteList.Add(lineEndNote);
			foreach (ConnectionNote connectNote in _connectNoteList)
			{
				connectNote.SetEndNote(lineEndNote);
			}
		}
	}
}
