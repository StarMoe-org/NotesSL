using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface ILineBeginNote : INote, IEquatable<INote>
	{
		IReadOnlyList<INote> ViewNoteList { get; }

		void AddCombo(SlideComboNote combo);

		void AddConnection(ConnectionNote connection);

		void AddHidden(HiddenNote hiddenNote);

		void AddEndNote(ILineEndNote lineEndNote);
	}
}
