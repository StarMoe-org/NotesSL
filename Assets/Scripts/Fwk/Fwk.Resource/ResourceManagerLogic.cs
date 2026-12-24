using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2CS;
using Cpp2CS.Layouts;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Download;
using Fwk.GameLoop;
using Fwk.Master;
using Fwk.Resource.Cache;
using Fwk.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using ZLinq;

namespace Fwk.Resource
{
	[Serializable]
	public class ResourceManagerLogic
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CResolveEntityAsync_003Ed__44<T> : IAsyncStateMachine where T : notnull, UnityEngine.Object
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ResourceEntity> _003C_003Et__builder;

			public string filePath;

			public ResourceManagerLogic _003C_003E4__this;

			public IResourceCache<ResourceEntity> cache;

			public CancellationToken token;

			internal ResourceEntity _003Centity_003E5__2;

			internal UniTask<ResourceEntity>.Awaiter _003C_003Eu__1;

			internal UniTask.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				CancellationToken cancellationToken = default;
				ResourceEntity entity = default;
				try
				{
					int num = _003C_003E1__state;
					UniTask<ResourceEntity>.Awaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_020e;
						}
						string address = filePath;
						ResourceManagerLogic resourceManagerLogic = _003C_003E4__this;
						string text = AddressableConsts.ResolveAddressForLoad(address);
						resourceManagerLogic.OnLoadRequest?.Invoke(text);
						awaiter = new UniTask<ResourceEntity>.Awaiter(resourceManagerLogic.GetEntityAsync<T>(text, cache, token));
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						num = -1;
					}
					_003Centity_003E5__2 = awaiter.GetResult();
					_003Centity_003E5__2.IncrementReference();
					if (num == 1)
					{
						goto IL_020e;
					}
					cancellationToken = token;
					entity = _003Centity_003E5__2;
					int num2 = 1;
					IL_0269:
					UniTask.Awaiter awaiter2 = default;
					try
					{
						switch (num2)
						{
						case 1:
						{
							UniTask task = WaitForLoadAsync<T>(entity, cancellationToken);
							if (task.Status != UniTaskStatus.Pending)
							{
								awaiter2 = new UniTask.Awaiter(in task);
								break;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__2 = new UniTask.Awaiter(in task);
							UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						}
						awaiter2.GetResult();
					}
					catch (Exception ex)
					{
						if (ex is object)
						{
							_003Centity_003E5__2.DecrementReference();
							throw;
						}
						throw ex;
					}
					goto end_IL_0006;
					IL_020e:
					UniTask.Awaiter awaiter4 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					_003C_003E1__state = -1;
					awaiter2 = awaiter4;
					num2 = 0;
					goto IL_0269;
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Centity_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				ResourceEntity result = _003Centity_003E5__2;
				_003Centity_003E5__2 = null;
				_003C_003Et__builder.SetResult(result);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnloadSceneAsync_003Ed__58 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ResourceManagerLogic _003C_003E4__this;

			public ResourceEntity entity;

			public CancellationToken token;

			public bool forceCleanAssets;

			internal UniTask<SceneInstance>.Awaiter _003C_003Eu__1;

			internal Awaitable.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					ResourceManagerLogic resourceManagerLogic = _003C_003E4__this;
					Awaitable.Awaiter awaiter;
					UniTask<SceneInstance>.Awaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							goto IL_037f;
						}
						resourceManagerLogic.OnUnloadRequest?.Invoke(entity.FilePath);
						awaiter2 = new UniTask<SceneInstance>.Awaiter(Addressables.UnloadSceneAsync(entity.OperationHandle).ToUniTask(null, PlayerLoopTiming.Update, token));
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
					}
					if (Unsafe.As<UniTask<SceneInstance>, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1<SceneInstance>>(ref Unsafe.As<UniTask<SceneInstance>.Awaiter, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1_Awaiter<SceneInstance>>(ref awaiter2).task).source != null)
					{
						SceneInstance result = Unsafe.As<UniTask<SceneInstance>, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1<SceneInstance>>(ref Unsafe.As<UniTask<SceneInstance>.Awaiter, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1_Awaiter<SceneInstance>>(ref awaiter2).task).source.GetResult(Unsafe.As<UniTask<SceneInstance>, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1<SceneInstance>>(ref Unsafe.As<UniTask<SceneInstance>.Awaiter, Cpp2CS.Layouts.Cysharp_Threading_Tasks_UniTask_1_Awaiter<SceneInstance>>(ref awaiter2).task).token);
					}
					int unloadedSceneCount = resourceManagerLogic._unloadedSceneCount;
					resourceManagerLogic._unloadedSceneCount = unloadedSceneCount + 1;
					if (forceCleanAssets | (unloadedSceneCount + 1 > 2))
					{
						awaiter = Awaitable.FromAsyncOperation(Resources.UnloadUnusedAssets()).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_037f;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitOnCompleted(ref awaiter, ref this);
						return;
					}
					goto end_IL_0006;
					IL_037f:
					awaiter.GetResult();
					resourceManagerLogic._unloadedSceneCount = 0;
					GC.Collect();
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private int _generateHandleId;

		private Dictionary<string, ResourceEntity> _usingResourceEntityMap = new Dictionary<string, ResourceEntity>();

		private int _unloadedSceneCount;

		private IAssetConfig? _assetConfig;

		private ICatalogLoader _catalogLoader = new NullCatalogLoader();

		private ICatalogUpdater _catalogUpdater = new NullCatalogUpdater();

		private IDownloadErrorHandler? _errorHandler;

		private BundleCacheController? _bundleCacheController;

		public bool IsInitializedCatalog { get; private set; }

		public event Action<ResourceEntity> OnEntityUnused;

		public event Action<string>? OnLoadRequest;

		public event Action<string>? OnUnloadRequest;

		public void Boot(IAssetConfig? assetConfig = null, ICatalogLoader? catalogLoader = null, ICatalogUpdater? catalogUpdater = null, IDownloadErrorHandler? errorHandler = null, BundleCacheController? bundleCacheController = null)
		{
			_assetConfig = assetConfig;
			if (catalogLoader != null)
			{
				_catalogLoader = catalogLoader;
			}
			if (catalogUpdater != null)
			{
				_catalogUpdater = catalogUpdater;
			}
			_errorHandler = errorHandler;
			_bundleCacheController = bundleCacheController;
		}

		public void WebRequestOverride(UnityWebRequest request)
		{
			string value = _assetConfig?.AuthHeader;
			if (!string.IsNullOrEmpty(value))
			{
				request.SetRequestHeader("AUTHORIZATION", value);
			}
		}

		public async UniTask SetupAsync(CancellationToken token)
		{
			await Addressables.InitializeAsync().ToUniTask(null, PlayerLoopTiming.Update, token);
		}

		public async UniTask LoadCatalogAsync(CancellationToken token)
		{
			try
			{
				await _catalogLoader.LoadAsync(token);
			}
			catch (Exception ex)
			{
				bool flag = ex is OperationCanceledException;
				if (flag)
				{
				}
				if (flag)
				{
					throw;
				}
				throw new CatalogInitializationFailedException("Content catalog initialize error.\n" + ex.Message, ex);
			}
			IsInitializedCatalog = true;
		}

		public void UnloadCatalog()
		{
			_catalogLoader.Unload();
			IsInitializedCatalog = false;
		}

		[Obsolete("Use LoadAsync instead.")]
		public async UniTask<ResourceHandle> LoadAsync<T>(string filePath, IResourceCache<ResourceEntity>? cache, Transform? parent = null, GameObject? unloadBindTarget = null, bool autoUnload = true, CancellationToken token = default(CancellationToken)) where T : notnull, UnityEngine.Object
		{
			return (await ResolveEntityAsync<T>(filePath, cache, token)).CreateOperationHandle(parent, unloadBindTarget, autoUnload);
		}

		public async UniTask<ResourceHandle<T>> LoadAsyncInternal<T>(string filePath, IResourceCache<ResourceEntity>? cache, Transform? parent = null, GameObject? unloadBindTarget = null, bool autoUnload = true, CancellationToken token = default(CancellationToken)) where T : notnull, UnityEngine.Object
		{
			return (await ResolveEntityAsync<T>(filePath, cache, token)).CreateOperationHandle<T>(parent, unloadBindTarget, autoUnload);
		}

		[AsyncStateMachine(typeof(_003CResolveEntityAsync_003Ed__44<>))]
		private UniTask<ResourceEntity> ResolveEntityAsync<T>(string filePath, IResourceCache<ResourceEntity>? cache, CancellationToken token) where T : notnull, UnityEngine.Object
		{
			_003CResolveEntityAsync_003Ed__44<T> obj = new _003CResolveEntityAsync_003Ed__44<T>
			{
				_003C_003E1__state = -1,
				filePath = filePath,
				_003C_003E4__this = this,
				cache = cache,
				token = token
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<ResourceEntity>)obj._003C_003Et__builder).Task;
		}

		private async UniTask<ResourceEntity?> TryReuseEntityAsync(string resolvedFilepath, IResourceCache<ResourceEntity>? cache, CancellationToken token)
		{
			ResourceEntity result;
			if (TryGetReusableEntity(resolvedFilepath, cache, out ResourceEntity entity))
			{
				try
				{
					if (entity.IsLoading)
					{
						await UniTask.WaitUntil(() => entity.IsAvailable || (uint)entity._status >> 1 << 1 == 2, PlayerLoopTiming.Update, token);
					}
					if (entity.IsAvailable)
					{
						result = entity;
						return result;
					}
				}
				catch (Exception ex)
				{
					if (ex is object)
					{
						throw;
					}
					throw ex;
				}
				ForceDiscardEntity(entity);
			}
			result = null;
			return result;
		}

		private ResourceEntity GetOrCreateEntity<T>(string resolvedFilepath) where T : notnull, UnityEngine.Object
		{
			ResourceEntity resourceEntity;
			if (_usingResourceEntityMap.TryGetValue(resolvedFilepath, out ResourceEntity value) && !value.IsDisposed)
			{
				resourceEntity = value;
			}
			else
			{
				resourceEntity = new ResourceEntity(GenerateHandle(), resolvedFilepath, typeof(T));
				resourceEntity.OnUnused += OnEntityUnusedReceived;
				_usingResourceEntityMap[resolvedFilepath] = resourceEntity;
			}
			return resourceEntity;
		}

		private async UniTask<ResourceEntity> GetEntityAsync<T>(string resolvedFilepath, IResourceCache<ResourceEntity>? cache, CancellationToken token) where T : notnull, UnityEngine.Object
		{
			ResourceEntity resourceEntity = await TryReuseEntityAsync(resolvedFilepath, cache, token);
			if (resourceEntity == null)
			{
				resourceEntity = GetOrCreateEntity<T>(resolvedFilepath);
			}
			return resourceEntity;
		}

		private static async UniTask WaitForLoadAsync<T>(ResourceEntity entity, CancellationToken token) where T : notnull, UnityEngine.Object
		{
			if (!entity.IsAvailable)
			{
				await entity.LoadAsync<T>(token);
			}
		}

		private bool TryGetReusableEntity(string assetPath, IResourceCache<ResourceEntity>? cache, out ResourceEntity entity)
		{
			if (cache != null && cache.TryPop(assetPath, out ResourceEntity resource))
			{
				if (resource.ShouldBeDiscarded)
				{
					ForceDiscardEntity(resource);
				}
				else if (resource.IsAvailable)
				{
					bool flag = _usingResourceEntityMap.TryAdd(assetPath, resource);
					Action<ResourceEntity> value = OnEntityUnusedReceived;
					resource.OnUnused += value;
					entity = resource;
					return true;
				}
			}
			if (_usingResourceEntityMap.TryGetValue(assetPath, out ResourceEntity value2))
			{
				if (value2.ShouldBeDiscarded)
				{
					ForceDiscardEntity(value2);
					entity = null;
					return false;
				}
				if (!value2.IsDisposed)
				{
					entity = value2;
					return true;
				}
				entity = null;
				return false;
			}
			entity = null;
			return false;
		}

		public void Unload(ResourceEntity entity)
		{
			this.OnUnloadRequest?.Invoke(entity.FilePath);
			entity.OnUnused -= OnEntityUnusedReceived;
			bool flag = _usingResourceEntityMap.Remove(entity.FilePath);
			entity.Dispose();
		}

		public void UnloadAll()
		{
			ResourceEntity[] array = _usingResourceEntityMap.Values.AsValueEnumerable().ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					Unload(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				_usingResourceEntityMap.Clear();
				_unloadedSceneCount = 0;
			}
			else
			{
				_usingResourceEntityMap.Clear();
				_unloadedSceneCount = 0;
			}
		}

		public UniTask<ResourceEntity> LoadSceneAsync(string filepath, CancellationToken token, LoadSceneMode loadSceneMode, Action<float>? onProgress = null)
		{
			string text = AddressableConsts.ResolveAddressForLoad(filepath);
			this.OnLoadRequest?.Invoke(text);
			int generateHandleId = _generateHandleId;
			_generateHandleId = ((generateHandleId != int.MaxValue) ? (generateHandleId + 1) : 0);
			ResourceEntity resourceEntity = new ResourceEntity(assetType: typeof(Scene), inId: (generateHandleId != int.MaxValue) ? (generateHandleId + 1) : 0);
			resourceEntity._FilePath = text;
			resourceEntity.OperationHandle = Addressables.LoadSceneAsync(text, loadSceneMode);
			return WaitUntilSceneLoaded(resourceEntity, token, onProgress);
		}

		private static async UniTask<ResourceEntity> WaitUntilSceneLoaded(ResourceEntity entity, CancellationToken token, Action<float>? onProgress)
		{
			ResourceEntity result;
			try
			{
				token.ThrowIfCancellationRequested();
				while (!entity.OperationHandle.IsDone)
				{
					Action<float> action = onProgress;
					if (action != null)
					{
						try
						{
							action(entity.OperationHandle.PercentComplete);
						}
						catch (Exception arg)
						{
							Debug.LogError($"Scene load progress callback failed: {entity.FilePath}\n{arg}");
							onProgress = null;
						}
					}
					await UniTask.Yield(token);
				}
				AsyncOperationStatus status = entity.OperationHandle.Status;
				if (status != AsyncOperationStatus.Succeeded)
				{
					throw new Exception("Scene loading failed: " + entity.FilePath);
				}
				entity.SetAvailable(entity.OperationHandle.Result);
			}
			catch (Exception ex)
			{
				UniTask<ResourceEntity>.Awaiter awaiter;
				while (true)
				{
					Exception ex2 = ex;
					if (ex2 is OperationCanceledException)
					{
						awaiter = UniTask.FromCanceled<ResourceEntity>(token).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							break;
						}
						await awaiter;
						continue;
					}
					throw ex2;
				}
				result = awaiter.GetResult();
				return result;
			}
			result = entity;
			return result;
		}

		[AsyncStateMachine(typeof(_003CUnloadSceneAsync_003Ed__58))]
		public UniTask UnloadSceneAsync(ResourceEntity entity, CancellationToken token, bool forceCleanAssets = false)
		{
			_003CUnloadSceneAsync_003Ed__58 obj = new _003CUnloadSceneAsync_003Ed__58
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				entity = entity,
				token = token,
				forceCleanAssets = forceCleanAssets
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private int GenerateHandle()
		{
			int generateHandleId = _generateHandleId;
			_generateHandleId = ((generateHandleId != int.MaxValue) ? (generateHandleId + 1) : 0);
			return (generateHandleId != int.MaxValue) ? (generateHandleId + 1) : 0;
		}

		private void ForceDiscardEntity(ResourceEntity entity)
		{
			bool flag = _usingResourceEntityMap.Remove(entity.FilePath);
			entity.OnUnused -= OnEntityUnusedReceived;
			entity.Dispose();
		}

		private void OnEntityUnusedReceived(ResourceEntity entity)
		{
			bool flag = _usingResourceEntityMap.Remove(entity.FilePath);
			entity.OnUnused -= OnEntityUnusedReceived;
			this.OnEntityUnused?.Invoke(entity);
		}
	}
}
