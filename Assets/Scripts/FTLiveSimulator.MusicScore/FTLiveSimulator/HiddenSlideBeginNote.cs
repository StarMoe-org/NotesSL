using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class HiddenSlideBeginNote : SlideBeginNote
	{
		public HiddenSlideBeginNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}
	}
}
