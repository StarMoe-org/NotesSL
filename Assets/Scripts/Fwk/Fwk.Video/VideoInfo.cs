using System;
using CriWare.Assets;
using CriWare.CriMana;
using Fwk.Sound;
using UnityEngine;

namespace Fwk.Video
{
	public class VideoInfo
	{
		private Action _onPlayFinished;

		private Vector2 _videoSize;

		public int UniqueVideoId { get; private set; }

		public long MasterVideoId { get; private set; }

		public bool AutoStop { get; private set; }

		public bool HasAudio { get; private set; }

		public VideoSource Source { get; private set; }

		public Material Material => Source?.Material;

		public bool IsOverrideAssetRendered
		{
			get
			{
				VideoSource videoSource = Source;
				if (videoSource != null)
				{
					return videoSource.IsOverrideAssetRendered;
				}
				return true;
			}
		}

		public Vector2 VideoSize
		{
			get
			{
				float num = _videoSize.x;
				float y;
				if (num > 0f)
				{
					y = _videoSize.y;
					if (y > 0f)
					{
						return new Vector2
						{
							x = num,
							y = y
						};
					}
				}
				VideoSource videoSource = Source;
				if (videoSource != null)
				{
					Vector2 displaySize = videoSource.GetDisplaySize();
					if (!(displaySize.x > 0f))
					{
						num = Vector2.zero.x;
						y = Vector2.zero.y;
					}
					else if (displaySize.y > 0f)
					{
						float x = displaySize.x;
						y = displaySize.y;
						num = x;
					}
					else
					{
						num = Vector2.zero.x;
						y = Vector2.zero.y;
					}
				}
				else
				{
					num = Vector2.zero.x;
					y = Vector2.zero.y;
				}
				return new Vector2
				{
					x = num,
					y = y
				};
			}
			private set
			{
				_videoSize = value;
			}
		}

		public void Reset()
		{
			UniqueVideoId = 0;
			MasterVideoId = 0L;
			AutoStop = false;
			HasAudio = false;
			Vector2 zero = Vector2.zero;
			Source = null;
			_videoSize = zero;
			_onPlayFinished = null;
		}

		public void Setup(int uniqueVideoId, long masterVideoId, bool autoStop, bool hasAudio, Vector2 size, VideoSource videoSource)
		{
			Source = videoSource;
			UniqueVideoId = uniqueVideoId;
			MasterVideoId = masterVideoId;
			AutoStop = autoStop;
			HasAudio = hasAudio;
			_videoSize = size;
		}

		public void Play()
		{
			Source?.Play();
		}

		public void Stop()
		{
			Source?.Stop();
		}

		public void Pause()
		{
			Source?.Pause();
		}

		public void Resume()
		{
			Source?.Resume();
		}

		public bool IsStopComplete()
		{
			return Source?.IsStopComplete() ?? true;
		}

		public bool IsPrep()
		{
			return Source?.IsPrep() ?? false;
		}

		public bool IsReady()
		{
			return Source?.IsReady() ?? false;
		}

		public bool IsPlaying()
		{
			return Source?.IsPlaying() ?? false;
		}

		public bool IsPlayFinished()
		{
			return Source?.IsPlayFinished() ?? true;
		}

		public bool IsPaused()
		{
			return Source?.IsPaused() ?? false;
		}

		public void SetCuePointCallback(VideoCuePointCallback callback)
		{
			Source?.SetCuePointCallback(callback);
		}

		public void RegisterPlayFinishedFunction(Action onPlayFinished)
		{
			Delegate obj = Delegate.Combine(_onPlayFinished, onPlayFinished);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onPlayFinished = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onPlayFinished = null;
			}
		}

		public void UnregisterPlayFinishedFunction(Action onPlayFinished)
		{
			Delegate obj = Delegate.Remove(_onPlayFinished, onPlayFinished);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onPlayFinished = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onPlayFinished = null;
			}
		}

		public void OnUpdate()
		{
			VideoSource videoSource = Source;
			if (videoSource == null)
			{
				return;
			}
			videoSource.OnUpdate();
			VideoSource videoSource2 = Source;
			if (videoSource2 == null || videoSource2.IsPlayFinished())
			{
				Action onPlayFinished = _onPlayFinished;
				if (onPlayFinished != null)
				{
					onPlayFinished();
					_onPlayFinished = null;
				}
			}
		}

		public void OverrideAsset(CriManaUsmAsset asset)
		{
			Source?.OverrideAsset(asset);
		}

		public void SetSoundInfo(ISoundInfo soundInfo)
		{
			Source?.SetSoundInfo(soundInfo);
		}
	}
}
