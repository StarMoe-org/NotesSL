using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.AudioInterruption;
using App.BluetoothAudio;
using App.Live.Presenter;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using App.Network;
using App.Options;
using App.UI;
using App.Utility;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FTLiveSimulator;
using Fwk;
using Fwk.Cam;
using Fwk.Config;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Input;
using Fwk.Master;
using Fwk.Resource;
using Fwk.UI;
using Fwk.Utility;
using LiveLogger;
using NaughtyAttributes;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveEntryPoint : MonoBehaviour
	{
		[SerializeField]
		private LiveExecutor _liveExecutor;

		[SerializeField]
		private AssistLiveExecutor _assistLiveExecutor;

		[SerializeField]
		private LiveSoundPlayer _liveSoundPlayer;

		[SerializeField]
		private LiveView _liveView;

		[SerializeReference]
		private LiveFiniteStateMachine _finiteStateMachine;

		[SerializeField]
		private float _speed = 1f;

		private LiveViewPresenter _liveViewPresenter;

		/// <summary>ReNotes：单人 Live 打完时把成绩交给应用，然后切到结算场景。</summary>
		public static Action<IReadOnlyLiveResult> SoloLiveCompleted;

		/// <summary>ReNotes：单人 Live 暂停时的歌曲时间（毫秒）、从头再来、打完时每个音符的判定，给应用做统计。</summary>
		public static Action<int> SoloLivePaused;

		public static Action SoloLiveRetried;

		public static Action<IReadOnlyDictionary<int, FTLiveSimulator.INoteSimulateResult>> SoloLiveJudged;

		private bool _postedQATools;

		private bool _qaLogPosted;

		private IDisposable _liveEnvironmentSettingDisposable;

		private InputRecorder? _inputRecorder;

		private LivePerformanceLogger? _livePerformanceLogger;

		private LiveLogRecorderContainer? _logRecordContainer;

		private string? _musicName;

		private long _musicMasterId;

		private bool _isApplicationPaused;

		public async UniTask<IDisposable> EntryAsync(CancellationToken token)
		{
			SingletonBehaviour<ResourceManager>.Instance.ClearUnusedCache();
			Resources.UnloadUnusedAssets();
			GC.Collect();
			LiveLog.ClearStackLogs();
			LiveTrackingLogger.Clear();
			LiveTrackingLogger.SetLiveUniqueId(UuidV7Generator.NewUuidV7().ToString());
			LiveView liveView = _liveView;
			_postedQATools = false;
			_qaLogPosted = false;
			_liveViewPresenter = new LiveViewPresenter(liveView);
			LiveLocalDataUtility.TryInitializeLocalData();
			IReadOnlyLiveBootData bootData = LiveDataCreator.CreateBootData();
			OptionPresetData currentPreset = SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset();
			LiveOptionSnapshot liveOptionSnapshot = new LiveOptionSnapshot();
			bool judgeDetailDisplay;
			if (currentPreset != null)
			{
				liveOptionSnapshot.NoteTiming = currentPreset.GetFloat(OptionItemType.NoteTiming);
				liveOptionSnapshot.ChartPosition = currentPreset.GetFloat(OptionItemType.ChartPosition);
				liveOptionSnapshot.FastSlowDisplay = currentPreset.GetBool(OptionItemType.FastSlowDisplay);
				liveOptionSnapshot.JudgeResultPositionType = currentPreset.GetInt(OptionItemType.JudgeResultPositionType);
				liveOptionSnapshot.JudgeDisplayPositionPattern = currentPreset.GetInt(OptionItemType.JudgeDisplayPositionPattern);
				liveOptionSnapshot.JudgePosition = currentPreset.GetInt(OptionItemType.JudgePosition);
				liveOptionSnapshot.SlideOpacity = currentPreset.GetInt(OptionItemType.SlideOpacity);
				liveOptionSnapshot.GuideOpacity = currentPreset.GetInt(OptionItemType.GuideOpacity);
				liveOptionSnapshot.BackgroundBrightness = currentPreset.GetInt(OptionItemType.BackgroundBrightness);
				liveOptionSnapshot.MvModeBrightness = currentPreset.GetInt(OptionItemType.MvModeBrightness);
				liveOptionSnapshot.LaneOpacity = currentPreset.GetInt(OptionItemType.LaneOpacity);
				liveOptionSnapshot.GuidelineOpacity = currentPreset.GetInt(OptionItemType.GuidelineOpacity);
				liveOptionSnapshot.SystemBgmVolume = currentPreset.GetInt(OptionItemType.SystemBgmVolume);
				liveOptionSnapshot.SystemSeVolume = currentPreset.GetInt(OptionItemType.SystemSeVolume);
				liveOptionSnapshot.SystemVoiceVolume = currentPreset.GetInt(OptionItemType.SystemVoiceVolume);
				liveOptionSnapshot.LiveMusicVolume = currentPreset.GetInt(OptionItemType.LiveMusicVolume);
				liveOptionSnapshot.LiveNoteSeVolume = currentPreset.GetInt(OptionItemType.LiveNoteSeVolume);
				liveOptionSnapshot.LiveSeVolume = currentPreset.GetInt(OptionItemType.LiveSeVolume);
				liveOptionSnapshot.LiveVoiceVolume = currentPreset.GetInt(OptionItemType.LiveVoiceVolume);
				liveOptionSnapshot.BackgroundSwitch = currentPreset.GetInt(OptionItemType.BackgroundSwitch);
				liveOptionSnapshot.MeasureLineDisplay = currentPreset.GetBool(OptionItemType.MeasureLineDisplay);
				liveOptionSnapshot.GuidelineCount = currentPreset.GetInt(OptionItemType.GuidelineCount);
				liveOptionSnapshot.GekisouDisplay = currentPreset.GetInt(OptionItemType.GekisouDisplay);
				liveOptionSnapshot.GekisouDisplayPositionChange = currentPreset.GetBool(OptionItemType.GekisouDisplayPositionChange);
				judgeDetailDisplay = currentPreset.GetBool(OptionItemType.JudgeDetailDisplay);
			}
			else
			{
				liveOptionSnapshot.FastSlowDisplay = false;
				liveOptionSnapshot.NoteTiming = 0f;
				liveOptionSnapshot.ChartPosition = 0f;
				liveOptionSnapshot.BackgroundSwitch = 0;
				liveOptionSnapshot.JudgeResultPositionType = 0;
				liveOptionSnapshot.JudgeDisplayPositionPattern = 0;
				liveOptionSnapshot.JudgePosition = 0;
				liveOptionSnapshot.SlideOpacity = 60;
				liveOptionSnapshot.GuideOpacity = 60;
				liveOptionSnapshot.BackgroundBrightness = 100;
				liveOptionSnapshot.MvModeBrightness = 100;
				liveOptionSnapshot.LaneOpacity = 100;
				liveOptionSnapshot.MeasureLineDisplay = false;
				liveOptionSnapshot.GuidelineCount = 0;
				liveOptionSnapshot.GekisouDisplay = 0;
				liveOptionSnapshot.GuidelineOpacity = 100;
				liveOptionSnapshot.SystemBgmVolume = 100;
				liveOptionSnapshot.SystemSeVolume = 100;
				liveOptionSnapshot.SystemVoiceVolume = 100;
				liveOptionSnapshot.LiveMusicVolume = 100;
				liveOptionSnapshot.LiveNoteSeVolume = 100;
				liveOptionSnapshot.LiveSeVolume = 100;
				liveOptionSnapshot.LiveVoiceVolume = 100;
				liveOptionSnapshot.GekisouDisplayPositionChange = false;
				judgeDetailDisplay = false;
			}
			liveOptionSnapshot.JudgeDetailDisplay = judgeDetailDisplay;
			liveOptionSnapshot.LiveScreenMode = (int)SingletonBase<LocalData>.Instance.PersistData.LatestLiveScreenMode;
			LiveTrackingLogger.SetOptionSnapshot(liveOptionSnapshot);
			_liveExecutor = new LiveExecutor();
			IReadOnlyLiveSettings liveSettings = bootData.Gameplay.LiveSettings;
			LiveRandom.GenerateAndSetSeed();
			_inputRecorder = new InputRecorder(bootData.Music.UseMusic.MasterId.ToString(), bootData.Music.MusicScoreDifficulty.ToString(), liveSettings.LaneCountMax);
			int frameRate = bootData.Gameplay.LivePlaySettings.FrameRate;
			_livePerformanceLogger = new LivePerformanceLogger(bootData.Music.UseMusic.MusicName, frameRate);
			_logRecordContainer = new LiveLogRecorderContainer(_inputRecorder, new NoteResultRecorder(), new GekisouLogRecorder(0), new GekisouRankBonusRecorder(), _livePerformanceLogger);
			_musicName = bootData.Music.UseMusic.MusicName;
			long masterId = bootData.Music.UseMusic.MasterId;
			LiveLogRecorderContainer logRecordContainer = _logRecordContainer;
			_musicMasterId = masterId;
			_liveSoundPlayer = new LiveSoundPlayer();
			_liveEnvironmentSettingDisposable = SetLiveEnvironment(frameRate);
			_finiteStateMachine = CreateFiniteStateMachine(bootData, _logRecordContainer);
			_finiteStateMachine.Execute();
			SingletonBase<InputManager>.Instance.RegisterBackKeyTappedFunction(OnBackKeyTapped);
			AudioSessionInterruptionDetector.Init();
			AudioSessionInterruptionDetector.OnInterruption += OnAudioSessionInterruption;
			BluetoothAudioDetector.OnChanged -= OnBluetoothAudioChanged;
			BluetoothAudioDetector.OnChanged += OnBluetoothAudioChanged;
			SingletonBase<SystemMessageManager>.Instance.SetOverlay();
			SingletonBehaviour<CommonDialogManager>.Instance.SetOverlay();
			return new LiveHandler(() =>
			{
				SingletonBase<SystemMessageManager>.Instance.RestoreOverlay();
				SingletonBehaviour<CommonDialogManager>.Instance.RestoreOverlay();
				AudioSessionInterruptionDetector.OnInterruption -= OnAudioSessionInterruption;
				BluetoothAudioDetector.OnChanged -= OnBluetoothAudioChanged;
				SingletonBase<InputManager>.Instance.UnregisterBackKeyTappedFunction(OnBackKeyTapped);
				_liveEnvironmentSettingDisposable?.Dispose();
				OnShutdown();
			});
		}

		private void OnShutdown()
		{
			LiveDebugServiceLocator.Service.Dispose();
			_liveSoundPlayer.Shutdown();
			_finiteStateMachine.Shutdown();
		}

		private void OnCompleteLive(IReadOnlyLiveResult result)
		{
			OnCompleteSoloLiveAsync(result).Forget();
		}

		private async UniTask OnCompleteSoloLiveAsync(IReadOnlyLiveResult result)
		{
			try
			{
				await OnCompleteSoloLiveInternalAsync(result);
			}
			catch (Exception ex)
			{
				if (ex is object)
				{
					throw;
				}
				throw ex;
			}
		}

		private async UniTask OnCompleteSoloLiveInternalAsync(IReadOnlyLiveResult result)
		{
			SingletonBehaviour<CameraManager>.Instance.MainCamera.Activate();
			UniTask hideTask = _liveViewPresenter.DeactivateAsync();
			SoloLiveCompleted?.Invoke(result);
			await hideTask;
			ChangeScene(goResult: true);
		}

		private void OnForceCompleteLive(LiveMode liveMode, SoloLiveMode liveSubMode)
		{
			ChangeScene(goResult: false);
		}

		private void ChangeScene(bool goResult)
		{
			if (!SingletonBehaviour<GameMain>.ExistsInstance() || SoftwareReset.IsExecuting || SingletonBehaviour<GameSceneManager>.Instance.IsChangingScene)
			{
				return;
			}
			SingletonBehaviour<GameSceneManager>.Instance.ChangeScene(goResult ? "Result" : "Home");
		}

		public void OnUpdate(float deltaTime)
		{
			try
			{
				_finiteStateMachine.Update(deltaTime);
			}
			catch (Exception ex)
			{
				LiveLog.LogException(ex);
				throw new AppIgnoredException(ex.Message, ex);
			}
		}

		public void OnLateUpdate(float deltaTime)
		{
			_finiteStateMachine.LateUpdate(deltaTime);
		}

		private void OnBackKeyTapped()
		{
			_finiteStateMachine?.OnBackKeyTapped();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (_isApplicationPaused != pauseStatus)
			{
				LiveFiniteStateMachine finiteStateMachine = _finiteStateMachine;
				_isApplicationPaused = pauseStatus;
				finiteStateMachine?.OnApplicationPause(pauseStatus);
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			bool isApplicationPaused = _isApplicationPaused;
			if (hasFocus)
			{
				if (isApplicationPaused)
				{
					LiveFiniteStateMachine finiteStateMachine = _finiteStateMachine;
					_isApplicationPaused = false;
					finiteStateMachine?.OnApplicationPause(pauseStatus: false);
				}
			}
			else if (!isApplicationPaused)
			{
				LiveFiniteStateMachine finiteStateMachine2 = _finiteStateMachine;
				_isApplicationPaused = true;
				finiteStateMachine2?.OnApplicationPause(pauseStatus: true);
			}
		}

		private void OnAudioSessionInterruption(bool began)
		{
			bool isApplicationPaused = _isApplicationPaused;
			if (began)
			{
				if (!isApplicationPaused)
				{
					LiveFiniteStateMachine finiteStateMachine = _finiteStateMachine;
					_isApplicationPaused = true;
					finiteStateMachine?.OnApplicationPause(pauseStatus: true);
				}
			}
			else if (isApplicationPaused)
			{
				LiveFiniteStateMachine finiteStateMachine2 = _finiteStateMachine;
				_isApplicationPaused = false;
				finiteStateMachine2?.OnApplicationPause(pauseStatus: false);
			}
		}

		private void OnBluetoothAudioChanged(bool isConnected)
		{
			SingletonBase<SystemMessageManager>.Instance.ShowMessageByTextId(isConnected ? "ui_bluetooth_connected_message" : "ui_bluetooth_disconnected_message");
			_finiteStateMachine?.OnApplicationPause(pauseStatus: true);
		}

		private LiveFiniteStateMachine CreateFiniteStateMachine(IReadOnlyLiveBootData bootData, LiveLogRecorderContainer logRecordContainer)
		{
			return new SoloLiveFiniteStateMachine(bootData, _liveViewPresenter, _liveExecutor, _liveSoundPlayer, OnCompleteLive, OnForceCompleteLive, logRecordContainer, _speed);
		}

		private IDisposable SetLiveEnvironment(int frameRate)
		{
			IDisposable sleepTimeout = SingletonBehaviour<ScreenManager>.Instance.DisableSleepTimeout();
			IDisposable liveFrameRate = SetLiveFrameRate(frameRate);
			IDisposable tapEffDisableDisposer = TapDragFeedbacker.Disable();
			IDisposable deferRecordWrites = AppLogger.DeferRecordWrites();
			return new DisposableAction(() =>
			{
				deferRecordWrites.Dispose();
				liveFrameRate?.Dispose();
				tapEffDisableDisposer.Dispose();
				sleepTimeout.Dispose();
			});
		}

		private static IDisposable SetLiveFrameRate(int frameRate)
		{
			GameConfig instance = SingletonBehaviour<GameConfig>.Instance;
			int originalFrameRateValue;
			if ((originalFrameRateValue = Application.targetFrameRate) == frameRate)
			{
				return null;
			}
			instance.SetFrameRateValue(frameRate);
			return new DisposableAction(() =>
			{
				SingletonBehaviour<GameConfig>.Instance.SetFrameRateValue(originalFrameRateValue);
			});
		}
	}
}
