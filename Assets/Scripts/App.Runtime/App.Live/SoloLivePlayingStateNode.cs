using System;
using System.Collections.Generic;
using App.Live.GameView;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	[Serializable]
	public class SoloLivePlayingStateNode : LivePlayingStateNodeBase
	{
		private int _simulateTimeMsCache;

		internal float _playSpeed;

		internal bool _wasAllPerfect = true;

		private float? _pendingSliderValue;

		private bool _hasSliderPreview;

		protected override Type LiveCompleteNextStateType => typeof(SoloLiveFinishDirectionStateNode);

		protected override int MyPlayerIndex => 0;

		public SoloLivePlayingStateNode(LiveStateProperty property, float playSpeed)
			: base(property)
		{
			_playSpeed = playSpeed;
		}

		protected override void OnCompleteLive()
		{
			base.OnCompleteLive();
			IReadOnlyList<SkillEffectActivationInfo> skillActivationHistory = _skillActivationRecorder.GetSkillActivationHistory();
			_property.LiveResultCache.SkillActivations = new List<SkillEffectActivationInfo>(skillActivationHistory);
			IReadOnlyList<BattleLiveLogSnapshot> battleLiveLogSnapshots = _property.LiveExecutor.GenerateBattleLiveLogSnapshots(10000, skillActivationHistory);
			_property.LiveResultCache.BattleLiveLogSnapshots = battleLiveLogSnapshots;
		}

		protected override void OnEnter()
		{
			LiveStateProperty property = _property;
			_wasAllPerfect = true;
			property.LiveViewPresenter.UI.SetChallengeAssistMode(_property.ChallengeAssistMode);
			_property.LiveViewPresenter.UI.SetPauseAction(OnClickPause, _property.BootData.Gameplay.LivePlaySettings.PauseActionType);
			LiveDebugServiceLocator.Service.RegisterPlayingCallbacks(_property.LiveInputProvider, OnClickPauseFromMusicControl, OnClickPlayFromMusicControl, OnClickMoveBarFromMusicControl, OnClickMoveTimeFromMusicControl, OnChangeTimeSliderFromMusicControl, OnUpSliderFromMusicControl, OnClickGuideViewFromLaneJudgementContent, OnClickSetupFromLaneJudgementContent, OnChangeLifeDiff, OnClickForceClearFromForceClearContent);
			LiveDebugServiceLocator.Service.RegisterOnChangePlaySpeed(OnChangePlaySpeed);
		}

		protected override void OnExit()
		{
			_property.LiveViewPresenter.UI.ClearPauseAction();
			LiveDebugServiceLocator.Service.UnregisterPlayingCallbacks();
		}

		protected override void OnUpdateLiveAfter(IReadOnlyLiveFrameResult frameResult, float deltaTime)
		{
			_skillActivationRecorder.RecordSkillActivations(frameResult?.SkillFrameResult, _property.LiveDataContainer.MemberDataContainer.SelfMemberSkillOrderIndexList);
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			_simulateTimeMsCache = executorFrameResult.GetSimulateTimeMs();
			CheckChallengeAssistAutoRetry(executorFrameResult);
		}

		private void CheckChallengeAssistAutoRetry(IReadOnlyLiveExecutorFrameResult executorResult)
		{
			if (!_property.IsChallengeAssistActive || IsFinishedAllNote || executorResult.FinishedAllNoteUpdate)
			{
				return;
			}
			switch (_property.ChallengeAssistMode)
			{
			default:
				return;
			case ChallengeAssistMode.FullCombo:
				if (!executorResult.GetCurrentFrameResetCombo())
				{
					return;
				}
				break;
			case ChallengeAssistMode.AllPerfect:
			{
				bool isAllPerfect = executorResult.IsAllPerfect;
				bool wasAllPerfect = _wasAllPerfect;
				_wasAllPerfect = isAllPerfect;
				if (!isAllPerfect && wasAllPerfect)
				{
					break;
				}
				return;
			}
			}
			_property.LiveSoundPlayer.ClearCheerCache();
			_property.LiveSoundPlayer.StopLongLineSe();
			_finiteStateMachine.ChangeState<SoloLiveRetryStateNode>(new ChallengeAssistRetryParam());
		}

		protected override bool ShouldContinueUpdateAfterMusicStop()
		{
			return !IsFinishedAllDirection();
		}

		protected override void OnUpdateView(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			base.OnUpdateView(deltaTime, frameResult);
			LiveDebugServiceLocator.Service.UpdateDebugWindow(frameResult);
		}

		protected override void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				ChangeToPauseState();
			}
		}

		protected override void OnBackKeyTapped()
		{
			OnClickPause();
		}

		private void OnClickPause()
		{
			ChangeToPauseState();
		}

		private void ChangeToPauseState()
		{
			if (TryRequestPauseState())
			{
				PreserveContextForResume();
				_finiteStateMachine.ChangeState<SoloLivePauseStateNode>(new SoloLivePauseStateNode.Param(GetType()));
			}
		}

		private void OnClickPauseFromMusicControl()
		{
			_property.LiveSoundPlayer.PauseMusic();
			_property.LiveExecutor.Pause();
		}

		private void OnClickForceClearFromForceClearContent()
		{
			_property.LiveSoundPlayer.StopMusic();
			_property.LiveSoundPlayer.StopLongLineSe();
			CompleteLive();
		}

		private void OnClickPlayFromMusicControl()
		{
			if (_hasSliderPreview)
			{
				SeekToSimulateTimeMs(_simulateTimeMsCache);
				return;
			}
			LiveStateProperty property = _property;
			LiveExecutor liveExecutor = property.LiveExecutor;
			if (liveExecutor.IsPause())
			{
				property.LiveSoundPlayer.ResumeMusic();
				liveExecutor.Resume();
			}
		}

		private void OnClickMoveBarFromMusicControl(int bar)
		{
			IReadOnlyLiveMusicScore useMusicScore = _property.UseMusicScore;
			SeekToSimulateTimeMs(MusicScoreUtility.GetTimeMsFromBar(bar, 0f, useMusicScore.BpmChangeEventList, useMusicScore.BarChangeEventList));
		}

		private void OnClickMoveTimeFromMusicControl(float time)
		{
			int simulateTimeMs;
			if ((float)Math.Floor(time * 1000f) == float.PositiveInfinity)
			{
				simulateTimeMs = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(time * 1000f);
				simulateTimeMs = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			SeekToSimulateTimeMs(simulateTimeMs);
		}

		private void OnChangeTimeSliderFromMusicControl(float value)
		{
			float? num = null;
			num = value;
			LiveStateProperty property = _property;
			_pendingSliderValue = num;
			LiveExecutor liveExecutor = property.LiveExecutor;
			if (!liveExecutor.IsPause())
			{
				property.LiveSoundPlayer.StopMusic();
				liveExecutor.Pause();
				LiveDebugServiceLocator.Service.SetActivePlayButtonAndPauseButton(isPlaying: false);
			}
			float num2 = (float)Math.Floor((float)_musicTimeMsLength * value);
			int num3;
			if (num2 == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = num2;
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			int num5 = num3;
			liveExecutor.ResetFrameResult();
			liveExecutor.ResetNoteResultFromTimeMs(_simulateTimeMsCache, num5);
			IReadOnlyLiveExecutorFrameResult executorFrameResult = liveExecutor.SetTimeMs(num5);
			_frameResult.SetExecutorFrameResult(executorFrameResult);
			LiveGameView liveGameView = _property.LiveView.LiveGameView;
			liveGameView.StateInitialize();
			liveGameView.SkipLaneAnimation();
			_property.LiveViewPresenter.UpdateLiveSimulateFrame(0f, null, _frameResult);
			_simulateTimeMsCache = num5;
			_hasSliderPreview = true;
		}

		private void OnUpSliderFromMusicControl()
		{
			if (((float?)_pendingSliderValue).HasValue)
			{
				int musicTimeMsLength = _musicTimeMsLength;
				float value = _pendingSliderValue.Value;
				_pendingSliderValue = null;
				int simulateTimeMs;
				if ((float)Math.Floor(value * (float)musicTimeMsLength) == float.PositiveInfinity)
				{
					simulateTimeMs = int.MinValue;
				}
				else
				{
					float num = (float)Math.Floor(value * (float)musicTimeMsLength);
					simulateTimeMs = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				SeekToSimulateTimeMs(simulateTimeMs);
			}
		}

		private void SeekToSimulateTimeMs(int simulateTimeMs)
		{
		}

		private void OnChangePlaySpeed(float speed)
		{
			LiveStateProperty property = _property;
			_playSpeed = speed;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			if (liveSoundPlayer.CurrentMusicSoundInfo != null && liveSoundPlayer.CurrentMusicSoundInfo.IsPlaying())
			{
				long musicSyncTimeMillSeconds = liveSoundPlayer.MusicSyncTimeProvider.GetMusicSyncTimeMillSeconds();
				liveSoundPlayer.StopMusic();
				MarkMusicRestarted();
				PlayMusicWithSpeed((float)musicSyncTimeMillSeconds / 1000f);
			}
		}

		private void PlayMusicWithSpeed(float startTimeSec)
		{
			float playSpeed = _playSpeed;
			float epsilon = Mathf.Epsilon;
			float num = Math.Abs(1f - playSpeed);
			float num2 = Math.Abs(playSpeed);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = Math.Abs(playSpeed);
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			float playbackSpeed = ((!(num < num12)) ? _playSpeed : (-1f));
			IReadOnlyLiveMusic useMusic = _property.BootData.Music.UseMusic;
			bool flag = LiveDebugServiceLocator.Config.ShouldUseWavFromGoogleDrive();
			LiveStateProperty property = _property;
			if (flag)
			{
				property.LiveSoundPlayer.PlayMusic(useMusic.MusicSoundFilePath, startTimeSec, playbackSpeed);
			}
			else
			{
				property.LiveSoundPlayer.PlayMusic(useMusic.MusicMasterSoundId, startTimeSec, playbackSpeed);
			}
		}

		private void OnClickSetupFromLaneJudgementContent(float offsetProgress)
		{
			_property.LiveViewPresenter.SetNoteViewProgressOffset(offsetProgress);
		}

		private void OnClickGuideViewFromLaneJudgementContent(bool isGuide)
		{
			_property.LiveViewPresenter.SetActiveJudgementGuide(isGuide);
		}
	}
}
