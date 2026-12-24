using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundSubCameraController
	{
		private readonly LiveSelfRenderCamera _camera;

		private readonly float _defaultSize = 1.3f;

		private readonly Transform _transform;

		public LiveBackgroundSubCameraController(LiveSelfRenderCamera camera)
		{
			_camera = camera;
			_defaultSize = _camera.Camera.orthographicSize;
			_transform = camera.transform;
		}

		public void Initialize(RenderTexture renderTexture, int cameraFPS)
		{
			_camera.SetRenderFrame(cameraFPS);
			_camera.Camera.targetTexture = renderTexture;
			_camera.gameObject.SetActiveFast(active: true);
			_camera.StopRender(isStopRender: false);
			_camera.SetCulled(isCulled: false);
			_camera.SetActive(isActive: true);
		}

		public void SetActive(bool isActive)
		{
			_camera.SetActive(isActive);
		}

		public void StopRender(bool isStopRender)
		{
			_camera.StopRender(isStopRender);
		}

		public void SetCulled(bool isCulled)
		{
			_camera.SetCulled(isCulled);
		}

		public void SetCharaCameraPosition(Vector3 worldPosition, Vector3 eulerAngles, float cameraSize = 1f)
		{
			_transform.position = worldPosition;
			_transform.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z);
			_camera.Camera.orthographicSize = _defaultSize * cameraSize;
		}
	}
}
