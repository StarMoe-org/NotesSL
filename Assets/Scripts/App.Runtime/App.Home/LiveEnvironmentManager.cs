using App.Live;
using Fwk.Env;

namespace App.Home
{
	public class LiveEnvironmentManager : EnvironmentManager
	{
		protected override void OnKilled()
		{
		}

		protected override void OnBooted()
		{
		}

		protected override void OnSetup(SceneRoot sceneRoot)
		{
			LiveSceneRoot liveSceneRoot = ((sceneRoot is not null) ? (sceneRoot as LiveSceneRoot) : null);
			if (liveSceneRoot == null)
			{
				Debug.LogError("LiveSceneRoot is null.");
			}
			else
			{
				liveSceneRoot.Setup();
			}
		}

		public override void OnUpdate(float deltaTime)
		{
		}
	}
}
