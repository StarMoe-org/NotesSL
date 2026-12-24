using UnityEngine;

namespace FTLiveSimulator
{
	public class JudgementAreaOffsetProvider : IJudgementAreaOffsetProvider
	{
		private readonly IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private readonly int _baseLaneCount;

		public JudgementAreaOffsetProvider(IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, int baseLaneCount)
		{
			_judgementAreaOffsetSettings = judgementAreaOffsetSettings;
			_baseLaneCount = baseLaneCount;
		}

		public Vector2 GetJudgementAreaOffset(JudgementAreaOffsetType offsetType, float noteWidth)
		{
			IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings = _judgementAreaOffsetSettings;
			float y;
			float x;
			if (offsetType == JudgementAreaOffsetType.Slide)
			{
				Vector2 judgementAreaOffset = judgementAreaOffsetSettings.GetJudgementAreaOffset(JudgementAreaOffsetType.SlideMin, _baseLaneCount);
				Vector2 judgementAreaOffset2 = _judgementAreaOffsetSettings.GetJudgementAreaOffset(JudgementAreaOffsetType.SlideMax, _baseLaneCount);
				float slideOffsetMinNoteLaneWidth = _judgementAreaOffsetSettings.SlideOffsetMinNoteLaneWidth;
				float slideOffsetMaxNoteLaneWidth = _judgementAreaOffsetSettings.SlideOffsetMaxNoteLaneWidth;
				float num = ((slideOffsetMinNoteLaneWidth != slideOffsetMaxNoteLaneWidth) ? (((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth) < 0f) ? 0f : ((!((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth) > 1f)) ? ((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth)) : 1f)) : 0f);
				float num2 = judgementAreaOffset.x + (judgementAreaOffset2.x - judgementAreaOffset.x) * ((!(num < 0f)) ? num : 0f);
				y = judgementAreaOffset.y;
				x = num2;
			}
			else
			{
				Vector2 judgementAreaOffset3 = judgementAreaOffsetSettings.GetJudgementAreaOffset(offsetType, _baseLaneCount);
				float x2 = judgementAreaOffset3.x;
				y = judgementAreaOffset3.y;
				x = x2;
			}
			return new Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
