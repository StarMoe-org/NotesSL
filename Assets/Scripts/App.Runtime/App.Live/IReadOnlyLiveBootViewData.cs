using System.Collections.Generic;
using App.Live.Data;
using App.LiveBase;
using App.LiveLogic.Skill;
using App.Master;

namespace App.Live
{
	public interface IReadOnlyLiveBootViewData
	{
		IReadOnlyLiveViewSettings LiveViewSettings { get; }

		IReadOnlyLiveJudgementViewSettings LiveJudgementViewSettings { get; }

		IReadOnlyLaneViewSettings LaneViewViewSettings { get; }

		IReadOnlyLiveGekisouViewSettings LiveGekisouViewSettings { get; }

		LiveQuality CurrentLiveQuality { get; }

		LiveQualitySettings LiveQualitySettings { get; }

		LiveBackgroundCameraType LiveBackgroundCameraType { get; }

		LiveStageLightSetting LiveStageLightSetting { get; }

		float MotionSpeedBaseBpm { get; }

		float MotionSpeedDeltaPerBpm { get; }

		IReadOnlyDictionary<SkillEffectType, string> SkillEffectTypeNameDictionary { get; }

		ILiveQualitySetting GetCurrentQualitySetting()
		{
			return LiveQualitySettings.GetSetting(CurrentLiveQuality);
		}
	}
}
