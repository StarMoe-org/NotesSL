using System;
using FTLiveSimulator;

namespace App.Live.GameView
{
	public static class LiveNoteLineViewUtility
	{
		public static (float start, float end) CalculateSegmentVisibleRange(float beginProgress, float endProgress, float clampedBeginProgress, float clampedEndProgress)
		{
			float item;
			float item2;
			if (Math.Abs(endProgress - beginProgress) < 1E-06f)
			{
				item = 0f;
				item2 = 1f;
			}
			else
			{
				float num = (((clampedBeginProgress - beginProgress) / (endProgress - beginProgress) < 0f) ? 0f : ((!((clampedBeginProgress - beginProgress) / (endProgress - beginProgress) > 1f)) ? ((clampedBeginProgress - beginProgress) / (endProgress - beginProgress)) : 1f));
				item2 = (((clampedEndProgress - beginProgress) / (endProgress - beginProgress) < 0f) ? 0f : ((!((clampedEndProgress - beginProgress) / (endProgress - beginProgress) > 1f)) ? ((clampedEndProgress - beginProgress) / (endProgress - beginProgress)) : 1f));
				item = num;
			}
			(float, float) tuple = default;
			return (start: item, end: item2);
		}

		public static float CalculateSegmentScreenProgressSpan(float beginProgress, float endProgress)
		{
			float num = 1f;
			uint num2 = (uint)BitConverter.SingleToInt32Bits(beginProgress);
			uint num3 = (uint)BitConverter.SingleToInt32Bits(num);
			return ((beginProgress == num) ? BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num2)) : ((!(beginProgress < num)) ? num : beginProgress)))))) - ((endProgress < 0f) ? 0f : ((!(endProgress > 1f)) ? endProgress : 1f));
		}

		public static int CalculateMinSplitCount(float progressDiff, int minSplitCount)
		{
			if (progressDiff >= 0.1f)
			{
				return minSplitCount;
			}
			return 2;
		}

		public static int EstimateSegmentSplitCount(int baseSplit, float progressDiff, int minSplitCount)
		{
			int num = CalculateMinSplitCount(progressDiff, minSplitCount);
			if (progressDiff < 1f)
			{
				float num2 = (float)Math.Ceiling((float)baseSplit * progressDiff);
				int num3;
				if (num2 == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = num2;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int num5 = num3;
				return (num <= num5) ? num5 : num;
			}
			return baseSplit;
		}

		public static float CalculateUnitNoteProgress(float noteStateProgress, bool isJudged, int currentTimeMs, int noteTimeMs, int noteDisplayOffsetMs)
		{
			float num = (float)(currentTimeMs - noteTimeMs + noteDisplayOffsetMs) / (float)noteDisplayOffsetMs;
			if (isJudged)
			{
				return num;
			}
			return (!(num < 0f)) ? noteStateProgress : num;
		}

		public static float CalculateConnectUnitProgress(int beginTimeMs, int endTimeMs, int currentTimeMs)
		{
			if (endTimeMs == beginTimeMs)
			{
				return 1f;
			}
			return (float)(currentTimeMs - beginTimeMs) / (float)(endTimeMs - beginTimeMs);
		}

		public static LiveNoteLineViewType ConvertToLiveNoteLineViewType(INote beginNote)
		{
			NoteOperateType noteOperateType = beginNote.NoteOperateType;
			if (noteOperateType > NoteOperateType.SlideBeginTrace)
			{
				if ((noteOperateType | (NoteOperateType)2) == NoteOperateType.HiddenSlideEnd)
				{
					return LiveNoteLineViewType.Slide;
				}
				if ((uint)(noteOperateType + -106) > 4294967289u)
				{
					return LiveNoteLineViewType.Guide;
				}
			}
			else if ((uint)noteOperateType <= 61u && (((((ulong)(1L << (int)noteOperateType) >> 20) & 1L) << 20) | ((((ulong)(1L << (int)noteOperateType) >> 41) & 1L) << 41) | ((((ulong)(1L << (int)noteOperateType) >> 61) & 1L) << 61)) != 0L)
			{
				return LiveNoteLineViewType.Slide;
			}
			return LiveNoteLineViewType.None;
		}
	}
}
