using System;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using Unity.Cinemachine;
using UnityEngine;

namespace App.Live.Background
{
	public class LiveFinishPullBackCamera
	{
		private readonly CinemachineCamera _camera;

		private Vector3 _startPosition;

		private Quaternion _startRotation;

		private LensSettings _startLens;

		private float _elapsed;

		public CinemachineCamera Camera => _camera;

		public LiveFinishPullBackCamera(CinemachineCamera camera)
		{
			_camera = camera;
		}

		public void Begin(CameraState brainState, in LiveFinishPullBackSettings settings)
		{
			Begin(brainState.GetFinalPosition(), brainState.GetFinalOrientation(), brainState.Lens, in settings);
		}

		public void Begin(Vector3 position, Quaternion rotation, LensSettings lens, in LiveFinishPullBackSettings settings)
		{
			_startPosition = position;
			_startRotation = rotation;
			_startLens = lens;
			Restart(in settings);
		}

		public void Restart(in LiveFinishPullBackSettings settings)
		{
			_elapsed = 0f;
			Apply(0f, in settings);
		}

		public void ManualUpdate(float deltaTime, in LiveFinishPullBackSettings settings)
		{
			float elapsed = _elapsed;
			float duration = settings.Duration;
			_elapsed = elapsed + deltaTime;
			float time = ((duration > 0f) ? (((elapsed + deltaTime) / duration < 0f) ? 0f : ((!((elapsed + deltaTime) / duration > 1f)) ? ((elapsed + deltaTime) / duration) : 1f)) : 1f);
			Apply(settings.Curve.Evaluate(time), in settings);
		}

		private void Apply(float progress, in LiveFinishPullBackSettings settings)
		{
			Vector3 vector = _startRotation * Vector3.back;
			float z = _startPosition.z;
			float distance = settings.Distance;
			float x = _startPosition.x;
			float y = _startPosition.y;
			CinemachineCamera camera = _camera;
			if (camera is null)
			{
				throw new NullReferenceException();
			}
			float height = settings.Height;
			float z2 = Vector3.up.z;
			float x2 = Vector3.up.x;
			float y2 = Vector3.up.y;
			Transform transform = camera.transform;
			if (transform is null)
			{
				throw new NullReferenceException();
			}
			transform.SetPositionAndRotation(rotation: _startRotation, position: new Vector3
			{
				x = x + vector.x * (distance * progress) + x2 * (height * progress),
				y = y + vector.y * (distance * progress) + y2 * (height * progress),
				z = z + vector.z * (distance * progress) + z2 * (height * progress)
			});
			float fieldOfView = _startLens.FieldOfView;
			float fieldOfViewOffset = settings.FieldOfViewOffset;
			CinemachineCamera camera2 = _camera;
			float orthographicSize = _startLens.OrthographicSize;
			float nearClipPlane = _startLens.NearClipPlane;
			float farClipPlane = _startLens.FarClipPlane;
			float dutch = _startLens.Dutch;
			LensSettings.OverrideModes modeOverride = _startLens.ModeOverride;
			Camera.GateFitMode gateFit = _startLens.PhysicalProperties.GateFit;
			LensSettings.PhysicalSettings physicalProperties = _startLens.PhysicalProperties;
			float anamorphism = _startLens.PhysicalProperties.Anamorphism;
			bool orthoFromCamera = Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref _startLens).m_OrthoFromCamera;
			bool physicalFromCamera = Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref _startLens).m_PhysicalFromCamera;
			float aspectFromCamera = Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref _startLens).m_AspectFromCamera;
			camera2.Lens.FieldOfView = ((fieldOfView + fieldOfViewOffset * progress < 1f) ? 1f : ((!(fieldOfView + fieldOfViewOffset * progress > 179f)) ? (fieldOfView + fieldOfViewOffset * progress) : 179f));
			camera2.Lens.OrthographicSize = orthographicSize;
			camera2.Lens.NearClipPlane = nearClipPlane;
			camera2.Lens.FarClipPlane = farClipPlane;
			camera2.Lens.Dutch = dutch;
			camera2.Lens.ModeOverride = modeOverride;
			camera2.Lens.PhysicalProperties = physicalProperties;
			Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref camera2.Lens).m_OrthoFromCamera = orthoFromCamera;
			Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref camera2.Lens).m_PhysicalFromCamera = physicalFromCamera;
			Unsafe.As<LensSettings, Unity_Cinemachine_LensSettings>(ref camera2.Lens).m_AspectFromCamera = aspectFromCamera;
		}
	}
}
