using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideEndNote : NoteBase, ILineEndNote, INote, IEquatable<INote>
	{
		public GuideEndNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}
	}
}
