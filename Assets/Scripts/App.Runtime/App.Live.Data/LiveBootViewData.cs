using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Skill;
using App.Master;

namespace App.Live.Data
{
	public sealed class LiveBootViewData : IReadOnlyLiveBootViewData
	{
		public IReadOnlyLiveViewSettings LiveViewSettings { get; }

		public IReadOnlyLiveJudgementViewSettings LiveJudgementViewSettings { get; }

		public IReadOnlyLaneViewSettings LaneViewViewSettings { get; }

		public IReadOnlyLiveGekisouViewSettings LiveGekisouViewSettings { get; }

		public LiveQuality CurrentLiveQuality { get; }

		public LiveQualitySettings LiveQualitySettings { get; }

		public LiveBackgroundCameraType LiveBackgroundCameraType { get; }

		public LiveStageLightSetting LiveStageLightSetting { get; }

		public float MotionSpeedBaseBpm { get; }

		public float MotionSpeedDeltaPerBpm { get; }

		public IReadOnlyDictionary<SkillEffectType, string> SkillEffectTypeNameDictionary { get; }

		public LiveBootViewData(IReadOnlyLiveViewSettings liveViewSettings, IReadOnlyLiveJudgementViewSettings liveJudgementViewSettings, IReadOnlyLaneViewSettings laneViewViewSettings, IReadOnlyLiveGekisouViewSettings liveGekisouViewSettings, LiveQuality currentLiveQuality, LiveQualitySettings liveQualitySettings, LiveBackgroundCameraType liveBackgroundCameraType, LiveStageLightSetting liveStageLightSetting, float motionSpeedBaseBpm, float motionSpeedDeltaPerBpm, IReadOnlyDictionary<SkillEffectType, string> skillEffectTypeNameDictionary)
		{
			LiveViewSettings = liveViewSettings;
			LiveJudgementViewSettings = liveJudgementViewSettings;
			LaneViewViewSettings = laneViewViewSettings;
			LiveGekisouViewSettings = liveGekisouViewSettings;
			CurrentLiveQuality = currentLiveQuality;
			LiveQualitySettings = liveQualitySettings;
			LiveBackgroundCameraType = liveBackgroundCameraType;
			LiveStageLightSetting = liveStageLightSetting;
			SkillEffectTypeNameDictionary = skillEffectTypeNameDictionary;
			MotionSpeedBaseBpm = motionSpeedBaseBpm;
			MotionSpeedDeltaPerBpm = motionSpeedDeltaPerBpm;
		}
	}
}
