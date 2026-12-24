using System;
using System.Collections.Generic;
using Fwk.Cam;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Fwk.UI
{
	public sealed class UICameraController : MonoBehaviour
	{
		[SerializeField]
		private Camera _uiCamera;

		[SerializeField]
		private UniversalAdditionalCameraData _uiCameraData;

		private ICamera _mainCamera;

		private ICamera _subCamera;

		public ICamera CurrentCamera { get; private set; }

		public ICamera UICamera { get; private set; }

		private void OnDestroy()
		{
			CurrentCamera = null;
			UICamera = null;
			_mainCamera = null;
		}

		public void SoftReset()
		{
			UICamera.SoftwareReset();
		}

		public void Init(ICamera main, ICamera sub)
		{
			UICamera = new UniversalCamera();
			UICamera.Init(_uiCamera, _uiCameraData);
			UICamera.SetRenderer(0);
			UICamera.SetRenderType(CameraRenderType.Overlay);
			UICamera.SetRenderPostProcessing(isOn: false);
			UICamera.Deactivate();
			CurrentCamera = main;
			_mainCamera = main;
			_subCamera = sub;
		}

		public void UseMainCamera(List<UIWidget> widgets)
		{
			ICamera camera = CurrentCamera;
			ICamera mainCamera = _mainCamera;
			if (camera == mainCamera)
			{
				return;
			}
			mainCamera.RemoveCameraStack(UICamera.Camera);
			CurrentCamera = _mainCamera;
			int mask = LayerMask.GetMask("UI");
			LayerMask cullingMask = (int)_mainCamera.GetCullingMask() | mask;
			_mainCamera.SetCullingMask(cullingMask);
			foreach (UIWidget widget in widgets)
			{
				widget.OnCameraChanged(CurrentCamera.Camera);
			}
		}

		public void UseUICamera(List<UIWidget> widgets, CanvasSortOrder targetCanvasSortOrder = CanvasSortOrder.World, int useMainCameraLayerId = 0, int useSubCameraLayerId = 0)
		{
			ICamera camera = CurrentCamera;
			if (camera != _mainCamera)
			{
				return;
			}
			camera.AddCameraStack(UICamera.Camera);
			CurrentCamera = UICamera;
			int mask = LayerMask.GetMask("UI");
			LayerMask cullingMask = (int)_mainCamera.GetCullingMask() & ~mask;
			_mainCamera.SetCullingMask(cullingMask);
			List<UIWidget>.Enumerator enumerator = widgets.GetEnumerator();
			UIWidget uIWidget = null;
			UIWidget uIWidget2 = null;
			Camera camera2 = null;
			Camera camera3 = null;
			Camera camera4 = null;
			Camera camera5 = null;
			int num = 0;
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					UIWidget current = enumerator.Current;
					if (current.CanvasSortOrder >= targetCanvasSortOrder)
					{
						Camera camera6 = CurrentCamera.Camera;
						Camera camera7 = _mainCamera.Camera;
						bool flag = _subCamera.IsActive();
						Camera camera8;
						int useMainCameraLayerId2;
						Camera mainCamera;
						Camera currentCamera;
						UIWidget uIWidget4;
						if (flag)
						{
							camera8 = _subCamera.Camera;
							UIWidget uIWidget3 = ((!flag) ? uIWidget : current);
							Camera camera9 = ((!flag) ? camera2 : camera6);
							Camera camera10 = ((!flag) ? camera4 : camera7);
							useMainCameraLayerId2 = ((!flag) ? num : useMainCameraLayerId);
							mainCamera = camera10;
							currentCamera = camera9;
							uIWidget4 = uIWidget3;
						}
						else
						{
							camera8 = _mainCamera.Camera;
							UIWidget uIWidget5 = ((!flag) ? current : uIWidget2);
							Camera camera11 = ((!flag) ? camera6 : camera3);
							Camera camera12 = ((!flag) ? camera7 : camera5);
							useMainCameraLayerId2 = ((!flag) ? useMainCameraLayerId : num2);
							mainCamera = camera12;
							currentCamera = camera11;
							uIWidget4 = uIWidget5;
						}
						uIWidget4.OnCameraChanged(currentCamera, mainCamera, useMainCameraLayerId2, camera8, useSubCameraLayerId);
						UIWidget uIWidget6 = ((!flag) ? uIWidget : current);
						UIWidget uIWidget7 = ((!flag) ? current : uIWidget2);
						Camera camera13 = ((!flag) ? camera2 : camera6);
						Camera camera14 = ((!flag) ? camera6 : camera3);
						Camera camera15 = ((!flag) ? camera4 : camera7);
						Camera camera16 = ((!flag) ? camera7 : camera5);
						int num3 = ((!flag) ? num : useMainCameraLayerId);
						num2 = ((!flag) ? useMainCameraLayerId : num2);
						num = num3;
						camera5 = camera16;
						camera4 = camera15;
						camera3 = camera14;
						camera2 = camera13;
						uIWidget2 = uIWidget7;
						uIWidget = uIWidget6;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
