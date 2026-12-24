using System;
using App.Video;
using CriWare.Assets;
using DG.Tweening;
using Fwk.UI;
using Fwk.Video;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
	[RequireComponent(typeof(Image))]
	[RequireComponent(typeof(CanvasGroup))]
	public class UIVideoImage : UIPart, IUIVideoImage
	{
		[SerializeField]
		private Graphic _videoTarget;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private CanvasGroup _shadowCanvasGroup;

		[SerializeField]
		private bool _isOverrideSize;

		[SerializeField]
		private Vector2 _resourceSize;

		private VideoInfo _videoInfo;

		private Action _onPlayFinished;

		private Tween _fadeTween;

		private Vector2 _defaultSize;

		private AspectRatioFitter _aspectRatioFitter;

		private bool _useAspectFit;

		private bool _resumeOnApplicationUnpause;

		public void SetVideo(VideoInfo videoInfo)
		{
			if (_useAspectFit)
			{
				AspectRatioFitter aspectRatioFitter = _aspectRatioFitter;
				Vector2 videoSize = videoInfo.VideoSize;
				Vector2 videoSize2 = videoInfo.VideoSize;
				aspectRatioFitter.aspectRatio = videoSize.x / videoSize2.y;
			}
			else if (_isOverrideSize)
			{
				Vector2 sizeDelta = _videoTarget.rectTransform.sizeDelta;
				Graphic videoTarget = _videoTarget;
				_defaultSize = sizeDelta;
				videoTarget.rectTransform.sizeDelta = videoInfo.VideoSize;
			}
			Material material = videoInfo.Material;
			_videoTarget.material = material;
			_videoInfo = videoInfo;
			Vector2 videoSize3 = videoInfo.VideoSize;
			Action onPlayFinished = _onPlayFinished;
			_resourceSize = videoSize3;
			videoInfo.RegisterPlayFinishedFunction(onPlayFinished);
		}

		[Button(null, EButtonEnableMode.Always)]
		public void Play()
		{
			_videoInfo?.Play();
		}

		public void Pause()
		{
			_videoInfo?.Pause();
		}

		public void Resume()
		{
			_videoInfo?.Resume();
		}

		public void Stop()
		{
			_videoInfo?.Stop();
		}

		public bool IsStopComplete()
		{
			return _videoInfo?.IsStopComplete() ?? true;
		}

		public void SetActive(bool isActive)
		{
			_fadeTween?.Kill();
			_fadeTween = null;
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
			_canvasGroup.blocksRaycasts = isActive;
		}

		public void SetBrightness(float brightness)
		{
			if (!(_shadowCanvasGroup == null))
			{
				_shadowCanvasGroup.alpha = 1f - brightness;
			}
		}

		protected override void OnKilled()
		{
			VideoInfo videoInfo = _videoInfo;
			if (videoInfo != null)
			{
				videoInfo.UnregisterPlayFinishedFunction(_onPlayFinished);
				_videoInfo = null;
			}
			Tween fadeTween = _fadeTween;
			if (fadeTween != null)
			{
				fadeTween.Kill();
				_fadeTween = null;
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			VideoInfo videoInfo = _videoInfo;
			if (videoInfo == null)
			{
				return;
			}
			if (pauseStatus)
			{
				if (videoInfo.IsPlaying() && !_videoInfo.IsPaused())
				{
					VideoInfo videoInfo2 = _videoInfo;
					_resumeOnApplicationUnpause = true;
					videoInfo2?.Pause();
				}
			}
			else if (_resumeOnApplicationUnpause)
			{
				_resumeOnApplicationUnpause = false;
				videoInfo.Resume();
			}
		}
	}
}
