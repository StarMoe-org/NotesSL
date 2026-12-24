using System;
using System.Threading;
using App.Home;
using Cysharp.Threading.Tasks;
using Fwk.AssetScene;
using Fwk.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace App.Live
{
	public sealed class LiveManager : SingletonBehaviour<LiveManager>
	{
		private LiveEntryPoint _liveEntryPoint;

		[CanBeNull]
		private LiveCameraConfig _liveCameraConfig;

		private LiveEnvironmentManager _environmentManager;

		protected override async UniTask OnKillAsync(CancellationToken token)
		{
			LiveEnvironmentManager environmentManager = _environmentManager;
			if (environmentManager != null)
			{
				environmentManager.Kill();
				_environmentManager = null;
			}
			_liveCameraConfig?.RestoreCameraConfig();
			if (SingletonBehaviour<AssetSceneManager>.ExistsInstance())
			{
				await SingletonBehaviour<AssetSceneManager>.Instance.UnloadScene("Live", token, forceCleanAssets: true);
			}
			UnityEngine.Object.Destroy(gameObject);
		}

		public void Boot()
		{
			_environmentManager = new LiveEnvironmentManager();
			_environmentManager.Boot<LiveSceneRoot>();
			_liveCameraConfig = new LiveCameraConfig();
			_liveCameraConfig.ApplyLiveCameraConfig();
		}

		public void OnUpdate()
		{
			LiveSelfRenderCamera.UpdateGlobalFrame(Time.deltaTime);
			float gameDeltaTime = AppTimeManager.GetGameDeltaTime();
			_environmentManager.OnUpdate(gameDeltaTime);
			_liveEntryPoint.OnUpdate(gameDeltaTime);
		}

		public void OnLateUpdate()
		{
			float gameDeltaTime = AppTimeManager.GetGameDeltaTime();
			_liveEntryPoint.OnLateUpdate(gameDeltaTime);
		}

		public UniTask<IDisposable> BootLiveAsync(CancellationToken token)
		{
			_liveEntryPoint = GameObject.FindWithTag("EntryPoint").GetComponent<LiveEntryPoint>();
			return _liveEntryPoint.EntryAsync(token);
		}
	}
}
