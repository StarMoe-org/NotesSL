using System;
using System.Collections.Generic;
using App.Local;
using App.Master;
using Cysharp.Threading.Tasks;
using FTLiveSimulator;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	public static class LiveLocalDataUtility
	{
		public static void TryInitializeLocalData()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			if (cache.FlickDistance <= 0f)
			{
				cache.SetFlickDistance(instance.GetLiveSettingsValueFloat(LiveSettingType.flick_distance));
			}
			if (cache.JudgementAreaOffsets != null)
			{
				if (cache.JudgementAreaOffsets.Length == 0)
				{
					ResetJudgementAreaOffsets();
				}
			}
			else
			{
				ResetJudgementAreaOffsets();
			}
			LiveNoteSettings liveNoteSettings = LiveSettingCreator.CreateLiveNoteSettings(6f);
			List<LiveJudgementTimingUnit> list = new List<LiveJudgementTimingUnit>(cache.JudgementTimingUnits);
			foreach (IJudgementTimingParameter value in liveNoteSettings.JudgementParameterDictionary.Values)
			{
				IJudgementTimingUnit[] judgementTimingSortedUnits = value.JudgementTimingSortedUnits;
				if (judgementTimingSortedUnits.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num];
					NoteJudgementType judgementType = judgementTimingUnit.JudgementType;
					NoteSimulateJudgement judgement = judgementTimingUnit.Judgement;
					LiveJudgementTimingUnit liveJudgementTimingUnit = list.AsValueEnumerable().FirstOrDefault((LiveJudgementTimingUnit u) => u.JudgementType == judgementType && u.Judgement == judgement);
					if (liveJudgementTimingUnit != null)
					{
						if (liveJudgementTimingUnit.JudgementPriority != judgementTimingUnit.JudgementPriority)
						{
							liveJudgementTimingUnit.JudgementPriority = judgementTimingUnit.JudgementPriority;
						}
					}
					else
					{
						list.Add(new LiveJudgementTimingUnit(judgementTimingUnit.JudgementPriority, judgementTimingUnit.JudgementType, judgementTimingUnit.Judgement, judgementTimingUnit.BeforeJudgeTimeMs, judgementTimingUnit.AfterJudgeTimeMs));
					}
					if (num2 + 1 >= judgementTimingSortedUnits.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			list.Sort((LiveJudgementTimingUnit a, LiveJudgementTimingUnit b) => a.JudgementPriority - b.JudgementPriority);
			cache.SetJudgementTimingUnits(list.ToArray());
			MasterLiveQualitySettings liveQualitySettings = instance.GetLiveQualitySettings(3L);
			if (cache.LiveBackgroundResolutionScale == 0f)
			{
				cache.SetLiveBackgroundResolutionScale(liveQualitySettings.LiveBackgroundResolutionScale);
			}
			if (cache.Live2DFPS == 0)
			{
				cache.SetLive2DFPS(liveQualitySettings.Live2DFPS);
			}
			if (cache.BackgroundCameraFPS == 0)
			{
				cache.SetBackgroundCameraFPS(liveQualitySettings.BackgroundCameraFPS);
			}
			if (cache.ComboCameraFPS == 0)
			{
				cache.SetComboCameraFPS(liveQualitySettings.ComboCameraFPS);
			}
			if (cache.EffectRenderingScale == 0f)
			{
				cache.SetEffectRenderingScale(liveQualitySettings.EffectRenderingScale);
			}
			if (cache.ComboCameraRenderingScale == 0f)
			{
				cache.SetComboCameraRenderingScale(liveQualitySettings.ComboCameraRenderingScale);
			}
			SingletonBase<LocalData>.Instance.SaveAsync().Forget();
		}

		public static void ResetJudgementAreaOffsets()
		{
			LiveJudgementAreaOffsetSettings liveJudgementAreaOffsetSettings = LiveSettingCreator.CreateJudgementAreaOffsetSettings();
			SerializeVector2[] array = new SerializeVector2[Enum.GetValues(typeof(JudgementAreaOffsetType)).Length];
			ValueEnumerable<FromEnumerable<KeyValuePair<JudgementAreaOffsetType, Vector2>>, KeyValuePair<JudgementAreaOffsetType, Vector2>> valueEnumerable = liveJudgementAreaOffsetSettings.JudgementAreaOffsetDictionary.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<KeyValuePair<JudgementAreaOffsetType, Vector2>>, KeyValuePair<JudgementAreaOffsetType, Vector2>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<KeyValuePair<JudgementAreaOffsetType, Vector2>> fromEnumerable = valueEnumerable.Enumerator)
			{
				KeyValuePair<JudgementAreaOffsetType, Vector2> current;
				while (fromEnumerable.TryGetNext(out current))
				{
					SerializeVector2 serializeVector = new SerializeVector2(current.Value.x, current.Value.y);
					array[(int)current.Key] = serializeVector;
				}
			}
			SingletonBase<LocalData>.Instance.Cache.SetJudgementAreaOffsets(array);
		}
	}
}
