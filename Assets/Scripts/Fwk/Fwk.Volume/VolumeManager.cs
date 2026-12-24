using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Cam;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Fwk.Volume
{
	public class VolumeManager : SingletonBase<VolumeManager>
	{
		private ICamera _mainCamera;

		private ICamera _subCamera;

		private readonly List<Camera> _additionalCameras = new List<Camera>();

		private readonly Dictionary<Camera, bool> _forceUpdateFlags = new Dictionary<Camera, bool>();

		private readonly HashSet<Camera> _alwaysUpdateCameras = new HashSet<Camera>();

		private readonly Dictionary<Camera, UniversalAdditionalCameraData> _cameraDataCache = new Dictionary<Camera, UniversalAdditionalCameraData>();

		private bool _isBooted;

		public void Boot(ICamera mainCamera = null, ICamera subCamera = null)
		{
			if (!_isBooted)
			{
				_mainCamera = mainCamera;
				_isBooted = true;
				_subCamera = subCamera;
				ICamera mainCamera2 = _mainCamera;
				if (mainCamera2 != null)
				{
					MarkAlwaysUpdate(mainCamera2.Camera);
					CacheCameraData(_mainCamera.Camera);
				}
				ICamera subCamera2 = _subCamera;
				if (subCamera2 != null)
				{
					MarkAlwaysUpdate(subCamera2.Camera);
					CacheCameraData(_subCamera.Camera);
				}
				RunVolumeUpdateLoop().Forget();
			}
		}

		private void CacheCameraData(Camera camera)
		{
			if (camera != null && !_cameraDataCache.ContainsKey(camera) && camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				_cameraDataCache[camera] = component;
			}
		}

		public void MarkAlwaysUpdate(Camera camera)
		{
			bool flag = _alwaysUpdateCameras.Add(camera);
			if (!_isBooted)
			{
				Boot();
			}
		}

		private async UniTask RunVolumeUpdateLoop()
		{
			while (true)
			{
				await UniTask.Yield(PlayerLoopTiming.PostLateUpdate);
				if (!Application.isPlaying)
				{
					break;
				}
				if (!UnityEngine.Rendering.VolumeManager.instance.isInitialized)
				{
					continue;
				}
				UpdateIfNeeded(_mainCamera);
				UpdateIfNeeded(_subCamera);
				foreach (Camera additionalCamera in _additionalCameras)
				{
					UpdateIfNeeded(additionalCamera);
				}
				_forceUpdateFlags.Clear();
			}
		}

		private void UpdateIfNeeded(ICamera icam)
		{
			if (!(icam?.Camera == null) && icam.IsActive())
			{
				UpdateIfNeeded(icam.Camera);
			}
		}

		private void UpdateIfNeeded(Camera camera)
		{
			if (camera == null || !camera.isActiveAndEnabled || !_cameraDataCache.TryGetValue(camera, out var value))
			{
				return;
			}
			VolumeStack volumeStack = value.volumeStack;
			if (volumeStack != null && !volumeStack.isValid)
			{
				value.volumeStack = null;
			}
			if (!_alwaysUpdateCameras.Contains(camera))
			{
				if (_forceUpdateFlags.ContainsKey(camera))
				{
					camera.UpdateVolumeStack();
				}
			}
			else
			{
				camera.UpdateVolumeStack();
			}
		}
	}
}
