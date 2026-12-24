using FTLiveSimulator;

namespace App.Live.GameView
{
	public static class NoteRhythmClassifier
	{
		public static NoteRhythmType Classify(NoteOperateType operateType, int rhythm)
		{
			if (IsTarget(operateType))
			{
				if ((uint)((int)((((uint)(rhythm * -286331153) >> 5) + 4473924) & 0x7FFFFFF) | ((((rhythm & 0x1F) * 15) & 0x1F) << 27)) >= 8947849u)
				{
					return ((uint)((int)((((uint)(rhythm * -286331153) >> 4) + 8947848) & 0xFFFFFFF) | ((((rhythm & 0xF) * 15) & 0xF) << 28)) >= 17895697u) ? NoteRhythmType.Other : NoteRhythmType.Eighth;
				}
				return NoteRhythmType.Quarter;
			}
			return NoteRhythmType.None;
		}

		private static bool IsTarget(NoteOperateType operateType)
		{
			return (((operateType <= NoteOperateType.SlideBegin) ? (((operateType == NoteOperateType.Normal || operateType == NoteOperateType.SlideBegin) ? 1 : 0) & 1) : ((((((uint)operateType >> 1) & 0x3FFFFFFF) << 1 == 40) ? 1 : 0) & 1)) & 0xFF) != 0;
		}
	}
}
