using System.Threading;
using CriWare;
using CriWare.Assets;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Video
{
	public class VideoManager : SingletonBehaviour<VideoManager>, IVideoVolumeManager
	{
		private VideoPlayer _videoPlayer;

		private bool _isInitialized;

		protected override void OnDestroySingleton()
		{
			CriManaPlugin.FinalizeLibrary();
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			_videoPlayer?.ClearVideoAll();
			_isInitialized = false;
			return UniTask.CompletedTask;
		}

		public void ClearVideoByMasterId(long masterVideoID)
		{
			_videoPlayer.ClearVideoByMasterId(masterVideoID);
		}

		public void Boot()
		{
			CriManaPlugin.OnBeforeInitialize += CriManaVp9.SetupVp9Decoder;
			CriManaPlugin.InitializeLibrary();
			_videoPlayer = new VideoPlayer();
			_isInitialized = true;
		}

		public VideoInfo GetVideo(int uniqueID)
		{
			return _videoPlayer.GetVideo(uniqueID);
		}

		public int Prepare(long masterVideoID, CriManaUsmAsset usmAsset, bool autoStop, bool hasAudio, Vector2 size, float volume, bool uiRenderMode = true, string shaderName = null, bool advancedAudioMode = false, Player.TimerType timerType = Player.TimerType.Audio, int maxFrameDrop = 0)
		{
			if (_isInitialized)
			{
				return _videoPlayer.Prepare(masterVideoID, usmAsset, volume, uiRenderMode, autoStop, hasAudio, size, shaderName, advancedAudioMode, timerType, maxFrameDrop);
			}
			return -1;
		}

		public void OnUpdate()
		{
			if (_isInitialized)
			{
				_videoPlayer.OnUpdateVideos();
			}
		}

		public void ChangeVolume(float volume)
		{
			_videoPlayer.ChangeVolume(volume);
		}
	}
}
