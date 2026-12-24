using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic
{
	public class AssistLiveSettings : IReadOnlyAssistLiveSettings
	{
		public bool IsEnableAssistLive { get; }

		public int AssistGaugeMax { get; }

		public int AssistLevelMax { get; }

		public int AssistLevelDownCount { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, int> AssistPointDictionary { get; }

		public int InitAssistLevel { get; }

		public int InitAssistPoint { get; }

		public IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>[] JudgementParameterDictionaryArray { get; }

		public int AssistScorePercent { get; }

		public IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[] OffsetDictionaryArray { get; }

		public float SlideOffsetMinNoteLaneWidth { get; }

		public float SlideOffsetMaxNoteLaneWidth { get; }

		public bool IsFixAssistLevel { get; }

		public int FixedAssistLevel { get; }

		public bool IsFixedMaxByOption { get; }

		public bool ShouldSaveAssistProgress { get; }

		public AssistLiveSettings(bool isEnableAssistLive = true, int assistGaugeMax = 100, int assistLevelMax = 5, int assistLevelDownCount = 5, int initAssistLevel = 0, int initAssistPoint = 0, IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>[] judgementParameterDictionaryArray = null, int greatPoint = 25, int goodPoint = 60, int badPoint = 80, int missPoint = 100, int assistScorePercent = 80, IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[] offsetDictionaryArray = null, float slideOffsetMinNoteLaneWidth = 4f, float slideOffsetMaxNoteLaneWidth = 5f, bool isFixAssistLevel = false, int fixedAssistLevel = 0, bool isFixedMaxByOption = false, bool shouldSaveAssistProgress = true)
		{
			IsEnableAssistLive = isEnableAssistLive;
			AssistGaugeMax = assistGaugeMax;
			AssistLevelMax = assistLevelMax;
			AssistLevelDownCount = assistLevelDownCount;
			InitAssistLevel = initAssistLevel;
			InitAssistPoint = initAssistPoint;
			AssistPointDictionary = new Dictionary<NoteSimulateJudgement, int>
			{
				{
					NoteSimulateJudgement.Great,
					greatPoint
				},
				{
					NoteSimulateJudgement.Good,
					goodPoint
				},
				{
					NoteSimulateJudgement.Bad,
					badPoint
				},
				{
					NoteSimulateJudgement.Miss,
					missPoint
				}
			};
			JudgementParameterDictionaryArray = judgementParameterDictionaryArray;
			OffsetDictionaryArray = offsetDictionaryArray;
			AssistScorePercent = assistScorePercent;
			SlideOffsetMinNoteLaneWidth = slideOffsetMinNoteLaneWidth;
			SlideOffsetMaxNoteLaneWidth = slideOffsetMaxNoteLaneWidth;
			IsFixAssistLevel = isFixAssistLevel;
			FixedAssistLevel = fixedAssistLevel;
			IsFixedMaxByOption = isFixedMaxByOption;
			ShouldSaveAssistProgress = shouldSaveAssistProgress;
		}
	}
}
