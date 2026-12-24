using System;
using Cpp2CS;

namespace FTLiveSimulator
{
	public class NoteBeforePlayingTimeGetter : INoteBeforePlayingTimeGetter
	{
		private float _bpmRatio = 1f;

		public int NoteBeforePlayingTimeMsOffset { get; private set; }

		public NoteBeforePlayingTimeGetter(IReadOnlyNoteSettings noteSettings)
		{
			int noteDisplayOffsetTimeMs = GetNoteDisplayOffsetTimeMs(noteSettings);
			float bpmRatio = _bpmRatio;
			int num;
			if ((float)Math.Ceiling(bpmRatio * (float)noteDisplayOffsetTimeMs) == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)Math.Ceiling(bpmRatio * (float)noteDisplayOffsetTimeMs);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			NoteBeforePlayingTimeMsOffset = num;
		}

		public static int GetNoteDisplayOffsetTimeMs(IReadOnlyNoteSettings noteSettings)
		{
			float minNoteSpeed = noteSettings.MinNoteSpeed;
			float maxNoteSpeed = noteSettings.MaxNoteSpeed;
			float minNoteDisplaySpeed = noteSettings.MinNoteDisplaySpeed;
			float maxNoteDisplaySpeed = noteSettings.MaxNoteDisplaySpeed;
			float noteSpeed = noteSettings.NoteSpeed;
			float num = ((!(noteSpeed - minNoteSpeed < 0f)) ? (noteSpeed - minNoteSpeed) : 0f) / (maxNoteSpeed - minNoteSpeed);
			float num2 = NativeImports.powf((!(num < 0f)) ? (1f - ((!(num > 1f)) ? num : 1f)) : 1f, 1.31f);
			float num3 = (float)Math.Ceiling((minNoteDisplaySpeed + (maxNoteDisplaySpeed - minNoteDisplaySpeed) * ((1f - num2 < 0f) ? 0f : ((!(1f - num2 > 1f)) ? (1f - num2) : 1f))) * 1000f);
			int result;
			if (num3 == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num4 = num3;
				result = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return result;
		}
	}
}
