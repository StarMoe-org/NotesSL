using System;

namespace FTLiveSimulator
{
	public class TraceNote : NoteBase
	{
		public TraceNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, Array.Empty<int>(), offsetType)
		{
		}
	}
}
