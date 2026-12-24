using System;
using System.Collections.Generic;
using System.Threading;
using App.Config;
using App.Download;
using App.Generic;
using App.Live;
using App.Local;
using App.UI;
using App.Utility;
using Cysharp.Threading.Tasks;
using Fwk.AssetDownload;
using Fwk.Cam;
using Fwk.Config;
using Fwk.Cri;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Input;
using Fwk.Localization;
using Fwk.Master;
using Fwk.Resource;
using Fwk.Sound;
using Fwk.Transition;
using Fwk.UI;
using Fwk.UI.Rendering;
using Fwk.Video;
using Fwk.Volume;
using Live2DAnimation;
using ReNotes;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
#if UNITY_WEBGL && !UNITY_EDITOR
using Front = NotesSL.NSWeb;
#else
using Front = NotesSL.NSBootDashboard;
#endif

namespace NotesSL
{
	/// <summary>
	/// The app's first scene runs this in place of the game's AppMain. It starts the same managers in the same order, without
	/// what a player of songs has no use for (login, shop, ads, trackers, notifications, anti-cheat), and opens the start
	/// screen (<see cref="NSBootDashboard"/>) where the game would open its title. In the browser the page around it takes the
	/// start screen's place (NSWeb).
	/// </summary>
	public sealed class NotesSLMain : GameMain
	{
		private Front dashboard;

		protected override async UniTask OnStart(CancellationToken token)
		{
			Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
			Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
			UnityEngine.Debug.developerConsoleEnabled = false;
			UnityEngine.Debug.developerConsoleVisible = false;
			// In a development build three fingers on the screen open URP's debug menu, which playing does all the time.
			UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
			dashboard = Front.Create();
			try
			{
				BootManagers();
				await SingletonBehaviour<ResourceManager>.Instance.SetupAsync(token);
				ReNotesCdn.Install();
				await SingletonBehaviour<ResourceManager>.Instance.LoadCatalogAsync(token);
				await SetupManagersAsync(token);
				SingletonBehaviour<TransitionManager>.Instance.FadeInImmediate();
				SingletonBehaviour<AppTimeManager>.Instance.PlayGame();
				SingletonBehaviour<GameSceneManager>.Instance.ChangeSceneWithToken(NSScenes.Panel, token);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				dashboard.BootFailed(ex);
			}
		}

		private static void BootManagers()
		{
			UnityEngine.Random.InitState(Environment.TickCount);
			EnhancedTouchSupport.Enable();
			CameraManager cameras = SingletonBehaviour<CameraManager>.Instance;
			cameras.Boot();
			SingletonBehaviour<CriWareConfig>.Instance.Boot();
			AppConfig.Instance.Boot();
			SingletonBase<InputManager>.Instance.Boot();
			SingletonBehaviour<LocalizeManager>.Instance.Boot();
			SingletonBehaviour<SoundManager>.Instance.Boot();
			SingletonBehaviour<VideoManager>.Instance.Boot();
			SingletonBase<LoadingIndicatorManager>.Instance.Boot();
			SingletonBehaviour<AssetDownloadManager>.Instance.Boot(new RetryableDownloadErrorHandler());
			SingletonBehaviour<ResourceManager>.Instance.Boot(null, new CatalogLater());
			SingletonBehaviour<UIManager>.Instance.Boot(cameras.MainCamera, cameras.SubCamera, SingletonBehaviour<SoundManager>.Instance);
			SingletonBehaviour<UISharedRenderTextureProvider>.Instance.Boot();
			SingletonBase<VolumeManager>.Instance.Boot(cameras.MainCamera, cameras.SubCamera);
			SingletonBehaviour<TransitionManager>.Instance.Boot();
			SingletonBehaviour<GameSceneManager>.Instance.Boot(new NSScenes());
			foreach (IMasterLoader loader in NSGame.MasterLoaders) SingletonBase<MasterDataManager>.Instance.RegisterLoader(loader);
			var crypt = new App.Crypto.CryptProvider();
			SingletonBase<MasterDataManager>.Instance.Boot(crypt);
			SingletonBase<LocalData>.Instance.Boot(crypt);
			SingletonBehaviour<UIManager>.Instance.UseUICamera();
			MasterDataManager.TableText = ReNotesMaster.Table;
			LiveResourceLoader.Downloader = NSLaunch.DownloadAsync;
			LiveEntryPoint.SoloLiveCompleted = NSLaunch.OnCompleted;
			LiveEntryPoint.SoloLiveJudged = NSTiming.Judged;
			LiveEntryPoint.SoloLivePaused = NSTiming.Paused;
			LiveEntryPoint.SoloLiveRetried = NSTiming.Reset;
		}

