using App.LiveLogic;
using Fwk.Sound;

namespace App.Live
{
	public class MusicSyncTimeProvider : IMusicSyncTimeProvider
	{
		private ISoundInfo _soundInfo;

		private long _syncTime;

		public void SetSoundInfo(ISoundInfo soundInfo)
		{
			_soundInfo = soundInfo;
			_syncTime = -1L;
		}

		public long GetMusicSyncTimeMillSeconds()
		{
			ISoundInfo soundInfo = _soundInfo;
			return (soundInfo == null) ? (-1L) : ((!soundInfo.IsPlaying()) ? _syncTime : (_syncTime = _soundInfo.Playback.GetTimeSyncedWithAudio()));
		}

		public bool IsPlayingMusic()
		{
			return _soundInfo?.IsPlaying() ?? false;
		}
	}
}
