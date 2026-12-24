using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using App.Live;
using App.Live.GameView;
using App.Live.Luck;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Score;
using App.Local;
using App.Master;
using App.Options;
using App.Utility;
using FTLiveSimulator;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App
{
	public static class LiveSettingCreator
	{
		public static LiveSettings CreateLiveSettings(int laneCountMax, float noteSpeed, float flickDistance, int timingAdjustmentMs, LiveNoteSettings noteSettings = null, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings = null, int chartPositionMs = 0)
		{
			return new LiveSettings(laneCountMax, (noteSettings == null) ? CreateLiveNoteSettings(noteSpeed, timingAdjustmentMs) : noteSettings, CreateLifeSettings(), (judgementAreaOffsetSettings == null) ? CreateJudgementAreaOffsetSettings() : judgementAreaOffsetSettings, flickDistance, timingAdjustmentMs, chartPositionMs);
		}

		public static LiveLifeSettings CreateLifeSettings()
		{
			MasterLoader masterLoader = SingletonBase<MasterLoader>.Instance;
			int liveSettingsValueInt = masterLoader.GetLiveSettingsValueInt(LiveSettingType.life_base);
			int liveSettingsValueInt2 = masterLoader.GetLiveSettingsValueInt(LiveSettingType.life_denger);
			ValueEnumerable<Select<FromEnumerable<long>, long, MasterLiveJudgementParameter>, MasterLiveJudgementParameter> source = from id in masterLoader.GetAllLiveJudgementParameterIDs().AsValueEnumerable()
				select masterLoader.GetLiveJudgementParameter(id);
			Func<MasterLiveJudgementParameter, NoteSimulateJudgement> keySelector = (MasterLiveJudgementParameter p) => p.NoteSimulateJudgement;
			return new LiveLifeSettings(liveSettingsValueInt, liveSettingsValueInt2, source.ToDictionary(keySelector, (MasterLiveJudgementParameter p) => p.Damage));
		}

		public static LiveNoteSettings CreateLiveNoteSettings(float noteSpeed, int timingAdjustmentMs = 0, IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>> judgementParameterDictionary = null)
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			OptionPresetData currentPreset = SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset();
			float liveSettingsValueFloat = instance.GetLiveSettingsValueFloat(LiveSettingType.note_speed_min);
			float liveSettingsValueFloat2 = instance.GetLiveSettingsValueFloat(LiveSettingType.note_speed_max);
			float liveSettingsValueFloat3 = instance.GetLiveSettingsValueFloat(LiveSettingType.note_speed_view_min);
			float liveSettingsValueFloat4 = instance.GetLiveSettingsValueFloat(LiveSettingType.note_speed_view_max);
			int liveSettingsValueInt = instance.GetLiveSettingsValueInt(LiveSettingType.note_slide_combo_rhythmic_unit);
			int liveSettingsValueInt2 = instance.GetLiveSettingsValueInt(LiveSettingType.stop_in_vain_time_ms_diff);
			IReadOnlyDictionary<NoteJudgementType, List<IJudgementTimingUnit>> source;
			if (judgementParameterDictionary != null)
			{
				source = judgementParameterDictionary;
			}
			else
			{
				int assistLevel = 0;
				source = CreateTimingDictionary((from timing in instance.GetAllLiveJudgementTimingIDs().AsValueEnumerable().Select(instance.GetLiveJudgementTiming)
					where timing.AssistLevel == assistLevel
					select timing).ToList(), timingAdjustmentMs);
			}
			return new LiveNoteSettings(isMirror: currentPreset.GetBool(OptionItemType.MirrorChart), slideOpacity: OptionRangeHelper.GetSlideOpacity01(currentPreset), guideOpacity: OptionRangeHelper.GetGuideOpacity01(currentPreset), noteSpeed: noteSpeed, minNoteSpeed: liveSettingsValueFloat, maxNoteSpeed: liveSettingsValueFloat2, minNoteDisplaySpeed: liveSettingsValueFloat3, maxNoteDisplaySpeed: liveSettingsValueFloat4, longNoteComboRhythmicUnit: liveSettingsValueInt, stopInVainTimeMsDiff: liveSettingsValueInt2, judgementParameterDictionary: source.AsValueEnumerable().ToDictionary((Func<KeyValuePair<NoteJudgementType, List<IJudgementTimingUnit>>, NoteJudgementType>)((KeyValuePair<NoteJudgementType, List<IJudgementTimingUnit>> p) => p.Key), (Func<KeyValuePair<NoteJudgementType, List<IJudgementTimingUnit>>, IJudgementTimingParameter>)((KeyValuePair<NoteJudgementType, List<IJudgementTimingUnit>> p) => new LiveJudgementTimingParameters(p.Value.ToArray()))));
		}

		public static Dictionary<NoteJudgementType, List<IJudgementTimingUnit>> CreateTimingDictionary(IReadOnlyList<MasterLiveJudgementTiming> timings, int timingAdjustmentMs = 0)
		{
			Dictionary<NoteJudgementType, List<IJudgementTimingUnit>> dictionary = new Dictionary<NoteJudgementType, List<IJudgementTimingUnit>>(timings.Count);
			ValueEnumerable<FromEnumerable<MasterLiveJudgementTiming>, MasterLiveJudgementTiming> valueEnumerable = timings.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<MasterLiveJudgementTiming>, MasterLiveJudgementTiming> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<MasterLiveJudgementTiming> fromEnumerable = valueEnumerable.Enumerator)
			{
				MasterLiveJudgementTiming current;
				while (fromEnumerable.TryGetNext(out current))
				{
					NoteSimulateJudgement noteSimulateJudgement = current.NoteSimulateJudgement;
					if (noteSimulateJudgement != NoteSimulateJudgement.Excellent)
					{
						int judgementPriority = current.JudgementPriority;
						NoteJudgementType noteJudgementType = current.NoteJudgementType;
						int beforeMs = current.BeforeMs;
						LiveJudgementTimingUnit item = new LiveJudgementTimingUnit(afterJudgeTimeMs: current.AfterMs + ((noteSimulateJudgement == NoteSimulateJudgement.Miss) ? ((timingAdjustmentMs < 0) ? (-timingAdjustmentMs) : timingAdjustmentMs) : 0), judgementPriority: judgementPriority, judgementType: noteJudgementType, judgement: noteSimulateJudgement, beforeJudgeTimeMs: beforeMs + ((noteSimulateJudgement == NoteSimulateJudgement.Miss) ? ((timingAdjustmentMs < 0) ? (-timingAdjustmentMs) : timingAdjustmentMs) : 0));
						if (dictionary.TryGetValue(noteJudgementType, out var value))
						{
							value.Add(item);
							continue;
						}
						List<IJudgementTimingUnit> list = new List<IJudgementTimingUnit>();
						list.Add(item);
						dictionary.Add(noteJudgementType, list);
					}
				}
			}
			foreach (NoteJudgementType key in dictionary.Keys)
			{
				dictionary[key].Sort((IJudgementTimingUnit a, IJudgementTimingUnit b) => a.JudgementPriority - b.JudgementPriority);
			}
			return dictionary;
		}

		public static LiveJudgementAreaOffsetSettings CreateJudgementAreaOffsetSettings(IReadOnlyDictionary<JudgementAreaOffsetType, Vector2> dict = null)
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			if (dict != null)
			{
				return new LiveJudgementAreaOffsetSettings(dict, instance.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_min_note_lane_width), instance.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_max_note_lane_width));
			}
			ValueEnumerable<SelectWhere<FromEnumerable<long>, long, MasterLiveJudgementAreaOffset>, MasterLiveJudgementAreaOffset> source = from p in instance.GetAllLiveJudgementAreaOffsetIDs().AsValueEnumerable().Select(instance.GetLiveJudgementAreaOffset)
				where p.AssistLevel == 0
				select p;
			Func<MasterLiveJudgementAreaOffset, JudgementAreaOffsetType> keySelector = (MasterLiveJudgementAreaOffset p) => p.OffsetType;
			return new LiveJudgementAreaOffsetSettings(source.ToDictionary(keySelector, (MasterLiveJudgementAreaOffset p) =>
			{
				float x = p.X;
				float y = p.Y;
				return new Vector2
				{
					x = x,
					y = y
				};
			}), instance.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_min_note_lane_width), instance.GetLiveSettingsValueFloat(LiveSettingType.slide_offset_max_note_lane_width));
		}

		public static LiveSESettings CreateSESettings()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			OptionPresetData preset = cache.Player.GetOptionData().GetCurrentPreset();
			ValueEnumerable<Select<FromEnumerable<long>, long, MasterLiveSe>, MasterLiveSe> source = instance.GetAllLiveSeIDs().AsValueEnumerable().Select(instance.GetLiveSe);
			Func<MasterLiveSe, LiveSeType> keySelector = (MasterLiveSe se) => se.LiveSeType;
			Dictionary<LiveSeType, long> soundEffectMap = source.ToDictionary(keySelector, (MasterLiveSe se) => se.SeId);
			bool isOverrideJustSe = cache.IsOverrideJustNoteSeGroupId;
			int justSeGroupId = cache.JustNoteSeGroupId;
			ValueEnumerable<FromEnumerable<long>, long> source2 = instance.GetAllLiveNoteSeIDs().AsValueEnumerable();
			bool flag = preset.GetBool(OptionItemType.UseIndividualNoteSe);
			Dictionary<LiveNoteSeType, long> noteSeMap;
			if (flag)
			{
				noteSeMap = BuildIndividualNoteSeDictionary(source2.ToList(), instance, preset, isOverrideJustSe, justSeGroupId);
			}
			else
			{
				ValueEnumerable<SelectWhere<FromEnumerable<long>, long, MasterLiveNoteSe>, MasterLiveNoteSe> source3 = from se in source2.Select(instance.GetLiveNoteSe)
					where se.GroupID == ((se.LiveNoteSeType != LiveNoteSeType.Just) ? preset.GetInt(OptionItemType.NoteSePatternId) : (isOverrideJustSe ? justSeGroupId : preset.GetInt(OptionItemType.NoteSePatternId)))
					select se;
				Func<MasterLiveNoteSe, LiveNoteSeType> keySelector2 = (MasterLiveNoteSe se) => se.LiveNoteSeType;
				noteSeMap = source3.ToDictionary(keySelector2, (MasterLiveNoteSe se) => se.SeId);
			}
			Dictionary<LiveNoteSeType, float> noteSeVolumeMap = BuildNoteSeVolumeMap(preset);
			Dictionary<LiveNoteSeType, bool> noteSeMuteMap = BuildNoteSeMuteMap(preset);
			long gekisouTraceSeId = BuildGekisouTraceSeId(flag, preset, source2.ToList(), instance);
			float individualNoteSeVolume = OptionSoundUtility.GetIndividualNoteSeVolume(preset, OptionItemType.GekisouTraceSeVolume);
			bool gekisouTraceMute = preset.GetBool(OptionItemType.GekisouTraceSeMute);
			IEnumerable<long> allLiveCharacterIDs = instance.GetAllLiveCharacterIDs();
			LiveCharacterVoiceSet liveCharacterVoiceSet = new LiveCharacterVoiceSet();
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = allLiveCharacterIDs.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					MasterLiveCharacter liveCharacter = instance.GetLiveCharacter(current);
					Dictionary<GekisouMissionType, long> dictionary = new Dictionary<GekisouMissionType, long>();
					ValueEnumerable<FromEnumerable<MasterLiveGekisouVoice>, MasterLiveGekisouVoice> valueEnumerable2 = instance.Get<MasterLiveGekisouVoiceBox>().GetByCharacterId(current).AsValueEnumerable();
					ValueEnumerator<FromEnumerable<MasterLiveGekisouVoice>, MasterLiveGekisouVoice> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
					FromEnumerable<MasterLiveGekisouVoice> enumerator3 = valueEnumerable2.Enumerator;
					long gekisouTopVoiceId = 0L;
					using (FromEnumerable<MasterLiveGekisouVoice> fromEnumerable2 = enumerator3)
					{
						MasterLiveGekisouVoice current2;
						while (fromEnumerable2.TryGetNext(out current2))
						{
							GekisouVoiceType gekisouVoiceType = current2.GekisouVoiceType;
							if (gekisouVoiceType != GekisouVoiceType.TopRank)
							{
								dictionary.Add(GekisouVoiceUtility.ToMissionType(gekisouVoiceType), current2.VoiceID);
							}
							else
							{
								gekisouTopVoiceId = current2.VoiceID;
							}
						}
					}
					liveCharacterVoiceSet.AddVoice(current, liveCharacter.LiveSkillVoiceSoundID, gekisouTopVoiceId, dictionary);
				}
			}
			return new LiveSESettings(soundEffectMap, noteSeMap, noteSeVolumeMap, noteSeMuteMap, gekisouTraceSeId, individualNoteSeVolume, gekisouTraceMute, liveCharacterVoiceSet);
		}

		private static Dictionary<LiveNoteSeType, long> BuildIndividualNoteSeDictionary(IReadOnlyList<long> noteSeIds, MasterLoader masterLoader, OptionPresetData preset, bool isOverrideJustSe, int justSeGroupId)
		{
			Dictionary<LiveNoteSeType, int> dictionary = new Dictionary<LiveNoteSeType, int>();
			dictionary.Add(LiveNoteSeType.InVain, preset.GetInt(OptionItemType.EmptyTapSeId));
			dictionary.Add(LiveNoteSeType.Good, preset.GetInt(OptionItemType.TapSeId));
			dictionary.Add(LiveNoteSeType.Great, preset.GetInt(OptionItemType.TapSeId));
			dictionary.Add(LiveNoteSeType.Perfect, preset.GetInt(OptionItemType.TapSeId));
			dictionary.Add(LiveNoteSeType.Just, preset.GetInt(OptionItemType.TapSeId));
			dictionary.Add(LiveNoteSeType.Flick, preset.GetInt(OptionItemType.FlickSeId));
			dictionary.Add(LiveNoteSeType.FlickDirection, preset.GetInt(OptionItemType.SideFlickSeId));
			dictionary.Add(LiveNoteSeType.Slide, preset.GetInt(OptionItemType.SlideSeId));
			dictionary.Add(LiveNoteSeType.SlideConnect, preset.GetInt(OptionItemType.SlideSeId));
			dictionary.Add(LiveNoteSeType.Trace, preset.GetInt(OptionItemType.TraceSeId));
			dictionary.Add(LiveNoteSeType.GekisouTap, preset.GetInt(OptionItemType.GekisouTapSeId));
			dictionary.Add(LiveNoteSeType.GekisouFlick, preset.GetInt(OptionItemType.GekisouFlickSeId));
			dictionary.Add(LiveNoteSeType.GekisouFlickDirection, preset.GetInt(OptionItemType.GekisouSideFlickSeId));
			dictionary.Add(LiveNoteSeType.GekisouSlide, preset.GetInt(OptionItemType.GekisouSlideSeId));
			if (isOverrideJustSe)
			{
				dictionary[LiveNoteSeType.Just] = justSeGroupId;
			}
			MasterLiveNoteSe[] source = noteSeIds.AsValueEnumerable().Select(masterLoader.GetLiveNoteSe).ToArray();
			Dictionary<LiveNoteSeType, long> dictionary2 = new Dictionary<LiveNoteSeType, long>();
			ValueEnumerable<FromDictionary<LiveNoteSeType, int>, KeyValuePair<LiveNoteSeType, int>> valueEnumerable = dictionary.AsValueEnumerable();
			ValueEnumerator<FromDictionary<LiveNoteSeType, int>, KeyValuePair<LiveNoteSeType, int>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromDictionary<LiveNoteSeType, int> fromDictionary = valueEnumerable.Enumerator;
			KeyValuePair<LiveNoteSeType, int> current;
			while (fromDictionary.TryGetNext(out current))
			{
				ValueEnumerable<FromArray<MasterLiveNoteSe>, MasterLiveNoteSe> valueEnumerable2 = source.AsValueEnumerable();
				ValueEnumerator<FromArray<MasterLiveNoteSe>, MasterLiveNoteSe> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromArray<MasterLiveNoteSe> fromArray = valueEnumerable2.Enumerator;
				MasterLiveNoteSe current2;
				while (fromArray.TryGetNext(out current2))
				{
					if (current2.LiveNoteSeType != current.Key || current2.GroupID != current.Value)
					{
						continue;
					}
					long seId = current2.SeId;
					dictionary2[current.Key] = seId;
					break;
				}
			}
			return dictionary2;
		}

		private static Dictionary<LiveNoteSeType, float> BuildNoteSeVolumeMap(OptionPresetData preset)
		{
			Dictionary<LiveNoteSeType, float> dictionary = new Dictionary<LiveNoteSeType, float>();
			foreach (object value in Enum.GetValues(typeof(LiveNoteSeType)))
			{
				if (value == null)
				{
					throw new NullReferenceException();
				}
				if (false)
				{
					throw new InvalidCastException();
				}
				LiveNoteSeType liveNoteSeType = (LiveNoteSeType)value;
				if (liveNoteSeType.ToOptionItemType() != OptionItemType.None)
				{
					dictionary[liveNoteSeType] = preset.GetNoteSeVolume(liveNoteSeType);
				}
			}
			return dictionary;
		}

		private static Dictionary<LiveNoteSeType, bool> BuildNoteSeMuteMap(OptionPresetData preset)
		{
			Dictionary<LiveNoteSeType, bool> dictionary = new Dictionary<LiveNoteSeType, bool>();
			foreach (object value in Enum.GetValues(typeof(LiveNoteSeType)))
			{
				if (value == null)
				{
					throw new NullReferenceException();
				}
				if (false)
				{
					throw new InvalidCastException();
				}
				LiveNoteSeType liveNoteSeType = (LiveNoteSeType)value;
				if (liveNoteSeType.ToOptionItemType() != OptionItemType.None)
				{
					dictionary[liveNoteSeType] = preset.GetNoteSeMute(liveNoteSeType);
				}
			}
			return dictionary;
		}

		private static long BuildGekisouTraceSeId(bool useIndividual, OptionPresetData preset, IReadOnlyList<long> noteSeIds, MasterLoader masterLoader)
		{
			if (useIndividual)
			{
				int num = preset.GetInt(OptionItemType.GekisouTraceSeId);
				ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = noteSeIds.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
				MasterLiveNoteSe liveNoteSe;
				do
				{
					if (!fromEnumerable.TryGetNext(out var current))
					{
						return -1L;
					}
					liveNoteSe = masterLoader.GetLiveNoteSe(current);
				}
				while (liveNoteSe.LiveNoteSeType != LiveNoteSeType.Trace || liveNoteSe.GroupID != num);
				return liveNoteSe.SeId;
			}
			return -1L;
		}

		public static LiveViewSettings CreateViewSettings(LiveScreenMode screenMode, int laneCount, long noteSkinId, long noteEffectSkinId, long liveSkinId, bool isShowBarLine, bool isShowSimultaneousLine, bool isRhythmSupport, bool isShowSkillLine, LiveLaneSplitCountType laneSplitCountType, float laneBaseAlpha, float laneLineAlpha, float noteStartPosition, bool isPlayMusicVideo, float backgroundBrightness, bool isShowJudgementDetail, bool isShowComboCount, bool isShowContinuationEffect, bool isShowSkillEffect, bool isShowDamageEffect, bool isShowLiveSkillEffect, bool isShowComboEffect, bool isShowStageEffect, bool isShowEaseNote = false, float mvModeBrightness = 1f, MvQuality mvQuality = MvQuality.Low)
		{
			return new LiveViewSettings(liveFinishDirectionDuration: SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueFloat(LiveSettingType.live_finish_direction_duration), comboCallDisableLastNNotes: SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueInt(LiveSettingType.live_combo_call_disableLast_n_notes), screenMode: screenMode, isPlayMusicVideo: isPlayMusicVideo, noteSkinId: noteSkinId, noteEffectSkinId: noteEffectSkinId, liveSkinId: SingletonBase<MasterLoader>.Instance.ResolveLiveLaneSkinIdOrFirst(liveSkinId), mvModeBrightness: mvModeBrightness, isShowBarLine: isShowBarLine, isShowSimultaneousLine: isShowSimultaneousLine, isRhythmSupport: isRhythmSupport, isShowSkillLine: isShowSkillLine, laneSplitCountType: laneSplitCountType, laneBaseAlpha: laneBaseAlpha, laneLineAlpha: laneLineAlpha, noteStartPosition: noteStartPosition, backgroundBrightness: backgroundBrightness, isShowJudgementDetail: isShowJudgementDetail, isShowComboCount: isShowComboCount, isShowContinuationEffect: isShowContinuationEffect, isShowSkillEffect: isShowSkillEffect, isShowEaseNote: isShowEaseNote, isShowDamageEffect: isShowDamageEffect, isShowLiveSkillEffect: isShowLiveSkillEffect, isShowComboEffect: isShowComboEffect, isShowStageEffect: isShowStageEffect, mvQuality: mvQuality);
		}

		public static LiveLaneViewSettings CreateLaneViewSettings(int laneCount, Vector2 laneSize, float topRange = 0.05f, float bottomRange = 1f, float judgementScreenBottomPosition = 2.24f, float topPosition = 0f, bool showJudgementLine = false, float laneJudgementPosOffset = 0f)
		{
			Vector3[] array = new Vector3[4];
			int num = array.Length;
			array[0] = new Vector3
			{
				x = laneSize.x / 100f * topRange * -0.5f,
				y = laneSize.y / 100f * 0.5f + topPosition
			};
			if (num == 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = new Vector3
			{
				x = laneSize.x / 100f * topRange * 0.5f,
				y = laneSize.y / 100f * 0.5f + topPosition
			};
			array[2] = new Vector3
			{
				x = laneSize.x / 100f * bottomRange * -0.5f,
				y = laneSize.y / 100f * -0.5f
			};
			if (num == 3)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = new Vector3
			{
				x = laneSize.x / 100f * bottomRange * 0.5f,
				y = laneSize.y / 100f * -0.5f
			};
			return new LiveLaneViewSettings(judgementPositions: JudgementPositionLogic.GetJudgementPositions(new Vector3
			{
				x = laneSize.x / 100f * topRange * -0.5f,
				y = laneSize.y / 100f * 0.5f + topPosition
			}, new Vector3
			{
				x = laneSize.x / 100f * topRange * 0.5f,
				y = laneSize.y / 100f * 0.5f + topPosition
			}, new Vector3
			{
				x = laneSize.x / 100f * bottomRange * -0.5f,
				y = laneSize.y / 100f * -0.5f
			}, new Vector3
			{
				x = laneSize.x / 100f * bottomRange * 0.5f,
				y = laneSize.y / 100f * -0.5f
			}, judgementScreenBottomPosition, laneCount), pixelPerUnit: 100f, size: laneSize, topRange: topRange, bottomRange: bottomRange, laneBaseVertices: array, judgementScreenBottomPosition: judgementScreenBottomPosition, laneTopPosition: topPosition, isShowJudgementArea: true, laneJudgementPosOffset: laneJudgementPosOffset, showJudgementLine: showJudgementLine);
		}

		public static bool GetIsGekisouEnabled()
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			if (!cache.IsGekisouLiveMode)
			{
				if (cache.PlaySoloLiveMode == SoloLiveMode.MissionLive)
				{
					return true;
				}
				return cache.IsSoloGekisouLive;
			}
			return true;
		}

		public static IReadOnlyMultiLiveSettings CreateMultiLiveSettings(App.LiveBase.IReadOnlyLiveMusic liveMusic)
		{
			if (GetIsGekisouEnabled())
			{
				return new MultiLiveSettings(CreateGekisouLiveSettings(liveMusic));
			}
			return new EmptyMultiLiveSettings();
		}

		public static IReadOnlyLiveScoreSettings CreateLiveScoreSettings()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			ValueEnumerable<SelectWhere<FromEnumerable<long>, long, MasterLiveJudgementParameter>, MasterLiveJudgementParameter> source = from p in instance.GetAllLiveJudgementParameterIDs().AsValueEnumerable().Select(instance.GetLiveJudgementParameter)
				where p.NoteSimulateJudgement != NoteSimulateJudgement.Excellent
				select p;
			Func<MasterLiveJudgementParameter, LiveJudgementScoreType> keySelector = (MasterLiveJudgementParameter g) => LiveScoreUtility.ConvertScoreType(g.NoteSimulateJudgement);
			Dictionary<LiveJudgementScoreType, int> judgementScoreFactorPercentDictionary;
			ValueEnumerable<Select<FromEnumerable<long>, long, MasterLiveNoteParameter>, MasterLiveNoteParameter> source2;
			judgementScoreFactorPercentDictionary = source.ToDictionary(keySelector, (MasterLiveJudgementParameter p) => p.ScorePercent);
			source2 = instance.GetAllLiveNoteParameterIDs().AsValueEnumerable().Select(instance.GetLiveNoteParameter);
			Func<MasterLiveNoteParameter, NoteOperateType> keySelector2 = (MasterLiveNoteParameter p) => p.NoteOperateType;
			return new LiveScoreSettings(noteFactorPercentDictionary: source2.ToDictionary(keySelector2, (MasterLiveNoteParameter p) => p.ScorePercent), scoreAdjustmentFactor: instance.GetLiveSettingsValueFloat(LiveSettingType.note_score_adjustment_factor), noteScoreLifeOnusFactor: instance.GetLiveSettingsValueFloat(LiveSettingType.note_score_life_onus_factor), judgementScoreFactorPercentDictionary: judgementScoreFactorPercentDictionary);
		}

		public static IReadOnlyGekisouLiveSettings CreateGekisouLiveSettings(App.LiveBase.IReadOnlyLiveMusic liveMusic)
		{
			int[][] array = new int[3][];
			long num = 0L;
			while (true)
			{
				array[(nint)num] = new int[5];
				if (num + 1L == 3L)
				{
					break;
				}
				num++;
			}
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			GekisouMissionPattern gekisouMissionPattern = LiveMusicUtility.GetGekisouMissionPattern(liveMusic);
			ValueEnumerable<FromEnumerable<MasterLiveGekisouRankingScoreBonus>, MasterLiveGekisouRankingScoreBonus> valueEnumerable = instance.Get<MasterLiveGekisouRankingScoreBonusBox>().GetByMissionPattern(gekisouMissionPattern).AsValueEnumerable();
			ValueEnumerator<FromEnumerable<MasterLiveGekisouRankingScoreBonus>, MasterLiveGekisouRankingScoreBonus> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<MasterLiveGekisouRankingScoreBonus> fromEnumerable = valueEnumerable.Enumerator)
			{
				MasterLiveGekisouRankingScoreBonus current;
				while (fromEnumerable.TryGetNext(out current))
				{
					int count = current.Count;
					if ((uint)(count + -1) <= 2u)
					{
						int rank = current.Rank;
						if ((uint)(rank + -1) < 5u)
						{
							int[] array2 = array[count + -1];
							if ((uint)(rank + -1) >= (uint)array2.Length)
							{
								throw new IndexOutOfRangeException();
							}
							array2[rank + -1] = current.ScoreBonusPercent;
							continue;
						}
					}
					Debug.LogError($"MasterLiveGekisouRankingScoreBonus : ID({current.GetMasterID()}) の Count({current.Count}) / Rank({current.Rank}) が範囲外です");
				}
			}
			int liveSettingsValueInt = SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueInt(LiveSettingType.gekisou_judgement_accuracy_one_percent_ms);
			int liveSettingsValueInt2 = SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueInt(LiveSettingType.gekisou_just_timing_skill_base_factor);
			int liveSettingsValueInt3 = instance.GetLiveSettingsValueInt(LiveSettingType.gekisou_luck_gauge_max);
			int liveSettingsValueInt4 = instance.GetLiveSettingsValueInt(LiveSettingType.gekisou_luck_gauge_max_rush);
			int liveSettingsValueInt5 = instance.GetLiveSettingsValueInt(LiveSettingType.gekisou_luck_rush_score_bonus_percent);
			GekisouCallType gekisouCallSe = liveMusic.GekisouCallSe;
			ValueEnumerator<FromEnumerable<long>, long> enumerator2 = instance.GetAllLiveJudgementTimingIDs().AsValueEnumerable().GetEnumerator<FromEnumerable<long>, long>();
			int num2 = 0;
			try
			{
				while (true)
				{
					bool flag = enumerator2.MoveNext();
					long current2 = enumerator2.Current;
					if (!flag)
					{
						break;
					}
					int afterMs = instance.GetLiveJudgementTiming(current2).AfterMs;
					num2 = ((afterMs <= num2) ? num2 : afterMs);
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			return new GekisouLiveSettings(array, liveSettingsValueInt, liveSettingsValueInt2, 500, LuckGekisouConfigCreator.Create(), liveSettingsValueInt3, liveSettingsValueInt4, liveSettingsValueInt5, gekisouCallSe, num2);
		}

		public static IReadOnlyLiveJudgementViewSettings CreateJudgementViewSettings(OptionPresetData preset = null)
		{
			OptionPresetData preset2 = ((preset == null) ? SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset() : preset);
			int liveSettingsValueInt = SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueInt(LiveSettingType.note_overlap_lane_buffer);
			bool flag = preset2.GetBool(OptionItemType.FastSlowDisplay);
			bool isPerfectFastSlowDisplay;
			bool isJudgeOffsetMsDisplay;
			if (!flag)
			{
				isPerfectFastSlowDisplay = false;
				isJudgeOffsetMsDisplay = false;
			}
			else
			{
				isPerfectFastSlowDisplay = preset2.GetBool(OptionItemType.PerfectFastSlowDisplay);
				isJudgeOffsetMsDisplay = preset2.GetBool(OptionItemType.JudgeOffsetMsDisplay);
			}
			return new LiveJudgementViewSettings(flag, isPerfectFastSlowDisplay, isJudgeOffsetMsDisplay, JudgeResultPositionTypeConverter.FromInt(preset2.GetInt(OptionItemType.JudgeResultPositionType)), JudgeDisplayPositionPatternConverter.FromInt(preset2.GetInt(OptionItemType.JudgeDisplayPositionPattern)), liveSettingsValueInt);
		}

		public static GekisouEffectMode GetGekisouEffectMode(OptionPresetData preset)
		{
			return GekisouEffectModeConverter.FromInt(preset.GetInt(OptionItemType.GekisouEffect));
		}

		public static IReadOnlyLiveGekisouViewSettings CreateGekisouViewSettings()
		{
			OptionPresetData currentPreset = SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset();
			return new LiveGekisouViewSettings(currentPreset.GetBool(OptionItemType.GekisouDisplayPositionChange), currentPreset.GetInt(OptionItemType.GekisouDisplay) == 1, GetGekisouEffectMode(currentPreset));
		}
	}
}
