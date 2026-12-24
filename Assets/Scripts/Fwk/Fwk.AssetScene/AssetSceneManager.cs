using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Fwk.AssetScene
{
	public class AssetSceneManager : SingletonBehaviour<AssetSceneManager>
	{
		internal class SceneLoader
		{
			public ResourceEntity ResourceEntity;

			public async UniTask Destroy(CancellationToken token)
			{
				if (ResourceEntity != null)
				{
					while (!ResourceEntity.IsDone)
					{
						await UniTask.Yield(token);
					}
					if (SingletonBehaviour<ResourceManager>.ExistsInstance())
					{
						await SingletonBehaviour<ResourceManager>.Instance.UnloadSceneAsync(ResourceEntity, token);
					}
				}
			}
		}

		private readonly Dictionary<string, SceneLoader> _sceneLoaders = new Dictionary<string, SceneLoader>();

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			return UnloadSceneAll(cancellationToken);
		}

		public async UniTask UnloadSceneAll(CancellationToken token)
		{
			SceneLoader[] source = _sceneLoaders.Values.ToArray();
			_sceneLoaders.Clear();
			await UniTask.WhenAll(source.Select((SceneLoader loader) => loader.Destroy(token)));
		}

		public UniTask LoadScene(string sceneName, bool isActiveScene, CancellationToken token, Action<float> onProgress = null)
		{
			return LoadScene(sceneName, ZString.Concat("Scene/", sceneName), isActiveScene, token, onProgress);
		}

		public async UniTask LoadScene(string sceneName, string sceneAddress, bool isActiveScene, CancellationToken token, Action<float> onProgress = null)
		{
			if (!_sceneLoaders.TryGetValue(sceneName, out var _))
			{
				SceneLoader sceneLoader = new SceneLoader();
				sceneLoader.ResourceEntity = await SingletonBehaviour<ResourceManager>.Instance.LoadSceneAsync(sceneAddress, token, LoadSceneMode.Additive, onProgress);
				_sceneLoaders[sceneName] = sceneLoader;
				if (isActiveScene)
				{
					SetActiveScene(sceneName);
				}
			}
		}

		public void SetActiveScene(string sceneName)
		{
			Dictionary<string, SceneLoader> sceneLoaders = _sceneLoaders;
			if (sceneLoaders != null && sceneLoaders.TryGetValue(sceneName, out var value) && value.ResourceEntity.SceneInstance.HasValue)
			{
				bool flag = SceneManager.SetActiveScene(value.ResourceEntity.SceneInstance.Value.Scene);
			}
		}

		public async UniTask UnloadScene(string sceneName, CancellationToken token, bool forceCleanAssets = false)
		{
			if (SoftwareReset.IsExecuting)
			{
				return;
			}
			Dictionary<string, SceneLoader> sceneLoaders = _sceneLoaders;
			if (sceneLoaders != null && sceneLoaders.TryGetValue(sceneName, out var value))
			{
				if (SingletonBehaviour<ResourceManager>.ExistsInstance())
				{
					await SingletonBehaviour<ResourceManager>.Instance.UnloadSceneAsync(value.ResourceEntity, token, forceCleanAssets);
				}
				_sceneLoaders.Remove(sceneName);
			}
		}
	}
}
