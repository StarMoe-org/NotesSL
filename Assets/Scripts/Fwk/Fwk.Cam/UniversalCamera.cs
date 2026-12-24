using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Fwk.Cam
{
	public class UniversalCamera : ICamera
	{
		private Camera _camera;

		private UniversalAdditionalCameraData _cameraData;

		private CameraRenderType _defaultRenderType;

		private bool _defaultRenderPostProcessing;

		private int _defaultVolumeMask;

		private bool _defaultOrthographic;

		private float _defaultOrthographicSize;

		private float _defaultFieldOfView;

		private CameraClearFlags _defaultCameraClearFlags;

		private Color _defaultBackgroundColor;

		private float _defaultNearClipPlane;

		private float _defaultFarClipPlane;

		private int _defaultCullingMask;

		private DG.Tweening.Tween _moveXTween;

		private DG.Tweening.Tween _moveYTween;

		private DG.Tweening.Tween _moveZTween;

		private DG.Tweening.Tween _zoomTween;

		private float _currentXPosition;

		private float _currentYPosition;

		private float _currentZPosition;

		private float _currentZoomRatio = 1f;

		private float _fieldOfView;

		private DG.Tweening.Tween _rotateXTween;

		private DG.Tweening.Tween _rotateYTween;

		private DG.Tweening.Tween _rotateZTween;

		private float _currentXRotation;

		private float _currentYRotation;

		private float _currentZRotation;

		public Camera Camera => _camera;

		public void SoftwareReset()
		{
			ClearCameraAnimation();
			UniversalAdditionalCameraData cameraData = _cameraData;
			CameraRenderType defaultRenderType = _defaultRenderType;
			bool defaultRenderPostProcessing = _defaultRenderPostProcessing;
			int defaultVolumeMask = _defaultVolumeMask;
			cameraData.renderType = defaultRenderType;
			cameraData.renderPostProcessing = defaultRenderPostProcessing;
			LayerMask volumeLayerMask = defaultVolumeMask;
			_cameraData.volumeLayerMask = volumeLayerMask;
			SetPosition(MathUtility.ZeroVector3);
			SetRotation(MathUtility.IdentityQuaternion);
			SetFov(_defaultOrthographic, _defaultOrthographicSize, _defaultFieldOfView);
			SetBackground(_defaultCameraClearFlags, _defaultBackgroundColor);
			SetClipPlanes(_defaultNearClipPlane, _defaultFarClipPlane);
			SetCullingMask(_defaultCullingMask);
			ClearCameraStack();
		}

		public void Init(Camera camera, UniversalAdditionalCameraData cameraData)
		{
			_camera = camera;
			_cameraData = cameraData;
			UniversalAdditionalCameraData cameraData2 = _cameraData;
			CameraRenderType renderType = cameraData2.renderType;
			bool renderPostProcessing = cameraData2.renderPostProcessing;
			_defaultRenderType = renderType;
			_defaultRenderPostProcessing = renderPostProcessing;
			int defaultVolumeMask = cameraData2.volumeLayerMask;
			Camera camera2 = _camera;
			_defaultVolumeMask = defaultVolumeMask;
			bool orthographic = camera2.orthographic;
			Camera camera3 = _camera;
			_defaultOrthographic = orthographic;
			float orthographicSize = camera3.orthographicSize;
			Camera camera4 = _camera;
			_defaultOrthographicSize = orthographicSize;
			float fieldOfView = camera4.fieldOfView;
			Camera camera5 = _camera;
			_defaultFieldOfView = fieldOfView;
			CameraClearFlags clearFlags = camera5.clearFlags;
			Camera camera6 = _camera;
			_defaultCameraClearFlags = clearFlags;
			Color backgroundColor = camera6.backgroundColor;
			Camera camera7 = _camera;
			_defaultBackgroundColor = backgroundColor;
			float nearClipPlane = camera7.nearClipPlane;
			Camera camera8 = _camera;
			_defaultNearClipPlane = nearClipPlane;
			float farClipPlane = camera8.farClipPlane;
			Camera camera9 = _camera;
			_defaultFarClipPlane = farClipPlane;
			int cullingMask = camera9.cullingMask;
			Camera camera10 = _camera;
			_defaultCullingMask = cullingMask;
			Vector3 localEulerAngles = camera10.transform.localEulerAngles;
			_currentXRotation = localEulerAngles.x;
			_currentYRotation = localEulerAngles.y;
			_currentZRotation = localEulerAngles.z;
		}

		public void SetRenderer(int rendererIndex)
		{
			_cameraData.SetRenderer(rendererIndex);
		}

		public void SetRenderType(CameraRenderType renderType)
		{
			_cameraData.renderType = renderType;
		}

		public bool IsMatchRenderType(CameraRenderType renderType)
		{
			return _cameraData.renderType == renderType;
		}

		public void SetRenderPostProcessing(bool isOn)
		{
			_cameraData.renderPostProcessing = isOn;
		}

		public void SetAntialiasingOff()
		{
			_cameraData.antialiasing = AntialiasingMode.None;
		}

		public void SetAntialiasingFxAA()
		{
			_cameraData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
		}

		public void SetVolumeMask(LayerMask volumeMask)
		{
			_cameraData.volumeLayerMask = volumeMask;
		}

		public void AddCameraStack(Camera stackCamera)
		{
			UniversalAdditionalCameraData cameraData = _cameraData;
			if (cameraData.renderType != CameraRenderType.Overlay && !cameraData.cameraStack.Contains(stackCamera))
			{
				_cameraData.cameraStack.Add(stackCamera);
				stackCamera.gameObject.SetActiveFast(active: true);
			}
		}

		public void RemoveCameraStack(Camera stackCamera)
		{
			UniversalAdditionalCameraData cameraData = _cameraData;
			if (cameraData.renderType != CameraRenderType.Overlay && cameraData.cameraStack.Contains(stackCamera))
			{
				bool flag = _cameraData.cameraStack.Remove(stackCamera);
				stackCamera.gameObject.SetActiveFast(active: false);
			}
		}

		private void ClearCameraStack()
		{
			UniversalAdditionalCameraData cameraData = _cameraData;
			if (cameraData.renderType == CameraRenderType.Base)
			{
				cameraData.cameraStack.Clear();
			}
		}

		public void SetCameraInfo(in Camera cameraInfo)
		{
			SetPosition(cameraInfo.transform.position);
			SetRotation(cameraInfo.transform.rotation);
			SetFov(cameraInfo.orthographic, cameraInfo.orthographicSize, cameraInfo.fieldOfView);
			SetBackground(cameraInfo.clearFlags, cameraInfo.backgroundColor);
			SetClipPlanes(cameraInfo.nearClipPlane, cameraInfo.farClipPlane);
			SetCullingMask(cameraInfo.cullingMask);
		}

		public void SetPosition(Vector3 position)
		{
			Camera camera = _camera;
			_currentXPosition = position.x;
			_currentYPosition = position.y;
			_currentZPosition = position.z;
			camera.transform.position = position;
		}

		public void SetRotation(Quaternion rotation)
		{
			_currentXRotation = rotation.eulerAngles.x;
			_currentYRotation = rotation.eulerAngles.y;
			Vector3 eulerAngles = rotation.eulerAngles;
			Camera camera = _camera;
			_currentZRotation = eulerAngles.z;
			camera.transform.eulerAngles = rotation.eulerAngles;
		}

		public void SetFov(bool orthographic, float orthographicSize, float fov)
		{
			Camera camera = _camera;
			_fieldOfView = fov;
			camera.orthographic = orthographic;
			_camera.orthographicSize = orthographicSize;
			_camera.fieldOfView = fov / _currentZoomRatio;
		}

		public void SetFov(float fov)
		{
			Camera camera = _camera;
			_fieldOfView = fov;
			camera.fieldOfView = fov / _currentZoomRatio;
		}

		public void SetBackground(CameraClearFlags clearFlags, Color backgroundColor)
		{
			_camera.clearFlags = clearFlags;
			_camera.backgroundColor = backgroundColor;
		}

		public void SetClipPlanes(float nearClipPlane, float farClipPlane)
		{
			_camera.nearClipPlane = nearClipPlane;
			_camera.farClipPlane = farClipPlane;
		}

		public void SetCullingMask(LayerMask cullingMask)
		{
			_camera.cullingMask = cullingMask;
		}

		public LayerMask GetCullingMask()
		{
			return _camera.cullingMask;
		}

		public void Activate()
		{
			_camera.gameObject.SetActiveFast(active: true);
		}

		public void Deactivate()
		{
			_camera.gameObject.SetActiveFast(active: false);
		}

		public bool IsActive()
		{
			return _camera.gameObject.activeSelf;
		}

		public void ClearCameraAnimation()
		{
			int num = _camera.transform.DOKill();
			_moveXTween?.Kill();
			_moveYTween?.Kill();
			_moveZTween?.Kill();
			_moveXTween = null;
			_moveYTween = null;
			_moveZTween = null;
			_zoomTween?.Kill();
			_zoomTween = null;
			_rotateXTween?.Kill();
			_rotateYTween?.Kill();
			_rotateZTween?.Kill();
			_rotateXTween = null;
			_rotateYTween = null;
			_rotateZTween = null;
			_currentXRotation = 0f;
			_currentYRotation = 0f;
			_currentZRotation = 0f;
			_currentXPosition = 0f;
			_currentYPosition = 0f;
			_currentZPosition = 0f;
			_currentZoomRatio = 1f;
			SetPosition(MathUtility.ZeroVector3);
			SetRotation(MathUtility.IdentityQuaternion);
			SetFov(_fieldOfView);
		}

		void ICamera.SetCameraInfo(in Camera cameraInfo)
		{
			SetCameraInfo(in cameraInfo);
		}
	}
}
