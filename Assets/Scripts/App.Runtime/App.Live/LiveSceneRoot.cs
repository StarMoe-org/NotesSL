using System;
using Fwk.Cam;
using Fwk.Env;
using Fwk.Generic;
using UnityEngine;

namespace App.Live
{
	public sealed class LiveSceneRoot : SceneRoot
	{
		[SerializeField]
		private Camera[] _cameraStacks;

		public override void Setup()
		{
		}

		protected override void OnCameraSetup()
		{
			base.OnCameraSetup();
			Camera[] cameraStacks = _cameraStacks;
			int num = cameraStacks.Length;
			if (num < 1)
			{
				return;
			}
			CameraManager instance = SingletonBehaviour<CameraManager>.Instance;
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new IndexOutOfRangeException();
				}
				ICamera mainCamera = instance.MainCamera;
				if (mainCamera == null)
				{
					throw new NullReferenceException();
				}
				mainCamera.AddCameraStack(cameraStacks[(nint)num2]);
				int num4 = cameraStacks.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		protected override void OnShutdown()
		{
			Camera[] cameraStacks = _cameraStacks;
			int num = cameraStacks.Length;
			if (num < 1)
			{
				return;
			}
			CameraManager instance = SingletonBehaviour<CameraManager>.Instance;
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new IndexOutOfRangeException();
				}
				ICamera mainCamera = instance.MainCamera;
				if (mainCamera == null)
				{
					throw new NullReferenceException();
				}
				mainCamera.RemoveCameraStack(cameraStacks[(nint)num2]);
				int num4 = cameraStacks.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}
	}
}
