using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveStageVideoBox : MasterDataModelBox<MasterLiveStageVideo, long>
	{
		private readonly Dictionary<(long stageId, LiveVideoPattern pattern), MasterLiveStageVideo?> _videoByStageIdAndPattern = new Dictionary<(long, LiveVideoPattern), MasterLiveStageVideo>();

		public static MasterLiveStageVideoBox Load()
		{
			return MasterDataModelBox<MasterLiveStageVideo, long>.Load<MasterLiveStageVideoBox>("MasterLiveStageVideo");
		}

		protected override void OnChange()
		{
			_videoByStageIdAndPattern.Clear();
		}

		public MasterLiveStageVideo? GetByStageIdAndPattern(long stageId, LiveVideoPattern pattern)
		{
			long stageId2 = stageId;
			LiveVideoPattern pattern2 = pattern;
			Dictionary<(long, LiveVideoPattern), MasterLiveStageVideo> videoByStageIdAndPattern = _videoByStageIdAndPattern;
			(long, LiveVideoPattern) tuple = default;
			MasterLiveStageVideo masterLiveStageVideo;
			if (videoByStageIdAndPattern.TryGetValue((stageId, pattern), out var value))
			{
				masterLiveStageVideo = value;
			}
			else
			{
				masterLiveStageVideo = this.AsValueEnumerable().FirstOrDefault((MasterLiveStageVideo x) => x.StageID == stageId2 && x.VjVideoPattern == pattern2);
				long item = stageId2;
				LiveVideoPattern item2 = pattern2;
				Dictionary<(long, LiveVideoPattern), MasterLiveStageVideo> videoByStageIdAndPattern2 = _videoByStageIdAndPattern;
				(long, LiveVideoPattern) tuple2 = default;
				videoByStageIdAndPattern2.Add((item, item2), masterLiveStageVideo);
			}
			return masterLiveStageVideo;
		}
	}
}
