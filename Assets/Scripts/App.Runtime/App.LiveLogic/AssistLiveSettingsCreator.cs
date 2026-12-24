using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveBase;
using App.Local;
using App.Master;
using FTLiveSimulator;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	public static class AssistLiveSettingsCreator
	{
		public static IReadOnlyAssistLiveSettings CreateAssistLiveSettings(bool isEnableAssistLive, int timingAdjustmentMs = 0, AssistLevelMode assistLevelMode = AssistLevelMode.Auto)
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			MasterLoader ml = SingletonBase<MasterLoader>.Instance;
			int liveSettingsValueInt = ml.GetLiveSettingsValueInt(LiveSettingType.assist_gauge_point_max);
			int liveSettingsValueInt2 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_level_down_perfect_count);
			IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>[] array = new IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>[6];
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int level = num;
				Dictionary<NoteJudgementType, List<IJudgementTimingUnit>> dictionary = new Dictionary<NoteJudgementType, List<IJudgementTimingUnit>>();
				if (array == null)
				{
					throw new NullReferenceException();
				}
				if (dictionary != null && !(dictionary is IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>))
				{
					break;
				}
				array[(nint)num2] = dictionary;
				Dictionary<NoteJudgementType, List<IJudgementTimingUnit>> dictionary2 = LiveSettingCreator.CreateTimingDictionary((from timing in ml.GetAllLiveJudgementTimingIDs().AsValueEnumerable().Select(ml.GetLiveJudgementTiming)
					where timing.AssistLevel == level
					select timing).ToList(), timingAdjustmentMs);
				if (dictionary2 != null && !(dictionary2 is IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>>))
				{
					throw new ArrayTypeMismatchException();
				}
				array[(nint)num2] = dictionary2;
				if (num2 + 1L != 6L)
				{
					num++;
					num2++;
					continue;
				}
				IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[] array2 = new IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[6];
				List<MasterLiveJudgementAreaOffset> source = (from id in ml.GetAllLiveJudgementAreaOffsetIDs().AsValueEnumerable()
					select ml.GetLiveJudgementAreaOffset(id)).ToList();
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					int level2 = num3;
					ValueEnumerable<Where<FromList<MasterLiveJudgementAreaOffset>, MasterLiveJudgementAreaOffset>, MasterLiveJudgementAreaOffset> source2 = from o in source.AsValueEnumerable()
						where o.AssistLevel == level2
						select o;
					Func<MasterLiveJudgementAreaOffset, JudgementAreaOffsetType> keySelector = (MasterLiveJudgementAreaOffset o) => o.OffsetType;
					Dictionary<JudgementAreaOffsetType, Vector2> dictionary3;
					dictionary3 = source2.ToDictionary(keySelector, (MasterLiveJudgementAreaOffset o) =>
					{
						float x = o.X;
						float y = o.Y;
						return new Vector2
						{
							x = x,
							y = y
						};
					});
					if (array2 == null)
					{
						throw new NullReferenceException();
					}
					if (dictionary3 != null && !(dictionary3 is IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>))
					{
						throw new ArrayTypeMismatchException();
					}
					array2[(nint)num4] = dictionary3;
					if (num4 + 1L == 6L)
					{
						break;
					}
					num3++;
					num4++;
				}
				float liveSettingsValueFloat = ml.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_min_note_lane_width);
				float liveSettingsValueFloat2 = ml.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_max_note_lane_width);
				int liveSettingsValueInt3 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_great_point);
				int liveSettingsValueInt4 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_good_point);
				int liveSettingsValueInt5 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_bad_point);
				int liveSettingsValueInt6 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_miss_point);
				int liveSettingsValueInt7 = ml.GetLiveSettingsValueInt(LiveSettingType.assist_score_percent);
				AssistLevelFixResolver.Result result = AssistLevelFixResolver.Resolve(isEnableAssistLive, assistLevelMode, cache.IsFixAssistLevel, cache.FixedAssistLevel, 5, cache.CurrentAssistLevel, cache.CurrentAssistPoint);
				return new AssistLiveSettings(shouldSaveAssistProgress: ((AssistLevelFixResolver.Result)result).ShouldSaveAssistProgress, isEnableAssistLive: isEnableAssistLive, assistGaugeMax: liveSettingsValueInt, assistLevelMax: 5, assistLevelDownCount: liveSettingsValueInt2, initAssistLevel: result.InitAssistLevel, initAssistPoint: result.InitAssistPoint, judgementParameterDictionaryArray: array, greatPoint: liveSettingsValueInt3, goodPoint: liveSettingsValueInt4, badPoint: liveSettingsValueInt5, missPoint: liveSettingsValueInt6, assistScorePercent: liveSettingsValueInt7, offsetDictionaryArray: array2, slideOffsetMinNoteLaneWidth: liveSettingsValueFloat, slideOffsetMaxNoteLaneWidth: liveSettingsValueFloat2, isFixAssistLevel: result.IsFixAssistLevel, fixedAssistLevel: result.FixedAssistLevel, isFixedMaxByOption: result.IsFixedMaxByOption);
			}
			throw new ArrayTypeMismatchException();
		}
	}
}
