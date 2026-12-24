using System;
using Fwk.Sound;

namespace Fwk.Video
{
	public class SoundSyncedPlaybackClock : IUserPlaybackClock
	{
		private readonly ISoundInfo _soundInfo;

		private readonly double _offsetMs;

		private double _timeMs;

		public SoundSyncedPlaybackClock(ISoundInfo soundInfo, double contentOffsetSeconds = 0.0)
		{
			_soundInfo = soundInfo;
			_offsetMs = contentOffsetSeconds * 1000.0;
		}

		public double TickMs(bool isVideoPlaying, double deltaTimeMs)
		{
			double num6;
			if (isVideoPlaying)
			{
				if (TryGetSyncedAudioMs(out var audioMs))
				{
					double offsetMs = _offsetMs;
					double num = audioMs - offsetMs;
					double num2 = 0.0;
					double num3 = num;
					ulong num4 = (ulong)BitConverter.DoubleToInt64Bits(num3);
					ulong num5 = (ulong)BitConverter.DoubleToInt64Bits(num2);
					num6 = ((num3 == num2) ? BitConverter.Int64BitsToDouble((long)(num4 & num5)) : (((num4 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num4 & 0x8000000000000L) == 0L) ? BitConverter.Int64BitsToDouble((long)(num4 | 0x8000000000000L)) : (((num5 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num5 & 0x8000000000000L) == 0L) ? BitConverter.Int64BitsToDouble((long)(num5 | 0x8000000000000L)) : (((num4 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? (((num5 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? BitConverter.Int64BitsToDouble((long)(num4 | 0x8000000000000L)) : BitConverter.Int64BitsToDouble((long)num5)) : (((num5 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? (((num4 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? BitConverter.Int64BitsToDouble((long)(num5 | 0x8000000000000L)) : BitConverter.Int64BitsToDouble((long)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = _timeMs + deltaTimeMs;
				}
				_timeMs = num6;
			}
			else
			{
				num6 = _timeMs;
			}
			return num6;
		}

		protected virtual bool TryGetSyncedAudioMs(out double audioMs)
		{
			ISoundInfo soundInfo = _soundInfo;
			audioMs = 0.0;
			if (soundInfo != null)
			{
				if (soundInfo.Source == null)
				{
					return false;
				}
				long timeSyncedWithAudio = _soundInfo.Playback.GetTimeSyncedWithAudio();
				if ((ulong)timeSyncedWithAudio >> 63 << 63 != 0L)
				{
					return false;
				}
				if (_soundInfo.IsPlayFinished())
				{
					return false;
				}
				audioMs = timeSyncedWithAudio;
				return true;
			}
			return false;
		}
	}
}
