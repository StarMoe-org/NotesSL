using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Fwk.Generic;
using Fwk.Rendering;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Fwk.UI
{
	public class UISharedRenderTextureProvider : SingletonBehaviour<UISharedRenderTextureProvider>
	{
		[SerializeField]
		private UIScreenSizeWatcher _screenSizeWatcher;

		private RenderTexture _sharedRenderTexture;

		private event Action _onRenderTextureRecreated;

		protected override void Awake()
		{
			base.Awake();
			_screenSizeWatcher.OnChanged += OnScreenSizeChanged;
		}

		protected override void OnDestroySingleton()
		{
			_screenSizeWatcher.OnChanged -= OnScreenSizeChanged;
			DisposeSharedRenderResources();
		}

		public void Boot()
		{
			CreateSharedRenderTexture();
		}

		private void CreateSharedRenderTexture()
		{
			DisposeSharedRenderResources();
			if (_sharedRenderTexture == null)
			{
				RenderTexture renderTexture = new RenderTexture(ScreenManager.ScreenWidth, ScreenManager.ScreenHeight, GraphicsFormat.R16G16B16A16_SFloat, CameraTargetDepth.Format);
				renderTexture.name = "UISharedRenderTexture";
				renderTexture.antiAliasing = 1;
				renderTexture.autoGenerateMips = false;
				renderTexture.useMipMap = false;
				_sharedRenderTexture = renderTexture;
				_sharedRenderTexture.Create();
			}
		}

		private void DisposeSharedRenderResources()
		{
			if (_sharedRenderTexture != null)
			{
				UnityEngine.Object.Destroy(_sharedRenderTexture);
				_sharedRenderTexture = null;
			}
		}

		private void OnScreenSizeChanged()
		{
			CreateSharedRenderTexture();
			this._onRenderTextureRecreated?.Invoke();
		}
	}
}
