using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class HiddenNote : NoteBase
	{
		public HiddenNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList)
			: base(id, pos, noteInfoData, lineIdList, JudgementAreaOffsetType.Default)
		{
		}
	}
}
