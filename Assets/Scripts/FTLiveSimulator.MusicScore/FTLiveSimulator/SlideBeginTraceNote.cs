using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideBeginTraceNote : SlideBeginNote
	{
		public SlideBeginTraceNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}
	}
}
