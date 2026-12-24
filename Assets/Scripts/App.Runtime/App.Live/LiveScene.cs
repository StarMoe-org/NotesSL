using System;
using System.Threading;
using App.Generic;
using App.UI;
using Cysharp.Threading.Tasks;
using Fwk.AssetScene;
using Fwk.Cam;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Transition;
using UnityEngine;

namespace App.Live
{
	public sealed class LiveScene : GameScene
	{
		private IDisposable _liveHandler;

		private CancellationTokenRegistration _softwareResetRegistration;

		public override void Init()
		{
			SceneName = "Live";
		}

		public override void Kill()
		{
		}

		public override async UniTask OnBeforeEnter(CancellationToken token)
		{
			SingletonBase<LoadingContentManager>.Instance.SetRenderMode(RenderMode.ScreenSpaceOverlay);
			SingletonBase<LoadingIndicatorManager>.Instance.SetRenderMode(RenderMode.ScreenSpaceOverlay);
			if (!SingletonBehaviour<LiveManager>.ExistsInstance())
			{
				LiveManager manager = SingletonBehaviour<LiveManager>.CreateGameObject();
				await SingletonBehaviour<AssetSceneManager>.Instance.LoadScene("Live", isActiveScene: true, token);
				manager.Boot();
			}
		}

		public override async UniTask OnEnter(CancellationToken token)
		{
			using CancellationTokenSource linkedSource = CancellationTokenSource.CreateLinkedTokenSource(token, SoftwareReset.Token);
			CancellationToken linkedToken = linkedSource.Token;
			_softwareResetRegistration.Dispose();
			_softwareResetRegistration = SoftwareReset.Token.Register(DisposeLiveResources);
			_liveHandler = await SingletonBehaviour<LiveManager>.Instance.BootLiveAsync(linkedToken);
			if (!SoftwareReset.IsRequestedOrExecuting)
			{
				SingletonBehaviour<TransitionManager>.Instance.FadeIn();
				while (!SingletonBehaviour<TransitionManager>.Instance.IsFadeInFinished())
				{
					await UniTask.Yield(linkedToken);
				}
				SingletonBehaviour<CameraManager>.Instance.MainCamera.Deactivate();
				return;
			}
			DisposeLiveResources();
			throw new OperationCanceledException();
		}

		public override void OnUpdate()
		{
			if (SingletonBehaviour<LiveManager>.ExistsInstance())
			{
				SingletonBehaviour<LiveManager>.Instance.OnUpdate();
			}
		}

		public override void OnLateUpdate()
		{
			if (SingletonBehaviour<LiveManager>.ExistsInstance())
			{
				SingletonBehaviour<LiveManager>.Instance.OnLateUpdate();
			}
		}

		public override async UniTask OnExit(CancellationToken token)
		{
			SingletonBehaviour<TransitionManager>.Instance.FadeOutBlack();
			while (!SingletonBehaviour<TransitionManager>.Instance.IsFadeOutFinished())
			{
				await UniTask.Yield(token);
			}
			if (SingletonBehaviour<GameSceneManager>.Instance.NextSceneName == "Home")
			{
				SingletonBase<LoadingContentManager>.Instance.Play(withProgress: false, 2f);
			}
			else if (SingletonBehaviour<GameSceneManager>.Instance.NextSceneName == "Result")
			{
				SingletonBase<LoadingIndicatorManager>.Instance.Play();
			}
		}

		public override async UniTask OnAfterExit(CancellationToken token)
		{
			try
			{
				if (SingletonBehaviour<LiveManager>.ExistsInstance())
				{
					await SingletonBehaviour<LiveManager>.Instance.KillAsync(token);
				}
			}
			finally
			{
				_softwareResetRegistration.Dispose();
				_softwareResetRegistration = default;
				DisposeLiveResources();
				RestoreOutgameDisplay();
			}
		}

		private void DisposeLiveResources()
		{
			_liveHandler?.Dispose();
			_liveHandler = null;
			LiveResourceLoaderLocator.DisposeResourceLoaderIfExists();
		}

		private static void RestoreOutgameDisplay()
		{
			if (SingletonBehaviour<CameraManager>.ExistsInstance())
			{
				SingletonBehaviour<CameraManager>.Instance.MainCamera.Activate();
			}
			if (SingletonBase<LoadingIndicatorManager>.ExistsInstance())
			{
				SingletonBase<LoadingIndicatorManager>.Instance.SetRenderMode(RenderMode.ScreenSpaceCamera);
			}
			if (SingletonBehaviour<GameSceneManager>.ExistsInstance() && SingletonBase<LoadingContentManager>.ExistsInstance() && SingletonBehaviour<GameSceneManager>.Instance.NextSceneName != "Home")
			{
				SingletonBase<LoadingContentManager>.Instance.SetRenderMode(RenderMode.ScreenSpaceCamera);
			}
		}
	}
}
