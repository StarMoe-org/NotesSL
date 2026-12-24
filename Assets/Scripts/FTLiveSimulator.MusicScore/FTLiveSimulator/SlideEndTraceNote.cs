using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideEndTraceNote : SlideEndNote
	{
		public SlideEndTraceNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}
	}
}
