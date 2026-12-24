using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Fwk.Cam
{
	public interface ICamera
	{
		Camera Camera { get; }

		void SoftwareReset();

		void Init(Camera camera, UniversalAdditionalCameraData cameraData);

		void SetRenderer(int rendererIndex);

		void SetRenderType(CameraRenderType renderType);

		bool IsMatchRenderType(CameraRenderType renderType);

		void SetRenderPostProcessing(bool isOn);

		void SetAntialiasingOff();

		void SetAntialiasingFxAA();

		void SetVolumeMask(LayerMask volumeMask);

		void AddCameraStack(Camera stackCamera);

		void RemoveCameraStack(Camera stackCamera);

		void SetCameraInfo(in Camera cameraInfo);

		void SetCullingMask(LayerMask cullingMask);

		LayerMask GetCullingMask();

		void Activate();

		void Deactivate();

		bool IsActive();
	}
}
