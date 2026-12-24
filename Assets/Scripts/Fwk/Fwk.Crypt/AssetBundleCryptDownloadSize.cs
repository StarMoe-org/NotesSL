using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Fwk.Crypt
{
	public static class AssetBundleCryptDownloadSize
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCollectBundleLocationsAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public string key;

			public CancellationToken cancellationToken;

			public List<IResourceLocation> dest;

			public HashSet<string> seen;

			internal AsyncOperationHandle<IList<IResourceLocation>> _003Chandle_003E5__2;

			internal UniTask<IList<IResourceLocation>>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				UniTask<IList<IResourceLocation>>.Awaiter awaiter2 = default;
				bool flag = default;
				try
				{
					int num = _003C_003E1__state;
					AsyncOperationHandle<IList<IResourceLocation>> handle = default;
					CancellationToken cancellationToken = default;
					int num2;
					if (num != 0)
					{
						_003Chandle_003E5__2 = Addressables.LoadResourceLocationsAsync(key, typeof(object));
						if (num != 0)
						{
							handle = _003Chandle_003E5__2;
							cancellationToken = this.cancellationToken;
							num2 = 0;
							goto IL_00c2;
						}
					}
					UniTask<IList<IResourceLocation>>.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter2 = awaiter;
					flag = true;
					num2 = 1;
					IL_00c2:
					bool flag2 = default;
					try
					{
						switch (num2)
						{
						default:
						{
							flag2 = (uint)num >> 31 != 0;
							UniTask<IList<IResourceLocation>> task = handle.ToUniTask(null, PlayerLoopTiming.Update, cancellationToken);
							flag2 = (uint)num >> 31 != 0;
							UniTask<IList<IResourceLocation>>.Awaiter awaiter3 = new UniTask<IList<IResourceLocation>>.Awaiter(in task);
							flag2 = (uint)num >> 31 != 0;
							if (awaiter3.IsCompleted)
							{
								UniTask<IList<IResourceLocation>>.Awaiter awaiter4 = awaiter3;
								flag = (uint)num >> 31 != 0;
								awaiter2 = awaiter4;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter3;
							flag2 = false;
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							flag2 = false;
							return;
						}
						case 1:
							break;
						}
						flag2 = flag;
						IList<IResourceLocation> result = awaiter2.GetResult();
						IEnumerator<IResourceLocation> enumerator;
						Exception ex2;
						int num3;
						if (result != null)
						{
							flag2 = flag;
							if (result.Count != 0)
							{
								flag2 = flag;
								enumerator = result.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										IResourceLocation current = enumerator.Current;
										AddBundleLocation(current, dest, seen);
										if (!current.HasDependencies)
										{
											continue;
										}
										IEnumerator<IResourceLocation> enumerator2 = current.Dependencies.GetEnumerator();
										try
										{
											while (enumerator2.MoveNext())
											{
												AddBundleLocation(enumerator2.Current, dest, seen);
											}
										}
										finally
										{
											if (flag)
											{
												enumerator2?.Dispose();
											}
										}
									}
								}
								catch (Exception ex)
								{
									ex2 = ex;
									num3 = 0;
									goto IL_050d;
								}
								ex2 = null;
								num3 = 14;
								goto IL_050d;
							}
						}
						string text = key;
						flag2 = flag;
						flag2 = flag;
						InvalidKeyException ex3 = new InvalidKeyException((object)text);
						flag2 = flag;
						flag2 = flag;
						flag2 = flag;
						throw ex3;
						IL_050d:
						if (flag && enumerator != null)
						{
							flag2 = flag;
							enumerator.Dispose();
						}
						if (ex2 != null)
						{
							flag2 = flag;
							throw ex2;
						}
						flag2 = ((num3 == 14) ? flag : flag);
					}
					finally
					{
						if (flag2 && _003Chandle_003E5__2.IsValid())
						{
							Addressables.Release(_003Chandle_003E5__2);
						}
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Chandle_003E5__2 = default;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Chandle_003E5__2 = default;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		public static async UniTask<long> GetAsync(string key, CancellationToken cancellationToken)
		{
			List<IResourceLocation> bundleLocations = new List<IResourceLocation>();
			await CollectBundleLocationsAsync(key, bundleLocations, new HashSet<string>(StringComparer.Ordinal), cancellationToken);
			return ComputeTotalSize(bundleLocations);
		}

		[AsyncStateMachine(typeof(_003CCollectBundleLocationsAsync_003Ed__4))]
		private static UniTask CollectBundleLocationsAsync(string key, List<IResourceLocation> dest, HashSet<string> seen, CancellationToken cancellationToken)
		{
			_003CCollectBundleLocationsAsync_003Ed__4 obj = new _003CCollectBundleLocationsAsync_003Ed__4
			{
				_003C_003E1__state = -1,
				key = key,
				cancellationToken = cancellationToken,
				dest = dest,
				seen = seen
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private static void AddBundleLocation(IResourceLocation? location, List<IResourceLocation> dest, HashSet<string> seen)
		{
			if (location != null && !(location.ResourceType != typeof(IAssetBundleResource)) && seen.Add(location.InternalId))
			{
				dest.Add(location);
			}
		}

		private static long ComputeTotalSize(List<IResourceLocation> bundleLocations)
		{
			ResourceManager resourceManager = Addressables.ResourceManager;
			if (bundleLocations.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				long num3;
				while (true)
				{
					num3 = ComputeSize(bundleLocations[num], resourceManager);
					if (num + 1 >= bundleLocations.Count)
					{
						break;
					}
					num++;
					num2 = num3 + num2;
				}
				return num3 + num2;
			}
			return 0L;
		}

		private static long ComputeSize(IResourceLocation location, ResourceManager resourceManager)
		{
			object data = location.Data;
			if (data == null)
			{
				return 0L;
			}
			if (data is AssetBundleRequestOptions)
			{
				AssetBundleRequestOptions assetBundleRequestOptions = data as AssetBundleRequestOptions;
				if (!AssetBundleCryptResource.IsRemotePath(resourceManager.TransformInternalId(location)))
				{
					return 0L;
				}
				if (IsCached(location, resourceManager))
				{
					return 0L;
				}
				return assetBundleRequestOptions.BundleSize;
			}
			return 0L;
		}

		private static bool IsCached(IResourceLocation location, ResourceManager resourceManager)
		{
			if (AssetBundleCryptCache.UsesEncryptedCache(location, resourceManager))
			{
				string cacheFileName = AssetBundleCryptResource.GetCacheFileName(location);
				if (!AssetBundleCryptCacheIndex.Contains(cacheFileName))
				{
					if (File.Exists(AssetBundleCryptCache.GetCacheFilePath(location)))
					{
						AssetBundleCryptCacheIndex.Add(cacheFileName);
						return true;
					}
					return false;
				}
				return true;
			}
			return IsUnityVersionCached(location);
		}

		private static bool IsUnityVersionCached(IResourceLocation location)
		{
			object data = location.Data;
			if (data == null)
			{
				return false;
			}
			if (data is AssetBundleRequestOptions)
			{
				AssetBundleRequestOptions assetBundleRequestOptions = data as AssetBundleRequestOptions;
				Hash128 hash = Hash128.Parse(assetBundleRequestOptions.Hash);
				if (!hash.isValid)
				{
					return false;
				}
				string bundleName = assetBundleRequestOptions.BundleName;
				CachedAssetBundle cachedAssetBundle = default;
#if ENABLE_CACHING
				return Caching.IsVersionCached(new CachedAssetBundle(bundleName, hash));
#else
				return false;
#endif
			}
			return false;
		}
	}
}
