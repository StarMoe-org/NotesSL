using System;
using Fwk.Sound;
using Fwk.Video;
using UnityEngine;

namespace App.Video
{
	internal sealed class MemberCardVideoClock : IUserPlaybackClock
	{
		private readonly ISoundInfo _soundInfo;

		private double _timeMs;

		private double _contentOffsetMs;

		internal int _lastAdvancedFrame = -1;

		internal bool _started;

		public double TimeMs => _timeMs;

		public MemberCardVideoClock(ISoundInfo soundInfo)
		{
			_soundInfo = soundInfo;
		}

		public void SetContentOffset(double contentOffsetSeconds)
		{
			_contentOffsetMs = Math.Max(0.0, contentOffsetSeconds * 1000.0);
		}

		public void SkipTo(double contentOffsetSeconds)
		{
			_contentOffsetMs = (_timeMs = Math.Max(0.0, contentOffsetSeconds * 1000.0));
		}

		public double TickMs(bool isVideoPlaying, double deltaTimeMs)
		{
			int frameCount = Time.frameCount;
			if (frameCount != _lastAdvancedFrame)
			{
				if (!_started)
				{
					return Math.Max(0.0, _timeMs - _contentOffsetMs);
				}
				if (!isVideoPlaying)
				{
					return Math.Max(0.0, _timeMs - _contentOffsetMs);
				}
				_lastAdvancedFrame = frameCount;
				double? soundTimeMs = GetSoundTimeMs();
				double timeMs = _timeMs;
				_timeMs = ((!soundTimeMs.HasValue) ? (timeMs + Math.Min(Math.Max(0.0, deltaTimeMs), 100.0)) : Math.Max(timeMs, soundTimeMs.Value));
			}
			return Math.Max(0.0, _timeMs - _contentOffsetMs);
		}

		private double? GetSoundTimeMs()
		{
			ISoundInfo soundInfo = _soundInfo;
			double? result;
			if (soundInfo != null)
			{
				if (soundInfo.Source == null)
				{
					result = null;
				}
				else if (_soundInfo.IsPlayFinished())
				{
					result = null;
				}
				else
				{
					long timeSyncedWithAudio = _soundInfo.Playback.GetTimeSyncedWithAudio();
					if ((ulong)timeSyncedWithAudio >> 63 << 63 != 0L)
					{
						result = null;
					}
					else
					{
						result = null;
						result = timeSyncedWithAudio;
					}
				}
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
