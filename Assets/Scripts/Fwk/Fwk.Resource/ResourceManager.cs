using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Fwk.Download;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Resource.Cache;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace Fwk.Resource
{
	public sealed class ResourceManager : SingletonBehaviour<ResourceManager>
	{
		private static readonly int MaxCacheCount = 20;

		[SerializeField]
		private ResourceManagerLogic _logic = new ResourceManagerLogic();

		private IResourceCache<ResourceEntity> _resourceCache;

		private readonly List<ResourceEntity> _pendingUnusedEntities = new List<ResourceEntity>();

		private bool _isProcessingLateUpdate;

		public event Action<string> OnLoadRequest;

		public event Action<string> OnUnloadRequest;

		protected override void OnCreateSingleton()
		{
			_logic.OnEntityUnused += OnResourceUnused;
			_logic.OnLoadRequest += HandleLoadRequest;
			_logic.OnUnloadRequest += HandleUnloadRequest;
			Delegate obj = Delegate.Combine(Addressables.WebRequestOverride, new Action<UnityWebRequest>(_logic.WebRequestOverride));
			Action<UnityWebRequest> action;
			if (obj is null)
			{
				action = null;
			}
			else
			{
				action = obj as Action<UnityWebRequest>;
				if (action == null)
				{
					throw new InvalidCastException();
				}
			}
			Addressables.WebRequestOverride = action;
			_resourceCache = new SimpleLruCache<ResourceEntity>(MaxCacheCount);
		}

		protected override void OnDestroySingleton()
		{
			if (SoftwareReset.IsRequestedOrExecuting)
			{
				ForceUnloadAll();
				_logic.UnloadCatalog();
			}
			Delegate obj = Delegate.Remove(Addressables.WebRequestOverride, new Action<UnityWebRequest>(_logic.WebRequestOverride));
			Action<UnityWebRequest> action;
			if (obj is null)
			{
				action = null;
			}
			else
			{
				action = obj as Action<UnityWebRequest>;
				if (action == null)
				{
					throw new InvalidCastException();
				}
			}
			Addressables.WebRequestOverride = action;
			_logic.OnEntityUnused -= OnResourceUnused;
			_logic.OnLoadRequest -= HandleLoadRequest;
			_logic.OnUnloadRequest -= HandleUnloadRequest;
		}

		private void HandleLoadRequest(string address)
		{
			this.OnLoadRequest?.Invoke(address);
		}

		private void HandleUnloadRequest(string address)
		{
			this.OnUnloadRequest?.Invoke(address);
		}

		public void Boot(IAssetConfig assetConfig, ICatalogLoader catalogLoader, ICatalogUpdater catalogUpdater = null, IDownloadErrorHandler errorHandler = null, BundleCacheController bundleCacheController = null)
		{
			_logic.Boot(assetConfig, catalogLoader, catalogUpdater, errorHandler, bundleCacheController);
		}

		public async UniTask SetupAsync(CancellationToken token)
		{
			await _logic.SetupAsync(token);
		}

		public async UniTask LoadCatalogAsync(CancellationToken token)
		{
			await _logic.LoadCatalogAsync(token);
		}

		public bool ExistsAsset(string filePath)
		{
			string resolved;
			if (_logic.IsInitializedCatalog)
			{
				return AddressableConsts.TryResolveAddress(filePath, out resolved);
			}
			return false;
		}

		public static UniTask<ResourceHandle<T>> LoadAsync<T>(string filepath, CancellationToken token) where T : UnityEngine.Object
		{
			return SingletonBehaviour<ResourceManager>.Instance.LoadAsyncInternal<T>(filepath, token);
		}

		public static UniTask<ResourceHandle<GameObject>> LoadGameObjectAsync(string filepath, CancellationToken token, bool autoUnload)
		{
			return SingletonBehaviour<ResourceManager>.Instance.LoadAsyncInternal<GameObject>(filepath, token, null, null, autoUnload);
		}

		private async UniTask<ResourceHandle<T>> LoadAsyncInternal<T>(string filepath, CancellationToken token, Transform parent = null, GameObject unloadBindTarget = null, bool autoUnload = true) where T : UnityEngine.Object
		{
			return (!Application.isPlaying) ? null : (await _logic.LoadAsyncInternal<T>(filepath, _resourceCache, parent, unloadBindTarget, autoUnload, token));
		}

		[Obsolete("Use static ResourceManager.LoadAsync<T> instead.")]
		public async UniTask<ResourceHandle> LoadAsync<T>(string filepath, CancellationToken token, Transform parent = null, GameObject unloadBindTarget = null, bool autoUnload = true) where T : UnityEngine.Object
		{
			return (!Application.isPlaying) ? null : (await _logic.LoadAsync<T>(filepath, _resourceCache, parent, unloadBindTarget, autoUnload, token));
		}

		public void ClearUnusedCache()
		{
			if (Application.isPlaying)
			{
				FlushPendingUnusedEntities();
				_resourceCache.Clear();
			}
		}

		public void ForceUnloadAll()
		{
			if (Application.isPlaying)
			{
				FlushPendingUnusedEntities();
				_logic.UnloadAll();
				_resourceCache.Clear();
			}
		}

		private void FlushPendingUnusedEntities()
		{
			List<ResourceEntity> pendingUnusedEntities = _pendingUnusedEntities;
			if (pendingUnusedEntities.Count == 0)
			{
				return;
			}
			_isProcessingLateUpdate = true;
			for (int num = 0; num < pendingUnusedEntities.Count; num++)
			{
				ResourceEntity resourceEntity = pendingUnusedEntities[num];
				if (!resourceEntity.IsDisposed)
				{
					ProcessUnusedEntity(resourceEntity);
				}
				pendingUnusedEntities = _pendingUnusedEntities;
			}
			pendingUnusedEntities.Clear();
			_isProcessingLateUpdate = false;
		}

		public UniTask<ResourceEntity> LoadSceneAsync(string filepath, CancellationToken token, LoadSceneMode loadSceneMode, Action<float> onProgress = null)
		{
			return _logic.LoadSceneAsync(filepath, token, loadSceneMode, onProgress);
		}

		public async UniTask UnloadSceneAsync(ResourceEntity entity, CancellationToken token, bool forceCleanAssets = false)
		{
			await _logic.UnloadSceneAsync(entity, token, forceCleanAssets);
		}

		private void LateUpdate()
		{
			List<ResourceEntity> pendingUnusedEntities = _pendingUnusedEntities;
			if (pendingUnusedEntities.Count == 0)
			{
				return;
			}
			_isProcessingLateUpdate = true;
			for (int num = 0; num < pendingUnusedEntities.Count; num++)
			{
				ResourceEntity resourceEntity = pendingUnusedEntities[num];
				if (!resourceEntity.IsDisposed)
				{
					ProcessUnusedEntity(resourceEntity);
				}
				pendingUnusedEntities = _pendingUnusedEntities;
			}
			pendingUnusedEntities.Clear();
			_isProcessingLateUpdate = false;
		}

		private void OnResourceUnused(ResourceEntity entity)
		{
			if (_isProcessingLateUpdate)
			{
				ProcessUnusedEntity(entity);
			}
			else
			{
				_pendingUnusedEntities.Add(entity);
			}
		}

		private void ProcessUnusedEntity(ResourceEntity entity)
		{
			if (entity.IsReferenced)
			{
				return;
			}
			if (entity.IsAvailable)
			{
				if (entity.SkipCacheOnUnload)
				{
					entity.Dispose();
				}
				else
				{
					_resourceCache.Push(entity);
				}
			}
			else
			{
				entity.Dispose();
			}
		}
	}
}
