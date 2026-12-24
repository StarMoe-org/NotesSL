using System.Threading;
using App.Live;
using Cysharp.Threading.Tasks;
using Fwk.Cam;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Transition;
using Fwk.UI;
#if UNITY_WEBGL && !UNITY_EDITOR
using Front = NotesSL.NSWeb;
#else
using Front = NotesSL.NSBootDashboard;
#endif

namespace NotesSL
{
	/// <summary>The game's scenes here: the real live, and the start screen wherever the game would go to its home or its result.</summary>
	public sealed class NSScenes : IGameSceneFactory
	{
		public const string Panel = "Home";
		public const string Live = "Live";

		public GameScene CreateGameScene(string sceneName)
		{
			GameScene scene = sceneName == Live ? (GameScene)new LiveScene() : new PanelScene();
			scene.Init();
			return scene;
		}

		private sealed class PanelScene : GameScene
		{
			public override void Init()
			{
				SceneName = Panel;
			}

			public override void Kill()
			{
			}

			public override UniTask OnEnter(CancellationToken token)
			{
				// What the game's LiveScene leaves up on the way out: its loading screen and the black of its fade.
				if (SingletonBase<App.Generic.LoadingContentManager>.ExistsInstance()) SingletonBase<App.Generic.LoadingContentManager>.Instance.Stop();
				if (SingletonBase<App.UI.LoadingIndicatorManager>.ExistsInstance()) SingletonBase<App.UI.LoadingIndicatorManager>.Instance.Stop();
				SingletonBehaviour<UIManager>.Instance.UseUICamera();
				SingletonBehaviour<CameraManager>.Instance.MainCamera.Activate();
				SingletonBehaviour<TransitionManager>.Instance.FadeIn();
				Front.Instance.Open();
				return UniTask.CompletedTask;
			}

			/// <summary>As the game leaves its home for a live: to black, then the loading screen with its song tips and progress.</summary>
			public override async UniTask OnExit(CancellationToken token)
			{
				Front.Instance.Close();
				TransitionManager transition = SingletonBehaviour<TransitionManager>.Instance;
				transition.FadeOutBlack();
				while (!transition.IsFadeOutFinished()) await UniTask.Yield(token);
				if (SingletonBehaviour<GameSceneManager>.Instance.NextSceneName == Live) SingletonBase<App.Generic.LoadingContentManager>.Instance.Play(withProgress: true, 2f);
			}
		}
	}
}
