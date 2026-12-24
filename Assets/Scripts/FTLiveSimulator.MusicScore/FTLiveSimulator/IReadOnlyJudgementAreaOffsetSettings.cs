using System.Collections.Generic;
using UnityEngine;

namespace FTLiveSimulator
{
	public interface IReadOnlyJudgementAreaOffsetSettings
	{
		IReadOnlyDictionary<JudgementAreaOffsetType, Vector2> JudgementAreaOffsetDictionary { get; }

		float SlideOffsetMinNoteLaneWidth { get; }

		float SlideOffsetMaxNoteLaneWidth { get; }

		Vector2 GetJudgementAreaOffset(JudgementAreaOffsetType judgementAreaOffsetType, float noteLaneWidth);
	}
}
