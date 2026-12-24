using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public sealed class NoteInfoData : INoteInfoData
	{
		private List<int> _lineIndexList;

		[CompilerGenerated]
		private int LineIndex__BackingField;

		public int Bar { get; }

		public int Rhythm { get; }

		public int RhythmicUnit { get; }

		public float BarProgress { get; }

		public int MusicScoreLaneCount { get; }

		public int LaneIndex { get; }

		public float LaneIndexFloat { get; }

		public IReadOnlyList<int> LineIndexList => _lineIndexList;

		private int LineIndex
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				LineIndex__BackingField = value;
			}
		}

		public NoteOperateType OperateType { get; private set; }

		public NoteDirection NoteDirection { get; private set; }

		public NoteLineEaseType NoteLineEaseType { get; private set; }

		public NoteLineEaseType NoteLineEaseTypeR { get; private set; }

		public int Width { get; }

		public float WidthFloat { get; }

		public bool IsCritical { get; private set; }

		public bool SlideAlong { get; private set; }

		public void Update(NoteOperateType operateType, bool slideAlong, bool isCritical, NoteLineEaseType noteLineEaseType, NoteDirection noteDirection, int lineIndex = -1)
		{
			OperateType = operateType;
			if (!slideAlong)
			{
				if (isCritical)
				{
					goto IL_0057;
				}
			}
			else
			{
				SlideAlong = true;
				if (isCritical)
				{
					goto IL_0057;
				}
			}
			if (noteLineEaseType != NoteLineEaseType.Linear)
			{
				goto IL_00a3;
			}
			IL_00bd:
			if (noteDirection != NoteDirection.Normal)
			{
				NoteDirection = noteDirection;
			}
			if ((uint)lineIndex >> 31 << 31 == 0)
			{
				_lineIndexList.Add(lineIndex);
			}
			return;
			IL_00a3:
			NoteLineEaseType = noteLineEaseType;
			NoteLineEaseTypeR = noteLineEaseType;
			goto IL_00bd;
			IL_0057:
			IsCritical = true;
			if (noteLineEaseType == NoteLineEaseType.Linear)
			{
				goto IL_00bd;
			}
			goto IL_00a3;
		}

		public NoteInfoData(int bar, int rhythm, int rhythmicUnit, float barProgress, int musicScoreLaneCount, int laneIndex, float laneIndexFloat, int width, float widthFloat, NoteOperateType operateType, bool slideAlong = false, bool isCritical = false, NoteDirection noteDirection = NoteDirection.Normal, NoteLineEaseType noteLineEaseType = NoteLineEaseType.Linear, NoteLineEaseType noteLineEaseTypeR = NoteLineEaseType.Linear, int lineIndex = -1)
		{
			Bar = bar;
			Rhythm = rhythm;
			RhythmicUnit = rhythmicUnit;
			BarProgress = barProgress;
			MusicScoreLaneCount = musicScoreLaneCount;
			LaneIndex = laneIndex;
			LaneIndexFloat = laneIndexFloat;
			LineIndex = lineIndex;
			_lineIndexList = (((uint)lineIndex >> 31 << 31 != 0) ? new List<int>(0) : new List<int> { lineIndex });
			NoteLineEaseTypeR = noteLineEaseTypeR;
			Width = width;
			SlideAlong = slideAlong;
			WidthFloat = widthFloat;
			IsCritical = isCritical;
			OperateType = operateType;
			NoteDirection = noteDirection;
			NoteLineEaseType = noteLineEaseType;
		}
	}
}
