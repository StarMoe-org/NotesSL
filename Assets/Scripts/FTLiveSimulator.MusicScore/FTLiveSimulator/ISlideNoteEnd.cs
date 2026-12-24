using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface ISlideNoteEnd : ILineEndNote, INote, IEquatable<INote>
	{
		IReadOnlyList<INote> ComboNoteList { get; }
	}
}
