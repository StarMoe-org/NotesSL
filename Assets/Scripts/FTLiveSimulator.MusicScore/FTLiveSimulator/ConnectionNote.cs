using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public class ConnectionNote : NoteBase, ILineConnectionNote, INote, IEquatable<INote>
	{
		[CompilerGenerated]
		private ILineBeginNote LineBeginNote__BackingField;

		[CompilerGenerated]
		private ILineEndNote LineEndNote__BackingField;

		private ILineBeginNote LineBeginNote
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				LineBeginNote__BackingField = value;
			}
		}

		private ILineEndNote LineEndNote
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				LineEndNote__BackingField = value;
			}
		}

		public void SetBeginNote(ILineBeginNote beginNote)
		{
			LineBeginNote = beginNote;
		}

		public void SetEndNote(ILineEndNote endNote)
		{
			LineEndNote = endNote;
		}

		public ConnectionNote(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: base(id, pos, noteInfoData, lineIdList, offsetType)
		{
		}

		public void UpdateLane(float laneStart, float laneEnd)
		{
			int laneStartIndex;
			if ((float)Math.Floor(laneStart) == float.PositiveInfinity)
			{
				laneStartIndex = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(laneStart);
				laneStartIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			_laneStartIndex = laneStartIndex;
			_laneStartFloat = laneStart;
			_laneEndFloat = laneEnd;
			int laneEndIndex;
			if ((float)Math.Ceiling(laneEnd) == float.PositiveInfinity)
			{
				laneEndIndex = int.MinValue;
			}
			else
			{
				float num2 = (float)Math.Ceiling(laneEnd);
				laneEndIndex = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			_laneEndIndex = laneEndIndex;
			_width = laneEnd - laneStart + 1f;
		}
	}
}
