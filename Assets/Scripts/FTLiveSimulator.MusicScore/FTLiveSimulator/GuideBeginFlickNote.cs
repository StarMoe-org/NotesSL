using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideBeginFlickNote : GuideBeginNote
	{
		public GuideBeginFlickNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList)
			: base(id, pos, noteInfoData, lineIdList)
		{
		}
	}
}
