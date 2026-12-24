using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SkipSlideComboNote : SlideComboNote
	{
		public SkipSlideComboNote(int id, IReadOnlyList<int> lineIdList, int musicScoreLaneCount, float laneStart, float laneEnd, IReadOnlyMusicScorePosition pos, ILineBeginNote lineBeginNote, ILineEndNote lineEndNote, JudgementAreaOffsetType offsetType)
			: base(id, lineIdList, musicScoreLaneCount, laneStart, laneEnd, pos, lineBeginNote, lineEndNote, offsetType)
		{
			NoteOperateType = NoteOperateType.ComboSkip;
		}
	}
}
