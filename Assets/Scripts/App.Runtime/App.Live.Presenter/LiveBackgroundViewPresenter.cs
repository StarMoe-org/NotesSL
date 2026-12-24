using System;
using System.Collections.Generic;
using System.Threading;
using App.Live.Background;
using App.Live.Data;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Master;
using Cysharp.Threading.Tasks;
using Live2DAnimation;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace App.Live.Presenter
{
	public class LiveBackgroundViewPresenter : IDisposable, ILivePausable
	{
		private readonly LiveBackgroundView _view;

		private readonly DistributeUpdateController _distributeUpdateController;

		private readonly Live2DDynamicDistributedUpdateScheduler _updateScheduler;

		private readonly LiveBackgroundCharacterMotionManager _characterMotionManager = new LiveBackgroundCharacterMotionManager();

		private readonly LiveBackgroundProfiler _profiler = new LiveBackgroundProfiler();

		private ILiveQualitySetting _qualitySetting;

		private ILiveDataContainer _dataContainer;

		private ILiveResourceContainer _resourceContainer;

		private bool _isLightweightMode;

		private bool _isCutinPlaying;

		private LiveBackgroundCharacter[] _characters;

		private LiveBackgroundCameraController _cameraController;

		private LiveBackgroundMonitor _monitor;

		private Live2DModelRenderTextureCreator _live2DModelRenderTextureCreator;

		private LiveBackgroundCharacterScreenChecker _screenChecker;

		private LiveBackgroundTimelineDirector _timelineDirector;

		private LiveBackgroundTimelineDirector _finishTimelineDirector;

		private LiveBackgroundTimelineAsset _finishTimelineAsset;

		private static readonly int _leftCameraIndex = 0;

		private static readonly int _rightCameraIndex = 1;

		private readonly int[] _subCameraMemberIndices;

		private readonly bool[] _isSubCameraCulled;

		private readonly bool[] _subCameraNeeded;

		private readonly Plane[] _frustumPlanes;

		private int _switchInterval;

		private LiveMode _liveMode;

		private float _positionRate;

		private float _cameraZ;

		private int _currentTargetMemberIndex;

		private bool _isCullingEnabled;

		private bool[] _prevInScreen;

		private bool _hardCutPending;

		private bool _isCameraActive;

		private float _deltaTimeCouonter;

		private App.Live.Background.LiveBackgroundCameraType _currentCameraType;

		private bool _isFarCamera;

		private bool _playedHideBackground;

		private bool _isFinishPullBackReserved;

		private LivePhaseType _prevPenlightPhase;

		private bool _isGekisouMoviePlaying;

		private bool _isGekisouEffectEnabled;

		private bool _isGekisouEntryDirectionEnabled;

		private bool _isShowStageEffect;

		private bool _isInitialized;

		private int LowerFPS
		{
			get
			{
				int backgroundCameraFPS = _qualitySetting.BackgroundCameraFPS;
				return (int)((uint)((backgroundCameraFPS < 0) ? (backgroundCameraFPS + 1) : backgroundCameraFPS) >> 1 << 1) >> 1;
			}
		}

		public bool IsFinishedHideBackground
		{
			get
			{
				if (_playedHideBackground)
				{
					return _view.IsFinishedHideBackground();
				}
				return false;
			}
		}

		private static bool IsMonitorCullingEnabled => true;

		public LiveBackgroundViewPresenter(LiveBackgroundView backgroundView)
		{
			int[] array = new int[2];
			int num = array.Length;
			array[0] = -1;
			array[1] = -1;
			_subCameraMemberIndices = array;
			_isSubCameraCulled = new bool[2];
			_subCameraNeeded = new bool[2];
			_frustumPlanes = new Plane[6];
			_currentTargetMemberIndex = -1;
			_switchInterval = 8;
			_positionRate = 0.5f;
			_cameraZ = 3f;
			_isGekisouEntryDirectionEnabled = true;
			_isShowStageEffect = true;
			_view = backgroundView;
			_distributeUpdateController = new DistributeUpdateController(_updateScheduler = new Live2DDynamicDistributedUpdateScheduler());
		}

		public void Initialize(Camera liveMainCamera, ILiveResourceContainer resourceContainer, ILiveDataContainer dataContainer, ILiveQualitySetting qualitySetting, IReadOnlyLiveViewSettings liveViewSettings, IReadOnlyLivePlaySettings livePlaySettings, int switchInterval = 8, bool isLightWeightMode = false, bool isGekisouEffectEnabled = false)
		{
			_switchInterval = switchInterval;
			_isCameraActive = true;
			_currentCameraType = App.Live.Background.LiveBackgroundCameraType.Init;
			_prevPenlightPhase = LivePhaseType.None;
			_resourceContainer = resourceContainer;
			_dataContainer = dataContainer;
			_qualitySetting = qualitySetting;
			Live2DDynamicDistributedUpdateScheduler updateScheduler = _updateScheduler;
			_isLightweightMode = isLightWeightMode;
			_isGekisouEffectEnabled = isGekisouEffectEnabled;
			updateScheduler.Clear();
			_updateScheduler.SetFps(livePlaySettings?.FrameRate ?? 60, qualitySetting.Live2DFPS);
			_characters = _view.Characters;
			_prevInScreen = new bool[_characters.Length];
			bool[] prevInScreen = _prevInScreen;
			int num = prevInScreen.Length;
			if (num >= 1)
			{
				ulong num2 = (uint)num;
				long num3 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
				int num4 = 0;
				long num5 = (long)num2;
				while (true)
				{
					if (num5 == 0L)
					{
						throw new IndexOutOfRangeException();
					}
					prevInScreen[num4] = true;
					if (num3 + -1L == 0L)
					{
						break;
					}
					num5 += -1L;
					num4++;
					num3 += -1L;
				}
			}
			_cameraController = _view.CameraController;
			_monitor = _view.Monitor;
			_live2DModelRenderTextureCreator = _view.Live2DModelRenderTextureCreator;
			LiveBackgroundView view = _view;
			_playedHideBackground = false;
			view.LetterboxView.Setup();
			_isInitialized = true;
			if (!isLightWeightMode)
			{
				_live2DModelRenderTextureCreator.Initialize();
				_characterMotionManager.Initialize();
				_cameraController.Initialize(qualitySetting.LiveBackgroundResolutionScale, qualitySetting.BackgroundCameraFPS);
				_cameraController.OnFinishChorusStartCamera = () =>
				{
					_monitor.SetCutinActive(isActive: false);
				};
				_cameraController.FitRenderTextureScreenScaleToFillScreen(liveMainCamera);
				_screenChecker = new LiveBackgroundCharacterScreenChecker(_cameraController.StageCamera);
				LiveBackgroundCameraController cameraController = _cameraController;
				_monitor.Initialize(resourceContainer, cameraController.StageCamera, _screenChecker);
				_finishTimelineAsset = _view.FinishTimelineAsset;
				_view.Initialize(liveMainCamera, resourceContainer, qualitySetting.LiveBackgroundResolutionScale, qualitySetting.BackgroundCameraFPS, _isLightweightMode);
				LiveBackgroundView view2 = _view;
				bool isShowStageEffect;
				if (liveViewSettings != null)
				{
					view2.SetBackgroundBrightness(liveViewSettings.BackgroundBrightness);
					isShowStageEffect = liveViewSettings.IsShowStageEffect;
				}
				else
				{
					view2.SetBackgroundBrightness(1f);
					isShowStageEffect = true;
				}
				_isShowStageEffect = isShowStageEffect;
			}
		}

		public void StateInitialize(bool immediateDefaultMotion = false)
		{
			if (!_isLightweightMode)
			{
				LiveBackgroundCharacterMotionManager characterMotionManager = _characterMotionManager;
				_isCullingEnabled = false;
				_isCutinPlaying = false;
				_isGekisouMoviePlaying = false;
				_hardCutPending = false;
				_isCameraActive = true;
				_isFinishPullBackReserved = false;
				_prevPenlightPhase = LivePhaseType.None;
				_isFarCamera = false;
				_playedHideBackground = false;
				_deltaTimeCouonter = 0f;
				_currentCameraType = App.Live.Background.LiveBackgroundCameraType.Init;
				characterMotionManager.PlayDefaultMotionAll(immediateDefaultMotion);
				_characterMotionManager.SetVocalSectionActive(active: false);
				ResetSideMonitorCulling();
				_cameraController.StateInitialize();
				_view.StateInitialize();
				_view.PenlightView.StateInitialize();
				_monitor.StateInitialize();
			}
		}

		public async UniTask RestartAsync(CancellationToken ct)
		{
			if (!_isLightweightMode)
			{
				StateInitialize(immediateDefaultMotion: true);
				await _monitor.RestartAsync(ct);
			}
		}

		public void Setup(App.Master.LiveBackgroundCameraType liveBackgroundCameraType, ILiveBackgroundTimelineAsset timelineAsset, IReadOnlyList<LiveBackgroundCharacterResourceInfo> liveBackgroundCharacterResourceInfos, float motionSpeedBaseBpm, float motionSpeedDeltaPerBpm, IEnumerable<(Color PenColor, int QuantityRatio)> penlightColorPairs, LiveStageLightSetting lightSetting, LiveMode liveMode)
		{
			bool isLightweightMode = _isLightweightMode;
			LiveBackgroundView view = _view;
			if (isLightweightMode)
			{
				view.gameObject.SetActive(value: false);
				_cameraController.SetActiveAllCamera(isActive: false);
				return;
			}
			view.Setup(_resourceContainer);
			SetupTimelineDirector(liveBackgroundCameraType, timelineAsset, _finishTimelineAsset);
			_view.PenlightView.Initialize(penlightColorPairs);
			_view.LightController.Initialize(lightSetting, _isShowStageEffect);
			_characterMotionManager.Setup(motionSpeedBaseBpm, motionSpeedDeltaPerBpm);
			LiveBackgroundCharacter[] characters = _characters;
			int num = characters.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					LiveBackgroundCharacter liveBackgroundCharacter = characters[(nint)num2];
					if (liveBackgroundCharacterResourceInfos != null && num2 < liveBackgroundCharacterResourceInfos.Count)
					{
						LiveBackgroundCharacterResourceInfo liveBackgroundCharacterResourceInfo = liveBackgroundCharacterResourceInfos[num3];
						ILiveQualitySetting qualitySetting = _qualitySetting;
						Live2DCharacterController controller = liveBackgroundCharacterResourceInfo.Controller;
						liveBackgroundCharacter.SetLive2D(controller, qualitySetting.Live2DPhysics);
						liveBackgroundCharacter.SetOption(liveBackgroundCharacterResourceInfo.Option);
						controller.SetDistributedUpdate(_updateScheduler);
						_characterMotionManager.RegisterCharacterInfo(liveBackgroundCharacterResourceInfo);
						_live2DModelRenderTextureCreator.Register(controller, liveBackgroundCharacter.CameraAnchor, liveBackgroundCharacter.Renderer, num3);
					}
					_timelineDirector?.SetCharacterAnchors(num3, liveBackgroundCharacter.Anchors);
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
					num3++;
				}
				int num4 = characters.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					uint num6 = (uint)num4;
					int num7 = 0;
					while (true)
					{
						if ((uint)num5 >= num6)
						{
							throw new IndexOutOfRangeException();
						}
						LiveBackgroundCharacterScreenChecker screenChecker = _screenChecker;
						if (screenChecker == null)
						{
							throw new NullReferenceException();
						}
						screenChecker.RegisterCharacter(characters[(nint)num5], num7);
						int num8 = characters.Length;
						if (num5 + 1L >= num8)
						{
							break;
						}
						num5++;
						num6 = (uint)num8;
						num7++;
					}
				}
			}
			ILiveQualitySetting qualitySetting2 = _qualitySetting;
			_distributeUpdateController.SetUpdateRate(qualitySetting2.Live2DFPS);
			ILiveQualitySetting qualitySetting3 = _qualitySetting;
			_live2DModelRenderTextureCreator.CreateTextures(qualitySetting3.LiveBackgroundResolutionScale);
			ILiveResourceContainer resourceContainer = _resourceContainer;
			_monitor.SetMVVideo(resourceContainer.LiveBackgroundMovieVideoInfo);
			_liveMode = liveMode;
			ApplyQualityBloomSettings();
		}

		private void ApplyQualityBloomSettings()
		{
			if (_qualitySetting != null)
			{
				VolumeProfile volumeProfile = _view.LiveStage.VolumeProfile;
				if (!(volumeProfile == null) && volumeProfile.TryGet<Bloom>(out var component))
				{
					QualityConstants.ApplyQualityBloomMaxIterations(component, _qualitySetting.Quality);
				}
			}
		}

		private void SetupTimelineDirector(App.Master.LiveBackgroundCameraType liveBackgroundCameraType, ILiveBackgroundTimelineAsset timelineAsset, ILiveBackgroundTimelineAsset _finishTimelineAsset)
		{
			if (!_isLightweightMode)
			{
				LiveBackgroundTimelineDirector original = liveBackgroundCameraType switch
				{
					App.Master.LiveBackgroundCameraType.Low => timelineAsset.LowPlayableDirectorPrefab, 
					App.Master.LiveBackgroundCameraType.Mid => timelineAsset.MidPlayableDirectorPrefab, 
					App.Master.LiveBackgroundCameraType.High => timelineAsset.HighPlayableDirectorPrefab, 
					_ => throw new ArgumentOutOfRangeException("liveBackgroundCameraType", liveBackgroundCameraType, null), 
				};
				if (_timelineDirector != null)
				{
					UnityEngine.Object.Destroy(_timelineDirector.gameObject);
				}
				LiveBackgroundTimelineDirector liveBackgroundTimelineDirector = (_timelineDirector = UnityEngine.Object.Instantiate(original, _view.transform));
				liveBackgroundTimelineDirector.Initialize();
				liveBackgroundTimelineDirector.SetMainCamera(_cameraController.GetTimelineBindCinemachineBrain());
				LiveBackgroundTimelineDirector original2 = liveBackgroundCameraType switch
				{
					App.Master.LiveBackgroundCameraType.Low => _finishTimelineAsset.LowPlayableDirectorPrefab, 
					App.Master.LiveBackgroundCameraType.Mid => _finishTimelineAsset.MidPlayableDirectorPrefab, 
					App.Master.LiveBackgroundCameraType.High => _finishTimelineAsset.HighPlayableDirectorPrefab, 
					_ => throw new ArgumentOutOfRangeException("liveBackgroundCameraType", liveBackgroundCameraType, null), 
				};
				if (_finishTimelineDirector != null)
				{
					UnityEngine.Object.Destroy(_finishTimelineDirector.gameObject);
				}
				LiveBackgroundTimelineDirector liveBackgroundTimelineDirector2 = (_finishTimelineDirector = UnityEngine.Object.Instantiate(original2, _view.transform));
				liveBackgroundTimelineDirector2.Initialize();
				liveBackgroundTimelineDirector2.SetMainCamera(_cameraController.GetFinishTimelineBindCinemachineBrain());
			}
		}

		public void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult frameResult, bool skipFinishDirection = false)
		{
			Stack<LiveBackgroundMotionCommand>.Enumerator enumerator = default;
			if (!_isInitialized || _isLightweightMode)
			{
				return;
			}
			float deltaTimeCouonter = _deltaTimeCouonter;
			LiveBackgroundCharacterMotionManager characterMotionManager = _characterMotionManager;
			_deltaTimeCouonter = deltaTimeCouonter + deltaTime;
			characterMotionManager?.ManualUpdate();
			if (!_isCameraActive)
			{
				return;
			}
			IReadOnlyLiveExecutorFrameResult readOnlyLiveExecutorFrameResult;
			IReadOnlyPresentationFrameResult readOnlyPresentationFrameResult;
			if (frameResult != null)
			{
				readOnlyLiveExecutorFrameResult = frameResult.ExecutorFrameResult;
				readOnlyPresentationFrameResult = frameResult.PresentationFrameResult;
			}
			else
			{
				readOnlyLiveExecutorFrameResult = null;
				readOnlyPresentationFrameResult = null;
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Timeline))
			{
				switch (_currentCameraType)
				{
				case App.Live.Background.LiveBackgroundCameraType.Timeline:
					_timelineDirector.ManualUpdate((float)(readOnlyLiveExecutorFrameResult?.GetSimulatePosition().TimeMs ?? 0) / 1000f);
					break;
				case App.Live.Background.LiveBackgroundCameraType.Finish:
					_finishTimelineDirector.ManualUpdate(_deltaTimeCouonter);
					break;
				}
			}
			if (frameResult != null)
			{
				IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
				if (gekisouFrameResult != null)
				{
					IReadOnlyGekisouRangeState currentGekisouRangeState = gekisouFrameResult.GetCurrentGekisouRangeState();
					bool isGekisouEffectEnabled = _isGekisouEffectEnabled;
					if (isGekisouEffectEnabled)
					{
						if (!_isGekisouEntryDirectionEnabled)
						{
							_isGekisouMoviePlaying = false;
						}
						else if (currentGekisouRangeState == null)
						{
							_isGekisouMoviePlaying = false;
						}
						else
						{
							_isGekisouMoviePlaying = currentGekisouRangeState.SimulateState == GekisouRangeSimulateState.Playing;
						}
					}
					else
					{
						_isGekisouMoviePlaying = isGekisouEffectEnabled;
					}
				}
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Camera))
			{
				if (readOnlyPresentationFrameResult != null)
				{
					LivePhaseType livePhaseType = readOnlyPresentationFrameResult.LivePhaseType;
					if (livePhaseType != _prevPenlightPhase)
					{
						_view.PenlightView.SetMotionType(livePhaseType);
						_prevPenlightPhase = livePhaseType;
					}
					if (livePhaseType <= LivePhaseType.ChorusEnd)
					{
						App.Live.Background.LiveBackgroundCameraType currentCameraType = _currentCameraType;
						switch (livePhaseType)
						{
						case LivePhaseType.ChorusEnd:
							_monitor.SetCutinActive(isActive: false);
							if (currentCameraType != App.Live.Background.LiveBackgroundCameraType.FinishPullBack)
							{
								_cameraController.SetCamera(App.Live.Background.LiveBackgroundCameraType.Timeline);
							}
							_view.LightController.ChangeStageLightType(StageLightColorStatusType.Normal);
							break;
						case LivePhaseType.ChorusStart:
							_monitor.SetCutinActive(isActive: true);
							if (currentCameraType != App.Live.Background.LiveBackgroundCameraType.FinishPullBack)
							{
								_cameraController.SetCamera(App.Live.Background.LiveBackgroundCameraType.ChorusStart);
							}
							_view.LightController.ChangeStageLightType(StageLightColorStatusType.Chorus);
							break;
						}
					}
					else
					{
						switch (livePhaseType)
						{
						case LivePhaseType.HideStage:
							if (!_playedHideBackground && !skipFinishDirection)
							{
								_view.PlayHideBackground();
								_playedHideBackground = true;
							}
							break;
						case LivePhaseType.Outro:
							if (!skipFinishDirection)
							{
								_view.LightController.TurnOff();
							}
							break;
						}
					}
				}
				_cameraController.ManualUpdate(deltaTime);
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Monitor))
			{
				_monitor.ManualUpdate(deltaTime, frameResult);
				if (frameResult != null && readOnlyPresentationFrameResult.IsBarChanged)
				{
					int bar = readOnlyLiveExecutorFrameResult.GetSimulatePosition().Bar;
					int switchInterval = _switchInterval;
					int num = bar;
					int num2 = bar;
					int num3 = switchInterval;
					int num4 = num2;
					if (num - num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					} * switchInterval == 0)
					{
						SwitchCameraTarget();
					}
				}
			}
			JudgeCharacterScreenPosition(deltaTime);
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Character))
			{
				if (readOnlyLiveExecutorFrameResult != null && readOnlyLiveExecutorFrameResult.IsChangeBPM)
				{
					_characterMotionManager?.ChangeMotionSpeedFromCurrentBpm(readOnlyLiveExecutorFrameResult.GetCurrentBPM());
				}
				if (readOnlyPresentationFrameResult != null)
				{
					foreach (LiveBackgroundMotionCommand motionCommand in readOnlyPresentationFrameResult.MotionCommands)
					{
						_characterMotionManager?.PlayMotionAll(motionCommand.InstrumentType, motionCommand.MotionLabelKey);
					}
					if (readOnlyPresentationFrameResult.VocalSectionChangeState != VocalSectionChangeState.None)
					{
						_characterMotionManager?.SetVocalSectionActive(readOnlyPresentationFrameResult.VocalSectionChangeState == VocalSectionChangeState.Started);
					}
				}
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Ambient))
			{
				_view.ApplyAmbientColor();
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Penlight))
			{
				LiveBackgroundPenlights penlightView = _view.PenlightView;
				penlightView.SetOverrideColor(readOnlyPresentationFrameResult?.CurrentBackgroundColor);
				if (readOnlyPresentationFrameResult != null)
				{
					if (!readOnlyPresentationFrameResult.IsBarChanged)
					{
						penlightView.ManualUpdate(deltaTime);
					}
					else
					{
						float playSpeedAtCurrentBPM = readOnlyPresentationFrameResult.PlaySpeedAtCurrentBPM;
						if (playSpeedAtCurrentBPM > 0f)
						{
							penlightView.SetFrequency(playSpeedAtCurrentBPM);
						}
						penlightView.SetUORate(readOnlyPresentationFrameResult.UOPenlightRate);
						penlightView.ManualUpdate(deltaTime);
					}
				}
				else
				{
					penlightView.ManualUpdate(deltaTime);
				}
			}
			_view.LightController.SetFrameResult(readOnlyPresentationFrameResult);
			_view.LightController.ManualUpdate(deltaTime);
		}

		public void NotifyCameraHardCut()
		{
			if (!_isLightweightMode)
			{
				_hardCutPending = true;
			}
		}

		public void ManualLateUpdate(float deltaTime)
		{
			if (!_isInitialized || _isLightweightMode)
			{
				return;
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Camera))
			{
				_cameraController.UpdateBrain();
			}
			if (_hardCutPending)
			{
				bool isCullingEnabled = _isCullingEnabled;
				_hardCutPending = false;
				if (isCullingEnabled)
				{
					JudgeCharacterScreenPosition(0f);
				}
			}
			_characterMotionManager?.ManualLateUpdate();
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Rendering))
			{
				_live2DModelRenderTextureCreator.ManualLateUpdate(deltaTime);
			}
			using (_profiler.BeginSample(LiveBackgroundProfiler.Type.Camera))
			{
				UpdateCameraRendering();
			}
		}

		public void SetMonitorCutinMeshActive(bool isActive)
		{
			if (_isInitialized)
			{
				_monitor.SetCutinMeshActive(isActive);
			}
		}

		public void UpdateOnPause(float deltaTime)
		{
			if (_isInitialized && !_isLightweightMode)
			{
				_cameraController.UpdateBrain();
				_view.PenlightView.ManualUpdate(deltaTime);
				UpdateCameraRendering();
			}
		}

		private void UpdateCameraRendering()
		{
			_cameraController.ManualLateUpdate();
			LiveBackgroundCameraController cameraController = _cameraController;
			_monitor.ManualLateUpdate(cameraController.IsStageCameraRenderingThisFrame);
		}

		private void JudgeCharacterScreenPosition(float deltaTime)
		{
			UpdateSideMonitorCulling();
			_screenChecker.ManualUpdate();
			bool flag = !_isGekisouMoviePlaying && !_isCutinPlaying && _screenChecker.IsFarAllCharacter();
			if (_isFarCamera != flag)
			{
				DistributeUpdateController distributeUpdateController = _distributeUpdateController;
				int num;
				if (flag)
				{
					num = LowerFPS;
				}
				else
				{
					num = _qualitySetting.Live2DFPS;
					distributeUpdateController = ((!flag) ? distributeUpdateController : null);
				}
				distributeUpdateController.SetUpdateRate(num);
				_live2DModelRenderTextureCreator.EnableLowerScaleRendering(flag);
			}
			DistributeUpdateController distributeUpdateController2 = _distributeUpdateController;
			_isFarCamera = flag;
			distributeUpdateController2.ManualUpdate(deltaTime);
			if (!_isCullingEnabled)
			{
				return;
			}
			LiveBackgroundCharacter[] characters = _characters;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < characters.Length)
			{
				bool flag2 = !_isGekisouMoviePlaying && _screenChecker.IsInScreen(num2) && !IsOnlyNeededByCulledSubCamera(num2);
				if (!_prevInScreen[(nint)num3] && flag2)
				{
					_characterMotionManager?.SnapToCurrentTime(num2);
					_live2DModelRenderTextureCreator.RequestForceRender(num2);
				}
				_characters[(nint)num3].SetInScreen(flag2);
				_updateScheduler.SetUpdateRateForCharacter(num2, flag2);
				bool[] prevInScreen = _prevInScreen;
				characters = _characters;
				prevInScreen[(nint)num3] = flag2;
				num3 = (uint)(num2 + 1);
				num2++;
			}
			_updateScheduler.Schedule();
		}

		private void UpdateSideMonitorCulling()
		{
			LiveBackgroundSubCameraController[] subCameraControllers = _cameraController.SubCameraControllers;
			if (subCameraControllers == null)
			{
				return;
			}
			bool flag;
			if (_isCullingEnabled)
			{
				if (_isCutinPlaying)
				{
					flag = true;
				}
				else if (!IsMonitorCullingEnabled)
				{
					flag = true;
				}
				else
				{
					GeometryUtility.CalculateFrustumPlanes(_cameraController.StageCamera, _frustumPlanes);
					_monitor.EvaluateSubCameraNeeded(_frustumPlanes, _subCameraNeeded);
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			bool[] isSubCameraCulled = _isSubCameraCulled;
			int num = subCameraControllers.Length;
			int num2 = isSubCameraCulled.Length;
			if (((num >= num2) ? num2 : num) >= 1)
			{
				int num3 = 0;
				int num4 = 0;
				long num5 = 0L;
				while (true)
				{
					bool flag2;
					if (flag)
					{
						flag2 = false;
					}
					else
					{
						bool[] subCameraNeeded = _subCameraNeeded;
						if ((uint)num3 >= (uint)subCameraNeeded.Length)
						{
							throw new IndexOutOfRangeException();
						}
						flag2 = !subCameraNeeded[num4];
					}
					bool[] isSubCameraCulled2 = _isSubCameraCulled;
					if ((uint)num3 >= (uint)isSubCameraCulled2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					int num6 = subCameraControllers.Length;
					isSubCameraCulled2[num4] = flag2;
					subCameraControllers[(nint)num5].SetCulled(flag2);
					if ((int)((((long)num2 >= (long)num) ? num : num2) & 0xFFFFFFFFL) == num3 + 1)
					{
						break;
					}
					num3++;
					num4++;
					num5++;
				}
				ApplySubCameraMemberIndexToScreenChecker();
			}
			else
			{
				ApplySubCameraMemberIndexToScreenChecker();
			}
		}

		private void ApplySubCameraMemberIndexToScreenChecker()
		{
			LiveBackgroundCharacterScreenChecker screenChecker = _screenChecker;
			int[] subCameraMemberIndices = _subCameraMemberIndices;
			int num = subCameraMemberIndices.Length;
			int subCamera01MemberIndex = subCameraMemberIndices[_leftCameraIndex];
			int[] subCameraMemberIndices2 = _subCameraMemberIndices;
			screenChecker.SubCamera01MemberIndex = subCamera01MemberIndex;
			int rightCameraIndex = _rightCameraIndex;
			int num2 = subCameraMemberIndices2.Length;
			_screenChecker.SubCamera02MemberIndex = subCameraMemberIndices2[rightCameraIndex];
		}

		private bool IsOnlyNeededByCulledSubCamera(int characterIndex)
		{
			Rect rect = _screenChecker.GetRect(characterIndex);
			float x = Vector2.zero.x;
			float y = Vector2.zero.y;
			bool flag;
			if ((rect.width - x) * (rect.width - x) + (rect.height - y) * (rect.height - y) < 9.9999994E-11f)
			{
				int[] subCameraMemberIndices = _subCameraMemberIndices;
				int num = subCameraMemberIndices.Length;
				if (num < 1)
				{
					flag = false;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					flag = false;
					while (true)
					{
						if ((uint)num == num2)
						{
							throw new IndexOutOfRangeException();
						}
						if (subCameraMemberIndices[(nint)num2] == characterIndex)
						{
							bool[] isSubCameraCulled = _isSubCameraCulled;
							if ((uint)num2 >= (uint)isSubCameraCulled.Length)
							{
								throw new IndexOutOfRangeException();
							}
							flag = isSubCameraCulled[num3];
							if (!flag)
							{
								break;
							}
							flag = true;
						}
						if ((uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1L)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		private void ResetSideMonitorCulling()
		{
			bool[] isSubCameraCulled = _isSubCameraCulled;
			int num = isSubCameraCulled.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					int[] subCameraMemberIndices = _subCameraMemberIndices;
					isSubCameraCulled[num3] = false;
					subCameraMemberIndices[(nint)num2] = -1;
					if ((uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			ApplySubCameraMemberIndexToScreenChecker();
			LiveBackgroundSubCameraController[] subCameraControllers = _cameraController.SubCameraControllers;
			if (subCameraControllers == null || subCameraControllers.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				subCameraControllers[(nint)num4].SetCulled(isCulled: false);
				if (num5 + 1 >= subCameraControllers.Length)
				{
					break;
				}
				num4++;
				num5++;
			}
		}

		private void SwitchCameraTarget()
		{
			if (!_isLightweightMode && !_isCutinPlaying)
			{
				int num;
				do
				{
					num = UnityEngine.Random.Range(0, _characters.Length);
				}
				while (_currentTargetMemberIndex == num);
				_cameraController.SubCameraControllers[_leftCameraIndex].StopRender(isStopRender: false);
				_cameraController.SubCameraControllers[_rightCameraIndex].StopRender(isStopRender: true);
				SetCameraToCharacterAtAnchor(_leftCameraIndex, num);
				int[] subCameraMemberIndices = _subCameraMemberIndices;
				subCameraMemberIndices[_leftCameraIndex] = num;
				subCameraMemberIndices[_rightCameraIndex] = num;
				ApplySubCameraMemberIndexToScreenChecker();
				_monitor.SetSideScreenSubCamera(_leftCameraIndex);
				_currentTargetMemberIndex = num;
			}
		}

		public void SetComboCutin(bool isPlaying)
		{
			if (_isInitialized && !_isLightweightMode)
			{
				LiveBackgroundCameraController cameraController = _cameraController;
				_isCutinPlaying = isPlaying;
				if (isPlaying)
				{
					cameraController.SubCameraControllers[_leftCameraIndex].StopRender(isStopRender: false);
					_cameraController.SubCameraControllers[_rightCameraIndex].StopRender(isStopRender: false);
					_monitor.SetSideScreenSubCameraEach();
				}
				else
				{
					cameraController.SubCameraControllers[_leftCameraIndex].StopRender(isStopRender: false);
					_cameraController.SubCameraControllers[_rightCameraIndex].StopRender(isStopRender: true);
					_monitor.SetSideScreenSubCamera(_leftCameraIndex);
				}
				UpdateSideMonitorCulling();
			}
		}

		public void SetCamera01(int memberIndex)
		{
			if (!_isLightweightMode)
			{
				SetCameraToCharacter(_leftCameraIndex, memberIndex);
				_subCameraMemberIndices[_leftCameraIndex] = memberIndex;
				ApplySubCameraMemberIndexToScreenChecker();
			}
		}

		public void SetCamera02(int memberIndex)
		{
			if (!_isLightweightMode)
			{
				SetCameraToCharacter(_rightCameraIndex, memberIndex);
				_subCameraMemberIndices[_rightCameraIndex] = memberIndex;
				ApplySubCameraMemberIndexToScreenChecker();
			}
		}

		private void SetCameraToCharacter(int cameraIndex, int memberIndex)
		{
			ICharacterCameraAnchors characterCameraAnchors = _view.GetCharacterCameraAnchors(memberIndex);
			Vector3 position = characterCameraAnchors.FaceAnchor.position;
			Vector3 position2 = characterCameraAnchors.BodyAnchor.position;
			LiveBackgroundCameraController cameraController = _cameraController;
			float positionRate = _positionRate;
			float cameraZ = _cameraZ;
			cameraController.SubCameraControllers[cameraIndex].SetCharaCameraPosition(eulerAngles: Vector3.zero, worldPosition: new Vector3
			{
				x = position.x * positionRate + position2.x * (1f - positionRate),
				y = position.y * positionRate + position2.y * (1f - positionRate),
				z = -cameraZ
			});
		}

		private void SetCameraToCharacterAtAnchor(int cameraIndex, int memberIndex)
		{
			Transform[] additionalAnchors = _view.GetCharacterCameraAnchors(memberIndex).AdditionalAnchors;
			if (additionalAnchors != null)
			{
				Transform transform = additionalAnchors[UnityEngine.Random.Range(0, additionalAnchors.Length)];
				Vector3 position = transform.position;
				float cameraZ = _cameraZ;
				Vector3 localEulerAngles = transform.localEulerAngles;
				Vector3 localScale = transform.localScale;
				_cameraController.SubCameraControllers[cameraIndex].SetCharaCameraPosition(new Vector3
				{
					x = position.x,
					y = position.y,
					z = -cameraZ
				}, localEulerAngles, localScale.x);
			}
			else
			{
				SetCameraToCharacter(cameraIndex, memberIndex);
			}
		}

		public void SetSideScreenTexture(RenderTexture[] renderTextures)
		{
			if (!_isLightweightMode)
			{
				ILiveQualitySetting qualitySetting = _qualitySetting;
				_cameraController.SetSubCameraTextures(renderTextures, qualitySetting.ComboCameraFPS);
				_view.Monitor.SetSideScreenTexture(renderTextures);
			}
		}

		public void PlayOneShotCharacterMotion(int index)
		{
			if (!_isLightweightMode)
			{
				_characterMotionManager?.PlayOneShotMotion(index);
			}
		}

		public bool IsPlayingOneShotCharacterMotion(int index)
		{
			if (!_isLightweightMode)
			{
				return _characterMotionManager?.IsPlayingOneShotMotion(index) ?? false;
			}
			return false;
		}

		public UniTask RenderOneFrame(CancellationToken token)
		{
			return _view.RenderOneFrame(token);
		}

		public void SetActiveCamera(bool isActive)
		{
			if (!_isLightweightMode)
			{
				LiveBackgroundCameraController cameraController = _cameraController;
				_isCameraActive = isActive;
				cameraController.SetActiveAllCamera(isActive);
			}
		}

		public void OnStartMusicScore()
		{
			if (_isLightweightMode)
			{
				return;
			}
			_distributeUpdateController.StartMeasure();
			_monitor.HideJacket();
			_monitor.PlayVideo();
			SwitchCameraTarget();
			_view.LightController.OnMusicStart();
			DeactivateToneMapping();
			bool[] prevInScreen = _prevInScreen;
			if (prevInScreen != null)
			{
				int num = prevInScreen.Length;
				if (num < 1)
				{
					_isCullingEnabled = true;
					return;
				}
				long num2 = 0L;
				int num3 = 15;
				long num4 = 1L;
				long num5 = 2L;
				long num6 = 3L;
				long num7 = 4L;
				long num8 = 5L;
				long num9 = 6L;
				long num10 = 7L;
				long num11 = 8L;
				long num12 = 9L;
				long num13 = 10L;
				long num14 = 11L;
				long num15 = 12L;
				long num16 = 13L;
				long num17 = 14L;
				long num18 = 15L;
				long num19 = (long)((((ulong)((long)(uint)num + 15L) >> 4) & 0x1FFFFFFFL) << 4);
				while (true)
				{
					if (((((ulong)((uint)num + -1L) < (ulong)num2) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -15L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num4) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -14L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num5) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -13L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num6) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -12L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num7) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -11L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num8) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -10L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num9) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -9L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num10) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -8L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num11) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -7L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num12) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -6L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num13) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -5L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num14) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -4L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num15) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -3L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num16) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -2L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num17) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[(nint)(num3 + -1L)] = true;
					}
					if (((((ulong)((uint)num + -1L) < (ulong)num18) ? 0L : (-1L)) & 1L) != 0L)
					{
						prevInScreen[num3] = true;
					}
					if (num19 == 16L)
					{
						break;
					}
					num2 += 16L;
					num3 += 16;
					num4 += 16L;
					num5 += 16L;
					num6 += 16L;
					num7 += 16L;
					num8 += 16L;
					num9 += 16L;
					num10 += 16L;
					num11 += 16L;
					num12 += 16L;
					num13 += 16L;
					num14 += 16L;
					num15 += 16L;
					num16 += 16L;
					num17 += 16L;
					num18 += 16L;
					num19 += -16L;
				}
				_isCullingEnabled = true;
			}
			else
			{
				_isCullingEnabled = true;
			}
		}

		private void DeactivateToneMapping()
		{
			VolumeProfile volumeProfile = _view.LiveStage.VolumeProfile;
			if (volumeProfile != null && volumeProfile.TryGet<Tonemapping>(out var component))
			{
				component.active = false;
			}
		}

		public void OnFinishMusicScore()
		{
			if (!_isLightweightMode)
			{
				_distributeUpdateController.StopMeasure();
				_isCullingEnabled = false;
			}
		}

		public void Pause()
		{
			if (_isLightweightMode)
			{
				return;
			}
			_cameraController.SetActiveAllCamera(isActive: false);
			_monitor.Pause();
			_view.PenlightView.Pause();
			LiveBackgroundCharacter[] characters = _characters;
			if (characters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					characters[(nint)num].Pause();
					if (num2 + 1 >= characters.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			_characterMotionManager?.NotifyPause();
		}

		public void Resume()
		{
			if (_isLightweightMode)
			{
				return;
			}
			_cameraController.SetActiveAllCamera(isActive: true);
			_monitor.Resume();
			_view.PenlightView.Resume();
			LiveBackgroundCharacter[] characters = _characters;
			if (characters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					characters[(nint)num].Resume();
					if (num2 + 1 >= characters.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			_characterMotionManager?.NotifyResume();
		}

		public void PlayStartTimeline()
		{
			if (!_isLightweightMode && _currentCameraType != App.Live.Background.LiveBackgroundCameraType.Start)
			{
				_deltaTimeCouonter = 0f;
				SetCamera(App.Live.Background.LiveBackgroundCameraType.Start);
			}
		}

		public void PlayFinish()
		{
			if (!_isLightweightMode)
			{
				PlayFinishTimeline();
				_monitor.Stop();
			}
		}

		private void PlayFinishTimeline()
		{
			if (_isLightweightMode)
			{
				return;
			}
			App.Live.Background.LiveBackgroundCameraType currentCameraType = _currentCameraType;
			if (currentCameraType != App.Live.Background.LiveBackgroundCameraType.Finish && currentCameraType != App.Live.Background.LiveBackgroundCameraType.FinishPullBack)
			{
				_view.PenlightView.SetMotionType(LivePhaseType.Outro);
				bool isFinishPullBackReserved = _isFinishPullBackReserved;
				LiveBackgroundTimelineDirector finishTimelineDirector = _finishTimelineDirector;
				_deltaTimeCouonter = 0f;
				if (isFinishPullBackReserved)
				{
					finishTimelineDirector.ManualUpdate(0f);
					LiveBackgroundCameraController cameraController = _cameraController;
					_currentCameraType = App.Live.Background.LiveBackgroundCameraType.FinishPullBack;
					cameraController.SetFinishPullBackCameraFromFinishStart();
				}
				else
				{
					finishTimelineDirector.ResetTime();
					SetCamera(App.Live.Background.LiveBackgroundCameraType.Finish);
				}
				NotifyCameraHardCut();
			}
		}

		public void ReserveFinishPullBack()
		{
			if (!_isLightweightMode)
			{
				switch (_currentCameraType)
				{
				case App.Live.Background.LiveBackgroundCameraType.FinishPullBack:
					break;
				case App.Live.Background.LiveBackgroundCameraType.Finish:
					SetCamera(App.Live.Background.LiveBackgroundCameraType.FinishPullBack);
					break;
				default:
					_isFinishPullBackReserved = true;
					break;
				}
			}
		}

		public void SetCamera(App.Live.Background.LiveBackgroundCameraType cameraType)
		{
			if (!_isLightweightMode)
			{
				if (cameraType == App.Live.Background.LiveBackgroundCameraType.Timeline)
				{
					_timelineDirector.ManualUpdate(0f);
				}
				LiveBackgroundCameraController cameraController = _cameraController;
				_currentCameraType = cameraType;
				cameraController.SetCamera(cameraType);
			}
		}

		public void SetBaseCamera()
		{
			if (!_isLightweightMode)
			{
				_cameraController.SetBaseCamera();
			}
		}

		public void ForceUpdateNow()
		{
			if (_isLightweightMode)
			{
				return;
			}
			LiveBackgroundCharacter[] characters = _characters;
			if (characters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				characters[(nint)num].ForceUpdateNow();
				if (num2 + 1 >= characters.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Dispose()
		{
			_monitor?.Clear();
			_view.Clear();
			_characterMotionManager?.Dispose();
			_live2DModelRenderTextureCreator?.Release();
			_updateScheduler.Dispose();
		}
	}
}
