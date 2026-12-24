using System;
using Cpp2CS;
using Fwk.Generic;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

namespace App.Live.Background
{
	public class BrainVirtualCamera : MonoBehaviour
	{
		[SerializeField]
		private CinemachineBrain _brain;

		[SerializeField]
		private CinemachineCamera _virtualCamera;

		[SerializeField]
		private bool _isCopyLens = true;

		[Header("横FOV保持")]
		[Tooltip("ON で、vcam の縦FOVを横FOV基準に補正する")]
		[SerializeField]
		private bool _keepHorizontalFov = true;

		[Tooltip("要件1: アスペクト比上限。実機がこれより横長でも横の視野はこの比率相当で頭打ちになる")]
		[SerializeField]
		private float _maxAspect = 1.7777778f;

		private float _cachedAspectNow;

		private bool _hasValidAspect;

		private bool _hasWarnedAspectUnavailable;

		private ScreenManager? _screenManager;

		public CinemachineBrain Brain => _brain;

		public CinemachineVirtualCameraBase VirtualCamera => _virtualCamera;

		public LensSettings Lens => _virtualCamera.Lens;

		private void Awake()
		{
			if (SingletonBehaviour<ScreenManager>.ExistsInstance())
			{
				_screenManager = SingletonBehaviour<ScreenManager>.Instance;
				_screenManager.RegisterResolutionChangedCallback(UpdateCachedAspect);
			}
			UpdateCachedAspect();
		}

		private void OnDestroy()
		{
			if (_screenManager != null)
			{
				_screenManager.UnregisterResolutionChangedCallback(UpdateCachedAspect);
			}
			_screenManager = null;
		}

		private void UpdateCachedAspect()
		{
			int width;
			int height;
			if (_screenManager != null)
			{
				ScreenManager screenManager = _screenManager;
				width = screenManager.Width;
				if (width < 1)
				{
					width = Screen.width;
					height = Screen.height;
				}
				else
				{
					height = screenManager.Height;
					if (height <= 0)
					{
						width = Screen.width;
						height = Screen.height;
					}
				}
			}
			else
			{
				width = Screen.width;
				height = Screen.height;
			}
			if (width >= 1 && height > 0)
			{
				_hasValidAspect = true;
				float maxAspect = _maxAspect;
				_cachedAspectNow = ((!(maxAspect < (float)width / (float)height)) ? ((float)width / (float)height) : maxAspect);
			}
			else if (!_hasValidAspect)
			{
				if (!_hasWarnedAspectUnavailable)
				{
					_hasWarnedAspectUnavailable = true;
					Debug.LogWarning("BrainVirtualCamera: 解像度が取得できないため上限アスペクトで代替する", this);
				}
				_cachedAspectNow = _maxAspect;
			}
		}

		public void ManualUpdate()
		{
			_brain.ManualUpdate();
			CopyLens(_brain.State.Lens);
			Transform transform = _brain.transform;
			_virtualCamera.transform.SetLocalPositionAndRotation(transform.localPosition, transform.localRotation);
		}

		public void ManualUpdateLensOnly()
		{
			_brain.ManualUpdate();
			CopyLens(_brain.State.Lens);
		}

		private void CopyLens(LensSettings lensSettings)
		{
			if (_isCopyLens)
			{
				float orthographicSize;
				float fieldOfView2;
				if (!_keepHorizontalFov)
				{
					float fieldOfView = lensSettings.FieldOfView;
					orthographicSize = lensSettings.OrthographicSize;
					fieldOfView2 = fieldOfView;
				}
				else
				{
					fieldOfView2 = CalcVerticalFovKeepingHorizontal(lensSettings.FieldOfView);
					orthographicSize = lensSettings.OrthographicSize;
				}
				CinemachineCamera virtualCamera = _virtualCamera;
				virtualCamera.Lens = lensSettings;
				virtualCamera.Lens.FieldOfView = fieldOfView2;
				virtualCamera.Lens.OrthographicSize = orthographicSize;
			}
		}

		private float CalcVerticalFovKeepingHorizontal(float verticalFovDeg)
		{
			if (!_hasValidAspect)
			{
				UpdateCachedAspect();
			}
			float num = NativeImports.atanf(NativeImports.tanf(verticalFovDeg * (MathF.PI / 180f) * 0.5f) * _maxAspect);
			float num2 = NativeImports.atanf(NativeImports.tanf((num + num) * 0.5f) / _cachedAspectNow);
			return (num2 + num2) * 57.29578f;
		}
	}
}
