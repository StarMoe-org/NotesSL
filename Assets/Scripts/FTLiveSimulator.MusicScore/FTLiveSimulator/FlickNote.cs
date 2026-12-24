using System;

namespace FTLiveSimulator
{
	public class FlickNote : NoteBase
	{
		public FlickNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, Array.Empty<int>(), offsetType)
		{
		}
	}
}
