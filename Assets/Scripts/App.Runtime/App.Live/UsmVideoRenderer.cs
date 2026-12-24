using System;
using App.UI;
using App.Video;
using Fwk.Video;
using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(Renderer))]
	public class UsmVideoRenderer : MonoBehaviour, IUIVideoImage, ILivePausable
	{
		[SerializeField]
		private int _sortingOrder;

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private Renderer[] _optionalRenderers;

		private VideoInfo? _videoInfo;

		private Action _onPlayFinished;

		public bool IsPlaying { get; private set; }

		public void SetVideo(VideoInfo videoInfo)
		{
			if (videoInfo != null)
			{
				Material material = videoInfo.Material;
				_renderer.material = material;
				_renderer.sortingOrder = _sortingOrder;
				Renderer[] optionalRenderers = _optionalRenderers;
				if (optionalRenderers.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						Renderer renderer = optionalRenderers[(nint)num];
						renderer.material = material;
						renderer.sortingOrder = _sortingOrder;
						if (num2 + 1 >= optionalRenderers.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					_videoInfo = videoInfo;
					videoInfo.RegisterPlayFinishedFunction(_onPlayFinished);
				}
				else
				{
					_videoInfo = videoInfo;
					videoInfo.RegisterPlayFinishedFunction(_onPlayFinished);
				}
			}
			else
			{
				Debug.LogWarning("[UsmVideoRenderer]videoInfo is null");
			}
		}

		public void Play()
		{
			VideoInfo videoInfo = _videoInfo;
			IsPlaying = true;
			videoInfo?.Play();
		}

		public void Pause()
		{
			VideoInfo videoInfo = _videoInfo;
			IsPlaying = false;
			videoInfo?.Pause();
		}

		public void Resume()
		{
			VideoInfo videoInfo = _videoInfo;
			IsPlaying = false;
			videoInfo?.Resume();
		}

		public void Stop()
		{
			VideoInfo videoInfo = _videoInfo;
			IsPlaying = false;
			videoInfo?.Stop();
		}

		public bool IsStopComplete()
		{
			return _videoInfo?.IsStopComplete() ?? true;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActiveFast(isActive);
		}

		public void ResetVideo()
		{
			_renderer.material = null;
			Renderer[] optionalRenderers = _optionalRenderers;
			if (optionalRenderers.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					optionalRenderers[(nint)num].material = null;
					if (num2 + 1 >= optionalRenderers.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				_videoInfo = null;
				SetActive(isActive: false);
			}
			else
			{
				_videoInfo = null;
				SetActive(isActive: false);
			}
		}
	}
}