		private static async UniTask SetupManagersAsync(CancellationToken token)
		{
			await UniTask.WhenAll(new[]
			{
				SingletonBase<LoadingIndicatorManager>.Instance.SetupAsync(token),
				SingletonBehaviour<CommonDialogManager>.Instance.SetupAsync(token),
				SingletonBase<SystemMessageManager>.Instance.SetupAsync(token),
				SingletonBase<LoadingContentManager>.Instance.SetupAsync(token)
			});
			LocalData local = SingletonBase<LocalData>.Instance;
			await local.LoadAsync(token);
			AppConfig.Instance.Setup(local, local.Cache, SingletonBehaviour<SoundManager>.Instance, SingletonBehaviour<VideoManager>.Instance, token);
		}

		protected override void OnPause()
		{
		}

		protected override void OnResume()
		{
		}

		protected override async UniTask OnQuit(CancellationToken token)
		{
			if (SingletonBase<LocalData>.ExistsInstance() && SingletonBase<LocalData>.Instance.IsLoaded()) await SingletonBase<LocalData>.Instance.SaveAsync(token);
		}

		protected override void OnUpdate()
		{
			if (SingletonBehaviour<GameConfig>.ExistsInstance()) AppConfig.Instance.OnUpdate();
			if (SingletonBehaviour<SoundManager>.ExistsInstance()) SingletonBehaviour<SoundManager>.Instance.OnUpdate();
			if (SingletonBehaviour<VideoManager>.ExistsInstance()) SingletonBehaviour<VideoManager>.Instance.OnUpdate();
			if (SingletonBehaviour<GameSceneManager>.ExistsInstance()) SingletonBehaviour<GameSceneManager>.Instance.OnUpdate();
			if (SingletonBehaviour<TransitionManager>.ExistsInstance()) SingletonBehaviour<TransitionManager>.Instance.OnUpdate();
			if (SingletonBehaviour<CommonDialogManager>.ExistsInstance()) SingletonBehaviour<CommonDialogManager>.Instance.OnUpdate();
			if (SingletonBase<LocalData>.ExistsInstance() && SingletonBase<LocalData>.Instance.IsLoaded()) SingletonBase<LocalData>.Instance.OnUpdate();
			if (SingletonBehaviour<Live2DCharacterPool>.ExistsInstance()) SingletonBehaviour<Live2DCharacterPool>.Instance.OnUpdate();
		}

		protected override void OnLateUpdate()
		{
			if (SingletonBehaviour<GameConfig>.ExistsInstance()) AppConfig.Instance.OnLateUpdate();
			if (SingletonBehaviour<GameSceneManager>.ExistsInstance()) SingletonBehaviour<GameSceneManager>.Instance.OnLateUpdate();
			if (SingletonBehaviour<Live2DCharacterPool>.ExistsInstance()) SingletonBehaviour<Live2DCharacterPool>.Instance.OnLateUpdate();
		}

		/// <summary>The CDN's catalog comes with the start screen's sync (ReNotesCdn), not at boot; this build's own assets need none.</summary>
		private sealed class CatalogLater : ICatalogLoader
		{
			public bool IsLoaded => true;

			public UniTask LoadAsync(CancellationToken token) => UniTask.CompletedTask;

			public void Unload()
			{
			}
		}
	}
}
