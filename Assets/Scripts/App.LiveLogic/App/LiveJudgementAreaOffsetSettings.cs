using System.Collections.Generic;
using FTLiveSimulator;
using Fwk.Utility;
using UnityEngine;

namespace App
{
	public sealed class LiveJudgementAreaOffsetSettings : IReadOnlyJudgementAreaOffsetSettings
	{
		public IReadOnlyDictionary<JudgementAreaOffsetType, Vector2> JudgementAreaOffsetDictionary { get; }

		public float SlideOffsetMinNoteLaneWidth { get; }

		public float SlideOffsetMaxNoteLaneWidth { get; }

		public Vector2 GetJudgementAreaOffset(JudgementAreaOffsetType judgementAreaOffsetType, float noteLaneWidth)
		{
			float x;
			float y;
			if (judgementAreaOffsetType == JudgementAreaOffsetType.Slide)
			{
				float num = SlideOffsetMinNoteLaneWidth;
				float num2 = SlideOffsetMaxNoteLaneWidth;
				float t = ((num == num2) ? 0f : (((noteLaneWidth - num) / (num2 - num) < 0f) ? 0f : ((!((noteLaneWidth - num) / (num2 - num) > 1f)) ? ((noteLaneWidth - num) / (num2 - num)) : 1f)));
				Vector2 vector = JudgementAreaOffsetDictionary[JudgementAreaOffsetType.SlideMin];
				Vector2 vector2 = JudgementAreaOffsetDictionary[JudgementAreaOffsetType.SlideMax];
				x = MathUtility.EarlyFloatLerp(vector.x, vector2.x, t);
				y = vector.y;
			}
			else
			{
				Vector2 vector3 = JudgementAreaOffsetDictionary[judgementAreaOffsetType];
				float x2 = vector3.x;
				y = vector3.y;
				x = x2;
			}
			return new Vector2
			{
				x = x,
				y = y
			};
		}

		public LiveJudgementAreaOffsetSettings(IReadOnlyDictionary<JudgementAreaOffsetType, Vector2> judgementAreaOffsetDictionary, float slideOffsetMinNoteLaneWidth, float slideOffsetMaxNoteLaneWidth)
		{
			JudgementAreaOffsetDictionary = judgementAreaOffsetDictionary;
			SlideOffsetMinNoteLaneWidth = slideOffsetMinNoteLaneWidth;
			SlideOffsetMaxNoteLaneWidth = slideOffsetMaxNoteLaneWidth;
		}
	}
}
