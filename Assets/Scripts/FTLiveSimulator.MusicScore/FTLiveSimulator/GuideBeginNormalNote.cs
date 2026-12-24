using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideBeginNormalNote : GuideBeginNote
	{
		public GuideBeginNormalNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList)
			: base(id, pos, noteInfoData, lineIdList)
		{
		}
	}
}
