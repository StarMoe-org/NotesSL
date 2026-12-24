using Fwk.Config;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Env
{
	public abstract class EnvironmentManager
	{
		protected SceneRoot CurrentSceneRoot { get; private set; }

		public bool ExistsSceneRoot()
		{
			return CurrentSceneRoot != null;
		}

		public void Kill()
		{
			if (SingletonBehaviour<GameConfig>.ExistsInstance())
			{
				SingletonBehaviour<GameConfig>.Instance.UnregisterDecorationModeChanged(ChangeDecorationsVisible);
				SingletonBehaviour<GameConfig>.Instance.UnregisterEffectModeChanged(ChangeEffectsVisible);
			}
			if (ExistsSceneRoot())
			{
				CurrentSceneRoot.Shutdown();
				CurrentSceneRoot = null;
			}
			OnKilled();
		}

		protected abstract void OnKilled();

		public void Boot<T>() where T : SceneRoot
		{
			RefreshSceneRoot<T>();
			SingletonBehaviour<GameConfig>.Instance.UnregisterDecorationModeChanged(ChangeDecorationsVisible);
			SingletonBehaviour<GameConfig>.Instance.RegisterDecorationModeChanged(ChangeDecorationsVisible);
			SingletonBehaviour<GameConfig>.Instance.UnregisterEffectModeChanged(ChangeEffectsVisible);
			SingletonBehaviour<GameConfig>.Instance.RegisterEffectModeChanged(ChangeEffectsVisible);
			OnBooted();
		}

		protected abstract void OnBooted();

		private void RefreshSceneRoot<T>() where T : SceneRoot
		{
			if (FindSceneRoot<T>(out var sceneRoot))
			{
				SetupSceneRoot(sceneRoot);
			}
		}

		private bool FindSceneRoot<T>(out SceneRoot sceneRoot) where T : SceneRoot
		{
			sceneRoot = null;
			GameObject[] array = GameObject.FindGameObjectsWithTag("SceneRoot");
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					GameObject gameObject = array[(nint)num];
					if (gameObject != null)
					{
						sceneRoot = gameObject.GetComponent<T>();
					}
					if (!(sceneRoot != null))
					{
						if (num + 1L >= array.Length)
						{
							break;
						}
						num++;
						continue;
					}
					CurrentSceneRoot = sceneRoot;
					break;
				}
			}
			return sceneRoot != null;
		}

		private void SetupSceneRoot(SceneRoot sceneRoot)
		{
			sceneRoot.Boot();
			sceneRoot.ChangeEffectsVisible(SingletonBehaviour<GameConfig>.Instance.EffectMode);
			sceneRoot.ChangeDecorationsVisible(SingletonBehaviour<GameConfig>.Instance.DecorationMode);
			OnSetup(sceneRoot);
		}

		protected abstract void OnSetup(SceneRoot sceneRoot);

		public virtual void OnUpdate(float deltaTime)
		{
		}

		private void ChangeEffectsVisible(EffectMode mode)
		{
			if (ExistsSceneRoot())
			{
				CurrentSceneRoot.ChangeEffectsVisible(mode);
			}
		}

		private void ChangeDecorationsVisible(DecorationMode mode)
		{
			if (ExistsSceneRoot())
			{
				CurrentSceneRoot.ChangeDecorationsVisible(mode);
			}
		}
	}
}
