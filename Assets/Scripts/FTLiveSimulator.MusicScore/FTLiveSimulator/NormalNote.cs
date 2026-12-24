using System;

namespace FTLiveSimulator
{
	public class NormalNote : NoteBase
	{
		public NormalNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, Array.Empty<int>(), offsetType)
		{
		}
	}
}
