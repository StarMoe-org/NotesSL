using Fwk.Cam;
using Fwk.Generic;
using UnityEngine;

namespace App.Live
{
	public class LiveCameraConfig
	{
		private readonly int _liveMainVolumeMask = LayerMask.GetMask("Default");

		public void ApplyLiveCameraConfig()
		{
			SingletonBehaviour<CameraManager>.Instance?.MainCamera.SetRenderPostProcessing(isOn: false);
			CameraManager instance = SingletonBehaviour<CameraManager>.Instance;
			if (instance is not null)
			{
				int liveMainVolumeMask = _liveMainVolumeMask;
				instance.MainCamera.SetVolumeMask(liveMainVolumeMask);
			}
		}

		public void RestoreCameraConfig()
		{
			SingletonBehaviour<CameraManager>.Instance?.MainCamera.SoftwareReset();
		}
	}
}
