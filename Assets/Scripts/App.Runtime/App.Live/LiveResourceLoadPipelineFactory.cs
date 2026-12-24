using System.Collections.Generic;
using App.Video;

namespace App.Live
{
	public static class LiveResourceLoadPipelineFactory
	{
		public static LiveResourceLoadPipeline Create()
		{
			VideoLoader videoLoader = new VideoLoader(4);
			List<ILiveResourceLoadStep> list = new List<ILiveResourceLoadStep>();
			list.Add(new MusicScoreLoadStep());
			list.Add(new MemberSpriteLoadStep());
			list.Add(new SkillCutInMovieLoadStep());
			list.Add(new VideoLoadStep(videoLoader));
			list.Add(new LiveStageLoadStep());
			list.Add(new GekisouEffectLoadStep());
			list.Add(new LightWeightBackgroundLoadStep());
			list.Add(new LaneSkinLoadStep());
			list.Add(new LaneEffectLoadStep());
			list.Add(new NoteSkinLoadStep());
			list.Add(new LiveUiSpriteAssetLoadStep());
			list.Add(new RankingNumberPrefabLoadStep());
			list.Add(new RankIconPrefabLoadStep());
			list.Add(new Live2DCharacterLoadStep());
			list.Add(new MusicJacketLoadStep());
			list.Add(new LiveStartTimelineLoadStep());
			list.Add(new LiveFinishTimelineLoadStep());
			return new LiveResourceLoadPipeline(list, videoLoader);
		}
	}
}
