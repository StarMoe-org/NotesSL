using System;
using App.LiveBase;
using App.LiveLogic;
using Fwk;
using UnityEngine;

namespace App.Live
{
	public abstract class LiveStartStateNodeBase : LiveStateNodeBase
	{
		protected abstract Type NextStateType { get; }

		protected virtual bool IsEnterChangeNextState => true;

		protected virtual bool SkipStartMusicScoreDirection => false;

		protected virtual bool SkipActivateLiveUI => false;

		public LiveStartStateNodeBase(LiveStateProperty property)
			: base(property)
		{
		}

		public sealed override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_property.LiveSoundPlayer.StopStartCheer();
			_property.LiveSoundPlayer.StopFinishCheer(0f);
			PlayMusic();
			_property.LiveExecutor.StartLive();
			OnEnter();
			long musicLength = _property.LiveSoundPlayer.GetMusicLength();
			RefreshRate refreshRateRatio = Screen.currentResolution.refreshRateRatio;
			NoteResultRecorder noteResultRecorder = _property.NoteResultRecorder;
			if (IsEnterChangeNextState)
			{
				finiteStateMachine.ChangeState(NextStateType);
			}
			if (!SkipActivateLiveUI)
			{
				_property.LiveViewPresenter.SetActiveLiveUI();
			}
			if (!SkipStartMusicScoreDirection)
			{
				_property.LiveViewPresenter.OnStartMusicScore();
			}
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void PlayMusic()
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
			if (_property.BootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				LiveDebugServiceLocator.Service.SetGekisouLogRecorder(_property.GekisouLogRecorder);
			}
		}

		protected void TryBindMusicVideo()
		{
			if ((_property.BootData.View.LiveViewSettings.ScreenMode | LiveScreenMode.MV) == LiveScreenMode.MV)
			{
				_property.LiveResourceContainer.LiveBackgroundMovieVideoInfo?.SetSoundInfo(_property.LiveSoundPlayer.CurrentMusicSoundInfo);
			}
		}
	}
}
