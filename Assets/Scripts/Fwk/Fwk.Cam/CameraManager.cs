using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Fwk.Cam
{
	public class CameraManager : SingletonBehaviour<CameraManager>
	{
		[SerializeField]
		private Camera _mainCamera;

		[SerializeField]
		private Camera _subCamera;

		[SerializeField]
		private UniversalAdditionalCameraData _mainCameraData;

		[SerializeField]
		private UniversalAdditionalCameraData _subCameraData;

		public ICamera MainCamera { get; private set; }

		public ICamera SubCamera { get; private set; }

		public CameraShakeController CameraShake { get; } = new CameraShakeController();

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			ResetPosition();
			MainCamera.SoftwareReset();
			SubCamera.SoftwareReset();
			return UniTask.CompletedTask;
		}

		public void Boot()
		{
			InitMainCamera();
			InitSubCamera();
			CameraShake.Boot(gameObject.transform);
		}

		private void InitMainCamera()
		{
			MainCamera = new UniversalCamera();
			MainCamera.Init(_mainCamera, _mainCameraData);
			MainCamera.SetRenderer(0);
			MainCamera.SetRenderType(CameraRenderType.Base);
			MainCamera.SetRenderPostProcessing(isOn: true);
			MainCamera.Activate();
		}

		private void InitSubCamera()
		{
			SubCamera = new UniversalCamera();
			SubCamera.Init(_subCamera, _subCameraData);
			SubCamera.SetRenderer(0);
			SubCamera.SetRenderType(CameraRenderType.Overlay);
			SubCamera.SetRenderPostProcessing(isOn: true);
			DisuseSubCamera();
		}

		public void DisuseSubCamera()
		{
			if (IsUsingSubCamera())
			{
				if (SubCamera.IsMatchRenderType(CameraRenderType.Overlay))
				{
					ICamera camera = SubCamera;
					MainCamera.RemoveCameraStack(camera.Camera);
				}
				SubCamera.Deactivate();
			}
		}

		public bool IsUsingSubCamera()
		{
			return SubCamera.IsActive();
		}

		public void SetPosition(Vector3 position)
		{
			gameObject.transform.position = position;
		}

		public void ResetPosition(bool clearCameraShake = true)
		{
			if (clearCameraShake)
			{
				CameraShake.ResetCameraShake();
			}
			SetPosition(Vector3.zero);
		}
	}
}
