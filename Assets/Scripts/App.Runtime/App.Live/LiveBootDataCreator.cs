using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.Live.Data;
using App.Live.GameView;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using App.Options;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Localization;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public static class LiveBootDataCreator
	{
		public static IReadOnlyLaneViewSettings CreateLaneViewSettings(Vector2 laneSize, int laneCount, bool showJudgementLine, float laneJudgementPosOffset)
		{
			return LiveSettingCreator.CreateLaneViewSettings(laneCount, laneSize, 0.05f, 1f, 2.24f, 0f, showJudgementLine, laneJudgementPosOffset);
		}

		public static IReadOnlyLiveBootGameplayData CreateGameplayData(IReadOnlyLivePlaySettings livePlaySettings, IReadOnlyLiveSettings liveSettings, IReadOnlyLiveScoreSettings liveScoreSettings, IReadOnlyAssistLiveSettings assistLiveSettings, IReadOnlyMultiLiveSettings multiLiveSettings)
		{
			return new LiveBootGameplayData(livePlaySettings, liveSettings, liveScoreSettings, assistLiveSettings, multiLiveSettings);
		}

		public static IReadOnlyLiveBootViewData CreateViewData(int laneCount, App.LiveBase.IReadOnlyLiveMusic musicData, float motionSpeedBaseBpm, float motionSpeedDeltaPerBpm, LiveBackgroundCameraType liveBackgroundCameraType, Dictionary<LiveQuality, ILiveQualitySetting> overrideQualitySettings = null)
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			LocalizeManager lm = SingletonBehaviour<LocalizeManager>.Instance;
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			OptionPresetData currentPreset = cache.Player.GetOptionData().GetCurrentPreset();
			int num = currentPreset.GetInt(OptionItemType.JudgePosition);
			IReadOnlyLaneViewSettings laneViewViewSettings = CreateLaneViewSettings(showJudgementLine: currentPreset.GetBool(OptionItemType.JudgePositionDisplay), laneSize: new Vector2
			{
				x = 1920f,
				y = 1080f
			}, laneCount: laneCount, laneJudgementPosOffset: (float)(num + 5) / -10f + 1f);
			IReadOnlyLiveJudgementViewSettings liveJudgementViewSettings = LiveSettingCreator.CreateJudgementViewSettings();
			IReadOnlyLiveGekisouViewSettings liveGekisouViewSettings = LiveSettingCreator.CreateGekisouViewSettings();
			LiveScreenMode usableScreenMode = LiveScreenModeUtility.GetUsableScreenMode(musicData.MasterId, SingletonBase<LocalData>.Instance.PersistData.LatestLiveScreenMode);
			bool flag = LiveScreenModeUtility.CanUseScreenMode(usableScreenMode, musicData.MasterId);
			int num2 = currentPreset.GetInt(OptionItemType.NoteDesignId);
			int num3 = currentPreset.GetInt(OptionItemType.NoteEffectId);
			int num4 = currentPreset.GetInt(OptionItemType.LiveSkinId);
			bool isShowBarLine = currentPreset.GetBool(OptionItemType.MeasureLineDisplay);
			bool isShowSimultaneousLine = currentPreset.GetBool(OptionItemType.SimultaneousLineDisplay);
			bool isRhythmSupport = currentPreset.GetBool(OptionItemType.RhythmSupport);
			bool isShowSkillLine = currentPreset.GetBool(OptionItemType.LiveSkillActivationPositionDisplay);
			int laneSplitCountType = currentPreset.GetInt(OptionItemType.GuidelineCount);
			int num5 = currentPreset.GetInt(OptionItemType.LaneOpacity);
			int num6 = currentPreset.GetInt(OptionItemType.GuidelineOpacity);
			int num7 = currentPreset.GetInt(OptionItemType.NoteStartPosition);
			bool isPlayMusicVideoInMonitor = cache.IsPlayMusicVideoInMonitor;
			int num8 = currentPreset.GetInt(OptionItemType.BackgroundBrightness);
			bool isShowJudgementDetail = currentPreset.GetBool(OptionItemType.JudgeDetailDisplay);
			bool isShowComboCount = currentPreset.GetBool(OptionItemType.ComboCountDisplay);
			bool isShowContinuationEffect = currentPreset.GetBool(OptionItemType.ContinuationEffectDisplay);
			bool isShowSkillEffect = currentPreset.GetBool(OptionItemType.SkillEffectDisplay);
			bool isShowDamageEffect = currentPreset.GetBool(OptionItemType.DamageEffect);
			bool isShowLiveSkillEffect = currentPreset.GetBool(OptionItemType.LiveSkillEffect);
			bool isShowComboEffect = currentPreset.GetBool(OptionItemType.ComboEffect);
			bool isShowStageEffect = currentPreset.GetBool(OptionItemType.StageEffect);
			bool isShowEaseNote = cache.IsShowEaseNote;
			int num9 = currentPreset.GetInt(OptionItemType.MvModeBrightness);
			LiveViewSettings liveViewSettings = LiveSettingCreator.CreateViewSettings(usableScreenMode, laneCount, num2, num3, num4, isShowBarLine, isShowSimultaneousLine, isRhythmSupport, isShowSkillLine, (LiveLaneSplitCountType)laneSplitCountType, ((float)num5 / 100f < 0f) ? 0f : ((!((float)num5 / 100f > 1f)) ? ((float)num5 / 100f) : 1f), ((float)num6 / 100f < 0f) ? 0f : ((!((float)num6 / 100f > 1f)) ? ((float)num6 / 100f) : 1f), (float)num7 / 100f, isPlayMusicVideoInMonitor, ((float)num8 / 100f < 0f) ? 0f : ((!((float)num8 / 100f > 1f)) ? ((float)num8 / 100f) : 1f), isShowJudgementDetail, isShowComboCount, isShowContinuationEffect, isShowSkillEffect, isShowDamageEffect, isShowLiveSkillEffect, isShowComboEffect, isShowStageEffect, isShowEaseNote, ((float)num9 / 100f < 0f) ? 0f : ((!((float)num9 / 100f > 1f)) ? ((float)num9 / 100f) : 1f), currentPreset.ToMvQualityEnum());
			Dictionary<SkillEffectType, string> skillEffectTypeNameDictionary = instance.GetAllSkillEffectSettingIDs().AsValueEnumerable().Select(instance.GetSkillEffectSetting)
				.ToDictionary((MasterSkillEffectSetting d) => d.SkillEffectType, (MasterSkillEffectSetting d) => lm.GetLocalizedText(d.NameTextId));
			Dictionary<LiveQuality, ILiveQualitySetting> map;
			if (overrideQualitySettings != null)
			{
				map = overrideQualitySettings;
			}
			else
			{
				ValueEnumerable<Select<FromEnumerable<long>, long, MasterLiveQualitySettings>, MasterLiveQualitySettings> source = instance.GetAllLiveQualitySettingsIDs().AsValueEnumerable().Select(instance.GetLiveQualitySettings);
				Func<MasterLiveQualitySettings, LiveQuality> keySelector = (MasterLiveQualitySettings d) => d.Quality;
				map = source.ToDictionary(keySelector, (MasterLiveQualitySettings d) => (global::App.LiveBase.ILiveQualitySetting)d);
			}
			return new LiveBootViewData(liveStageLightSetting: new LiveStageLightSettingCreator(instance).Create(musicData), liveViewSettings: liveViewSettings, liveJudgementViewSettings: liveJudgementViewSettings, laneViewViewSettings: laneViewViewSettings, liveGekisouViewSettings: liveGekisouViewSettings, currentLiveQuality: (LiveQuality)currentPreset.GetInt(OptionItemType.LiveQuality), liveQualitySettings: new LiveQualitySettings(map), liveBackgroundCameraType: liveBackgroundCameraType, motionSpeedBaseBpm: motionSpeedBaseBpm, motionSpeedDeltaPerBpm: motionSpeedDeltaPerBpm, skillEffectTypeNameDictionary: skillEffectTypeNameDictionary);
		}

		public static IReadOnlyLiveBootSoundData CreateSoundData(IReadOnlyLiveHapticFeedbackParameter hapticFeedbackParameter)
		{
			return new LiveBootSoundData(LiveSettingCreator.CreateSESettings(), hapticFeedbackParameter);
		}

		public static IReadOnlyLiveBootMusicData CreateMusicData(App.LiveBase.IReadOnlyLiveMusic musicData, IReadOnlyLiveMusicScore overrideMusicScore, LiveDifficulty liveDifficulty, IReadOnlyLiveScoreRankTable scoreRankTable, float offsetMilliseconds, IReadOnlyLiveMusicData overrideMusicData = null)
		{
			return new LiveBootMusicData(musicData, overrideMusicScore, liveDifficulty, scoreRankTable, offsetMilliseconds, overrideMusicData);
		}

		public static IReadOnlyLiveBootData Create(IReadOnlyLivePlaySettings livePlaySettings, IReadOnlyLiveSettings liveSettings, IReadOnlyLiveScoreSettings liveScoreSettings, App.LiveBase.IReadOnlyLiveMusic musicData, IReadOnlyLiveMusicScore overrideMusicScore, LiveDifficulty liveDifficulty, IReadOnlyLiveScoreRankTable scoreRankTable, float offsetMilliseconds, int laneCount, IReadOnlyLiveHapticFeedbackParameter hapticFeedbackParameter, IReadOnlyMultiLiveSettings multiLiveSettings, float motionSpeedBaseBpm, float motionSpeedDeltaPerBpm, LiveBackgroundCameraType liveBackgroundCameraType, IReadOnlyAssistLiveSettings assistLiveSettings, Dictionary<LiveQuality, ILiveQualitySetting> overrideQualitySettings = null, IReadOnlyLiveMusicData overrideMusicData = null)
		{
			return new LiveBootData(CreateGameplayData(livePlaySettings, liveSettings, liveScoreSettings, assistLiveSettings, multiLiveSettings), CreateViewData(laneCount, musicData, motionSpeedBaseBpm, motionSpeedDeltaPerBpm, liveBackgroundCameraType, overrideQualitySettings), CreateSoundData(hapticFeedbackParameter), CreateMusicData(musicData, overrideMusicScore, liveDifficulty, scoreRankTable, offsetMilliseconds, overrideMusicData));
		}
	}
}
