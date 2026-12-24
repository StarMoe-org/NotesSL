using System.Collections.Generic;
using CriWare.Assets;
using CriWare.CriMana;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Video
{
	public class VideoPlayer
	{
		private readonly List<VideoInfo> _playingVideos = new List<VideoInfo>();

		private int _uniqueVideoId;

		private readonly Dictionary<int, VideoInfo> _playingVideoLookup = new Dictionary<int, VideoInfo>();

		private readonly List<VideoInfo> _videoInfoPool = new List<VideoInfo>();

		private readonly List<VideoInfo> _releasingVideos = new List<VideoInfo>();

		private int _releasingFrameCount;

		public VideoPlayer()
		{
			int num = 8;
			while (true)
			{
				_videoInfoPool.Add(new VideoInfo());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void ClearVideoAll()
		{
			int num = _playingVideos.Count;
			if (num + -1 >= 0)
			{
				while (true)
				{
					List<VideoInfo> playingVideos = _playingVideos;
					if (playingVideos.Count > num + -1)
					{
						ClearVideoInternal(playingVideos[num + -1].UniqueVideoId, _playingVideos);
					}
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
			}
			_playingVideoLookup.Clear();
			_releasingVideos.Clear();
		}

		public void ClearVideoByMasterId(long masterVideoID)
		{
			int num = _playingVideos.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				if (_playingVideos[num + -1].MasterVideoId == masterVideoID)
				{
					ClearVideoInternal(_playingVideos[num + -1].UniqueVideoId, _playingVideos);
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private void ClearVideoInternal(int uniqueVideoID, List<VideoInfo> videoList)
		{
			if (_playingVideoLookup.TryGetValue(uniqueVideoID, out var value))
			{
				bool flag = _playingVideoLookup.Remove(value.UniqueVideoId);
				bool flag2 = _releasingVideos.Remove(value);
				bool flag3 = videoList.Remove(value);
				VideoSource source = value.Source;
				VideoSource source2;
				if (source != null)
				{
					Player player = source._player;
					if (player != null)
					{
						player.Stop();
						source2 = value.Source;
					}
					else
					{
						source2 = value.Source;
					}
				}
				else
				{
					source2 = value.Source;
				}
				source2.Kill();
				ReleaseVideoInfoToPool(value);
			}
			else
			{
				Debug.LogWarning($"VideoInfo not found. UniqueVideoId: {uniqueVideoID}");
			}
		}

		public VideoInfo GetVideo(int uniqueID)
		{
			bool flag = _playingVideoLookup.TryGetValue(uniqueID, out var value);
			return value;
		}

		public int Prepare(long masterVideoID, CriManaUsmAsset usmAsset, float volume, bool uiRenderMode, bool autoStop, bool hasAudio, Vector2 size, string shaderName, bool advancedAudioMode = false, Player.TimerType timerType = Player.TimerType.Audio, int maxFrameDrop = 0)
		{
			SetupVideoInfo(masterVideoID, autoStop, hasAudio, size, VideoSource.CreateVideoSource(usmAsset, volume, uiRenderMode, shaderName, advancedAudioMode, timerType, 0u, maxFrameDrop)).Source?.Prepare();
			return _uniqueVideoId;
		}

		private VideoInfo SetupVideoInfo(long masterVideoID, bool autoStop, bool hasAudio, Vector2 size, VideoSource videoSource)
		{
			_uniqueVideoId++;
			VideoInfo videoInfoFromPool = GetVideoInfoFromPool();
			videoInfoFromPool.Setup(_uniqueVideoId, masterVideoID, autoStop, hasAudio, size, videoSource);
			_playingVideos.Add(videoInfoFromPool);
			_playingVideoLookup[videoInfoFromPool.UniqueVideoId] = videoInfoFromPool;
			return videoInfoFromPool;
		}

		private void StopVideo(VideoInfo video, List<VideoInfo> list)
		{
			if (list != null)
			{
				bool flag = list.Remove(video);
			}
			if (_playingVideoLookup.ContainsKey(video.UniqueVideoId))
			{
				bool flag2 = _playingVideoLookup.Remove(video.UniqueVideoId);
			}
			_releasingVideos.Add(video);
			_releasingFrameCount = AppTimeManager.GetFrameCount();
		}

		public void OnUpdateVideos()
		{
			ReleasePlayEndVideos();
			UpdatePlayingVideos();
		}

		private void ReleasePlayEndVideos()
		{
			if (_releasingFrameCount == AppTimeManager.GetFrameCount())
			{
				return;
			}
			foreach (VideoInfo releasingVideo in _releasingVideos)
			{
				VideoSource source = releasingVideo.Source;
				Player player = source._player;
				if (player != null)
				{
					player.Stop();
					source = releasingVideo.Source;
				}
				source.Kill();
				ReleaseVideoInfoToPool(releasingVideo);
			}
			List<VideoInfo> releasingVideos = _releasingVideos;
			_releasingFrameCount = 0;
			releasingVideos.Clear();
		}

		private void UpdatePlayingVideos()
		{
			int num = _playingVideos.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				VideoInfo videoInfo = _playingVideos[num + -1];
				videoInfo.OnUpdate();
				VideoSource source = videoInfo.Source;
				if ((source == null || source.IsPlayFinished()) && videoInfo.AutoStop)
				{
					StopVideo(_playingVideos[num + -1], _playingVideos);
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private VideoInfo GetVideoInfoFromPool()
		{
			List<VideoInfo> videoInfoPool = _videoInfoPool;
			int count = videoInfoPool.Count;
			VideoInfo result;
			if (count >= 1)
			{
				result = videoInfoPool[count + -1];
				List<VideoInfo> videoInfoPool2 = _videoInfoPool;
				videoInfoPool2.RemoveAt(videoInfoPool2.Count + -1);
			}
			else
			{
				result = new VideoInfo();
			}
			return result;
		}

		private void ReleaseVideoInfoToPool(VideoInfo videoInfo)
		{
			videoInfo.Reset();
			_videoInfoPool.Add(videoInfo);
		}

		public void ChangeVolume(float volume)
		{
			foreach (VideoInfo playingVideo in _playingVideos)
			{
				playingVideo.Source?.SetVolume(volume);
			}
		}
	}
}
