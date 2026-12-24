using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideBeginTraceNote : SlideBeginNote
	{
		public GuideBeginTraceNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}
	}
}
