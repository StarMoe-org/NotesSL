using System;
using App.LiveBase;

namespace App.Live
{
	public class SoloLiveStartStateNode : LiveStartStateNodeBase
	{
		private Type _nextStateType = typeof(SoloLivePlayingStateNode);

		private float _playSpeed;

		protected override Type NextStateType => _nextStateType;

		public SoloLiveStartStateNode(LiveStateProperty property, float _playSpeed)
			: base(property)
		{
			this._playSpeed = _playSpeed;
		}

		protected override void OnEnter()
		{
			LiveTrackingLogger.SetPlayStartUtcNow();
			if (_property.BootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				_nextStateType = typeof(SoloGekisouLivePlayingStateNode);
			}
		}

		protected override void PlayMusic()
		{
			IReadOnlyLiveMusic useMusic = _property.BootData.Music.UseMusic;
			bool flag = LiveDebugServiceLocator.Config.ShouldUseWavFromGoogleDrive();
			LiveStateProperty property = _property;
			if (flag)
			{
				property.LiveSoundPlayer.PlayMusic(useMusic.MusicSoundFilePath);
			}
			else
			{
				property.LiveSoundPlayer.PlayMusic(useMusic.MusicMasterSoundId);
			}
			TryBindMusicVideo();
			ILiveDebugService service = LiveDebugServiceLocator.Service;
			service.SetMusicLength((float)_property.LiveSoundPlayer.GetMusicLength() / 1000f);
			service.SetInputRecorder(_property.InputRecorder);
			service.SetNoteResultRecorder(_property.NoteResultRecorder);
			service.SetLiveExecutor(_property.LiveExecutor);
			if (_property.BootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				service.SetGekisouLogRecorder(_property.GekisouLogRecorder);
			}
		}
	}
}
