using System;
using Fwk.Generic;
using Fwk.Rendering;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace App.Live.Background
{
	public class LiveBackgroundCameraController : MonoBehaviour
	{
		private static readonly int s_mainTex = Shader.PropertyToID("_BaseMap");

		private static readonly int s_disableCameraPriority = 0;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private LiveSelfRenderCamera _liveSelfRenderCamera;

		[SerializeField]
		private CinemachineBrain _cinemachineBrain;

		[SerializeField]
		private int _useCameraPriority = 30;

		[SerializeField]
		private CinemachineVirtualCameraBase _initCamera;

		[SerializeField]
		private BrainVirtualCamera _timelineBindCinemachineBrain;

		[SerializeField]
		private BrainVirtualCamera _finishTimelineBindCinemachineBrain;

		[SerializeField]
		private MeshRenderer _renderTextureRenderer;

		[SerializeField]
		private CinemachineAnimationCamera _chorusStartAnimationPlayer;

		[SerializeField]
		private LiveSelfRenderCamera _subCamera01;

		[SerializeField]
		private LiveSelfRenderCamera _subCamera02;

		[SerializeField]
		[Header("ライブ終了時のカメラ引き")]
		[Label("引き用のカメラ")]
		private CinemachineCamera _finishPullBackVirtualCamera;

		[SerializeField]
		[Tooltip("開始時の向きの逆方向へ下がる距離（m）")]
		[Label("後ろへ引く距離（m）")]
		private float _finishPullBackDistance = 3f;

		[SerializeField]
		[Tooltip("ワールド上方向へ上がる距離（m）")]
		[Label("上へ上がる高さ（m）")]
		private float _finishPullBackHeight = 0.5f;

		[Label("画角の広がり（度）")]
		[Tooltip("開始時の縦 FOV に加算する角度（度）。正で画角が広がる")]
		[SerializeField]
		private float _finishPullBackFieldOfViewOffset;

		[Label("引き終わるまでの秒数")]
		[Tooltip("引き終わるまでの秒数")]
		[SerializeField]
		private float _finishPullBackDuration = 3f;

		[Label("引きの進み方")]
		[Tooltip("経過率（0〜1）に対する引きの進み具合（0〜1）")]
		[SerializeField]
		private AnimationCurve _finishPullBackCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		private LiveFinishPullBackCamera _finishPullBackCamera;

		[SerializeField]
		[Tooltip("ON で、_pillarboxThresholdAspect を超える横長端末は背景描画カメラの viewport を中央に絞る")]
		[Header("描画範囲絞り（要件1: アスペクト比上限超えで絞る）")]
		private bool _clampViewport = true;

		[SerializeField]
		[Tooltip("ピラーボックスを出す閾値。iPhone 最大アスペクト比(19.5:9)。これより横長でのみ絞る")]
		private float _pillarboxThresholdAspect = 2.1666667f;

		private CinemachineVirtualCameraBase _baseCamera;

		private CinemachineVirtualCameraBase _currentCamera;

		private LiveBackgroundCameraType _activeCameraType;

		private LiveBackgroundSubCameraController[] _subCameraControllers;

		private RenderTexture? _renderTexture;

		private int? _initCameraFPS;

		public Camera StageCamera => _liveSelfRenderCamera.Camera;

		public LiveBackgroundSubCameraController[] SubCameraControllers => _subCameraControllers;

		public Action OnFinishChorusStartCamera { private get; set; }

		public bool IsStageCameraRenderingThisFrame => _liveSelfRenderCamera.IsRenderingThisFrame;

		public void Initialize(float renderTextureScale, int cameraFPS)
		{
			int useCameraPriority = _useCameraPriority;
			_initCamera.Priority = useCameraPriority;
			_currentCamera = _initCamera;
			BrainVirtualCamera timelineBindCinemachineBrain = _timelineBindCinemachineBrain;
			_activeCameraType = LiveBackgroundCameraType.Init;
			timelineBindCinemachineBrain.VirtualCamera.Priority = s_disableCameraPriority;
			_finishTimelineBindCinemachineBrain.VirtualCamera.Priority = s_disableCameraPriority;
			_chorusStartAnimationPlayer.Camera.Priority = s_disableCameraPriority;
			_finishPullBackCamera = new LiveFinishPullBackCamera(_finishPullBackVirtualCamera);
			_finishPullBackVirtualCamera.Priority = s_disableCameraPriority;
			_renderTexture = CreateRenderTexture(renderTextureScale);
			_camera.targetTexture = _renderTexture;
			_renderTextureRenderer.material.SetTexture(s_mainTex, _renderTexture);
			_renderTextureRenderer.gameObject.SetActiveFast(active: true);
			_liveSelfRenderCamera.SetRenderFrame(cameraFPS);
			_liveSelfRenderCamera.SetFrameOffset(1);
			int? num = null;
			num = cameraFPS;
			CinemachineAnimationCamera chorusStartAnimationPlayer = _chorusStartAnimationPlayer;
			_initCameraFPS = num;
			chorusStartAnimationPlayer.AnimationPlayer.ClearPlayableGraph();
			_chorusStartAnimationPlayer.AnimationPlayer.Initialize();
			SetupSubCameraControllers();
			ApplyViewportClamp();
			if (SingletonBehaviour<ScreenManager>.ExistsInstance())
			{
				SingletonBehaviour<ScreenManager>.Instance.RegisterResolutionChangedCallback(ApplyViewportClamp);
			}
		}

		public void StateInitialize()
		{
			int useCameraPriority = _useCameraPriority;
			_initCamera.Priority = useCameraPriority;
			_currentCamera = _initCamera;
			_baseCamera = null;
			_activeCameraType = LiveBackgroundCameraType.Init;
			_timelineBindCinemachineBrain.VirtualCamera.Priority = s_disableCameraPriority;
			_finishTimelineBindCinemachineBrain.VirtualCamera.Priority = s_disableCameraPriority;
			_chorusStartAnimationPlayer.Camera.Priority = s_disableCameraPriority;
			_finishPullBackCamera.Camera.Priority = s_disableCameraPriority;
			_chorusStartAnimationPlayer.AnimationPlayer.ClearPlayableGraph();
			_chorusStartAnimationPlayer.AnimationPlayer.Initialize();
		}

		public void SetupSubCameraControllers()
		{
			LiveBackgroundSubCameraController[] array = new LiveBackgroundSubCameraController[2]
			{
				new LiveBackgroundSubCameraController(_subCamera01),
				null
			};
			LiveBackgroundSubCameraController liveBackgroundSubCameraController = new LiveBackgroundSubCameraController(_subCamera02);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = liveBackgroundSubCameraController;
			_subCameraControllers = array;
		}

		public void SetSubCameraTextures(RenderTexture[] renderTextures, int cameraFPS)
		{
			LiveBackgroundSubCameraController[] subCameraControllers = _subCameraControllers;
			if (subCameraControllers == null)
			{
				return;
			}
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = subCameraControllers.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)(num + -4) >= (uint)renderTextures.Length)
				{
					throw new IndexOutOfRangeException();
				}
				LiveBackgroundSubCameraController liveBackgroundSubCameraController = subCameraControllers[(nint)(num2 + -4L)];
				if (liveBackgroundSubCameraController == null)
				{
					break;
				}
				liveBackgroundSubCameraController.Initialize(renderTextures[(nint)(num2 + -4L)], cameraFPS);
				subCameraControllers = _subCameraControllers;
				num++;
				num2++;
			}
			throw new NullReferenceException();
		}

		private void OnDestroy()
		{
			if (SingletonBehaviour<ScreenManager>.ExistsInstance())
			{
				SingletonBehaviour<ScreenManager>.Instance.UnregisterResolutionChangedCallback(ApplyViewportClamp);
			}
			if (_renderTexture != null)
			{
				_renderTexture.Release();
				UnityEngine.Object.Destroy(_renderTexture);
				_renderTexture = null;
			}
			OnFinishChorusStartCamera = null;
		}

		public void SetActiveAllCamera(bool isActive)
		{
			_liveSelfRenderCamera.SetActive(isActive);
			LiveBackgroundSubCameraController[] subCameraControllers = _subCameraControllers;
			if (subCameraControllers != null)
			{
				int num = 0;
				long num2 = 0L;
				while (num < subCameraControllers.Length)
				{
					subCameraControllers[(nint)num2].SetActive(isActive);
					subCameraControllers = _subCameraControllers;
					num++;
					num2++;
				}
			}
		}

		public void LowerCameraFPS()
		{
			LiveSelfRenderCamera liveSelfRenderCamera = _liveSelfRenderCamera;
			int initCameraFPS = GetInitCameraFPS();
			liveSelfRenderCamera.SetRenderFrame((int)((uint)((initCameraFPS < 0) ? (initCameraFPS + 1) : initCameraFPS) >> 1 << 1) >> 1);
		}

		public void ResetCameraFPS()
		{
			_liveSelfRenderCamera.SetRenderFrame(GetInitCameraFPS());
		}

		private int GetInitCameraFPS()
		{
			int? initCameraFPS = _initCameraFPS;
			return initCameraFPS.HasValue ? initCameraFPS.GetValueOrDefault() : 30;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_chorusStartAnimationPlayer.AnimationPlayer.IsDone)
			{
				_chorusStartAnimationPlayer.ManualUpdate(deltaTime);
				if (_chorusStartAnimationPlayer.AnimationPlayer.IsDone)
				{
					if (_activeCameraType != LiveBackgroundCameraType.FinishPullBack)
					{
						SwitchCamera(_timelineBindCinemachineBrain.VirtualCamera);
					}
					OnFinishChorusStartCamera?.Invoke();
				}
			}
			switch (_activeCameraType)
			{
			case LiveBackgroundCameraType.FinishPullBack:
				_finishPullBackCamera.ManualUpdate(deltaTime, CreateFinishPullBackSettings());
				break;
			case LiveBackgroundCameraType.Finish:
				_finishTimelineBindCinemachineBrain.ManualUpdate();
				break;
			case LiveBackgroundCameraType.Timeline:
			case LiveBackgroundCameraType.ChorusStart:
				_timelineBindCinemachineBrain.ManualUpdate();
				break;
			case LiveBackgroundCameraType.Start:
				_timelineBindCinemachineBrain.ManualUpdateLensOnly();
				break;
			}
		}

		private void ApplyViewportClamp()
		{
			if (_clampViewport && !(_camera == null))
			{
				int screenWidth = ScreenManager.ScreenWidth;
				int screenHeight = ScreenManager.ScreenHeight;
				Camera camera = _camera;
				float pillarboxThresholdAspect = _pillarboxThresholdAspect;
				float x;
				float width;
				if ((float)screenWidth / (float)screenHeight > pillarboxThresholdAspect)
				{
					x = (1f - pillarboxThresholdAspect / ((float)screenWidth / (float)screenHeight)) * 0.5f;
					width = pillarboxThresholdAspect / ((float)screenWidth / (float)screenHeight);
				}
				else
				{
					x = 0f;
					width = 1f;
				}
				camera.rect = new Rect(x, 0f, width, 1f);
			}
		}

		public void ManualLateUpdate()
		{
			_liveSelfRenderCamera.ManualUpdate();
			bool isRenderingThisFrame = _liveSelfRenderCamera.IsRenderingThisFrame;
			_subCamera01.ManualUpdate(isRenderingThisFrame);
			_subCamera02.ManualUpdate(isRenderingThisFrame);
		}

		public CinemachineBrain GetTimelineBindCinemachineBrain()
		{
			return _timelineBindCinemachineBrain.Brain;
		}

		public CinemachineBrain GetFinishTimelineBindCinemachineBrain()
		{
			return _finishTimelineBindCinemachineBrain.Brain;
		}

		public void SetCamera(LiveBackgroundCameraType cameraType)
		{
			SetCameraInternal(cameraType);
		}

		private void SetCameraInternal(LiveBackgroundCameraType cameraType)
		{
			_activeCameraType = cameraType;
			switch (cameraType)
			{
			case LiveBackgroundCameraType.Timeline:
				_baseCamera = _timelineBindCinemachineBrain.VirtualCamera;
				SwitchCamera(_timelineBindCinemachineBrain.VirtualCamera);
				_timelineBindCinemachineBrain.ManualUpdate();
				break;
			case LiveBackgroundCameraType.Start:
				_baseCamera = _timelineBindCinemachineBrain.VirtualCamera;
				SwitchCamera(_timelineBindCinemachineBrain.VirtualCamera);
				_timelineBindCinemachineBrain.ManualUpdateLensOnly();
				ClearRenderTexture();
				break;
			case LiveBackgroundCameraType.Init:
				SwitchCamera(_initCamera);
				break;
			case LiveBackgroundCameraType.FinishPullBack:
			{
				CinemachineBrain cinemachineBrain = _cinemachineBrain;
				_finishPullBackCamera.Begin(cinemachineBrain.State, CreateFinishPullBackSettings());
				ActivateFinishPullBackCamera();
				break;
			}
			default:
				throw new ArgumentOutOfRangeException("cameraType", cameraType, null);
			case LiveBackgroundCameraType.ChorusStart:
				_baseCamera = _chorusStartAnimationPlayer.Camera;
				_chorusStartAnimationPlayer.SetActive(isActive: true);
				SwitchCamera(_chorusStartAnimationPlayer.Camera);
				break;
			case LiveBackgroundCameraType.Finish:
				_finishTimelineBindCinemachineBrain.VirtualCamera.Priority = _useCameraPriority;
				_baseCamera = _finishTimelineBindCinemachineBrain.VirtualCamera;
				_finishTimelineBindCinemachineBrain.ManualUpdate();
				break;
			}
			_cinemachineBrain.ManualUpdate();
		}

		public void SetFinishPullBackCameraFromFinishStart()
		{
			BrainVirtualCamera finishTimelineBindCinemachineBrain = _finishTimelineBindCinemachineBrain;
			_activeCameraType = LiveBackgroundCameraType.FinishPullBack;
			finishTimelineBindCinemachineBrain.ManualUpdate();
			Transform transform = _finishTimelineBindCinemachineBrain.VirtualCamera.transform;
			_finishPullBackCamera.Begin(transform.position, transform.rotation, _finishTimelineBindCinemachineBrain.Lens, CreateFinishPullBackSettings());
			ActivateFinishPullBackCamera();
			_cinemachineBrain.ManualUpdate();
		}

		private void ActivateFinishPullBackCamera()
		{
			_baseCamera = _finishPullBackCamera.Camera;
			_finishTimelineBindCinemachineBrain.VirtualCamera.Priority = s_disableCameraPriority;
			SwitchCamera(_finishPullBackCamera.Camera);
		}

		private LiveFinishPullBackSettings CreateFinishPullBackSettings()
		{
			return new LiveFinishPullBackSettings(_finishPullBackDistance, _finishPullBackHeight, _finishPullBackFieldOfViewOffset, _finishPullBackDuration, _finishPullBackCurve);
		}

		public void SetBaseCamera()
		{
			if (!(_baseCamera == null))
			{
				_currentCamera.Priority = s_disableCameraPriority;
				int useCameraPriority = _useCameraPriority;
				_baseCamera.Priority = useCameraPriority;
				_currentCamera = _baseCamera;
			}
		}

		public void UpdateBrain()
		{
			if (_cinemachineBrain.isActiveAndEnabled)
			{
				_cinemachineBrain.ManualUpdate();
			}
		}

		private void SwitchCamera(CinemachineVirtualCameraBase toCamera)
		{
			_currentCamera.Priority = s_disableCameraPriority;
			toCamera.Priority = _useCameraPriority;
			_currentCamera = toCamera;
		}

		public void FitRenderTextureScreenScaleToFillScreen(Camera tagetCamera)
		{
			float orthographicSize = tagetCamera.orthographicSize;
			int screenWidth = ScreenManager.ScreenWidth;
			int screenHeight = ScreenManager.ScreenHeight;
			_renderTextureRenderer.transform.localScale = new Vector3
			{
				x = (orthographicSize + orthographicSize) * (float)screenWidth / (float)screenHeight,
				y = orthographicSize + orthographicSize,
				z = 1f
			};
		}

		private void ClearRenderTexture()
		{
			if (!(_renderTexture == null))
			{
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = _renderTexture;
				GL.Clear(clearDepth: true, clearColor: true, new Color
				{
					a = 1f
				});
				RenderTexture.active = active;
			}
		}

		private static RenderTexture CreateRenderTexture(float scale)
		{
			int screenHeight = ScreenManager.ScreenHeight;
			float num = (float)screenHeight * (float)ScreenManager.ScreenWidth / (float)ScreenManager.ScreenHeight * scale;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			float num9 = (float)screenHeight * scale;
			double num13;
			if (!(num9 >= 0f))
			{
				double num10 = Math.Truncate(num9);
				if ((((double)num9 != num10) ? ((double)num9 - num10) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num11 = num10 + -1.0;
					double num12 = num10;
					num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? num11 : num10);
				}
				else
				{
					num13 = Math.Ceiling((double)num9 + -0.5);
				}
			}
			else
			{
				double num14 = Math.Truncate(num9);
				if ((((double)num9 != num14) ? ((double)num9 - num14) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num15 = num14 + 1.0;
					double num16 = num14;
					num13 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? num15 : num14);
				}
				else
				{
					num13 = Math.Floor((double)num9 + 0.5);
				}
			}
			int width;
			if (num5 == double.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				double num17 = num5;
				width = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
			}
			int height;
			if (num13 == double.PositiveInfinity)
			{
				height = int.MinValue;
			}
			else
			{
				double num18 = num13;
				height = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
			}
			RenderTexture renderTexture = new RenderTexture(width, height, 0, GraphicsFormat.R16G16B16A16_SFloat);
			renderTexture.name = "LiveBackgroundCameraController_RenderTexture";
			renderTexture.depthStencilFormat = CameraTargetDepth.Format;
			bool flag = renderTexture.Create();
			return renderTexture;
		}
	}
}
