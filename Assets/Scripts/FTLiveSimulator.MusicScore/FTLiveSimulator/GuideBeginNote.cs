using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideBeginNote : NoteBase, ILineBeginNote, INote, IEquatable<INote>
	{
		private readonly List<INote> _viewNoteList = new List<INote>(8);

		private readonly List<ConnectionNote> _connectNoteList = new List<ConnectionNote>(8);

		private readonly List<INote> _hiddenNoteList = new List<INote>(8);

		private readonly List<ILineEndNote> _endNoteList = new List<ILineEndNote>(3);

		public IReadOnlyList<INote> ViewNoteList => _viewNoteList;

		public GuideBeginNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList)
			: base(id, pos, noteInfoData, lineIdList, JudgementAreaOffsetType.Default)
		{
		}

		public void AddCombo(SlideComboNote combo)
		{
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
