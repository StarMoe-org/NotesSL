using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using UnityEngine;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Fwk.Crypt
{
	[DisplayName("Encrypted AssetBundle Provider")]
	public class AssetBundleCryptProvider : AssetBundleProvider
	{
		private sealed class SharedResource
		{
			public AssetBundleCryptResource Resource { get; }

			public int RefCount { get; set; }

			public bool Unloading { get; set; }

			public bool DownloadOnly { get; }

			public SharedResource(AssetBundleCryptResource resource, bool downloadOnly)
			{
				Resource = resource;
				DownloadOnly = downloadOnly;
				Unloading = false;
				RefCount = 1;
			}
		}

		private static readonly Dictionary<string, SharedResource> _shared = new Dictionary<string, SharedResource>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetSharedOnPlayStart()
		{
			_shared.Clear();
		}

		public override void Provide(ProvideHandle providerInterface)
		{
			_003C_003Ec__DisplayClass4_0 obj = new _003C_003Ec__DisplayClass4_0();
			obj._003C_003E4__this = this;
			obj.providerInterface = providerInterface;
			IResourceLocation location = obj.providerInterface.Location;
			if (IsBuiltInSharedBundle(obj.providerInterface))
			{
				base.Provide(obj.providerInterface);
				return;
			}
			bool flag = IsDownloadOnlyLocation(location);
			string bundlePathKey = GetBundlePathKey(obj.providerInterface.Location);
			if (bundlePathKey != null)
			{
				if (_shared.TryGetValue(bundlePathKey, out SharedResource value))
				{
					_003C_003Ec__DisplayClass4_1 obj2 = new _003C_003Ec__DisplayClass4_1();
					obj2.CS_0024_003C_003E8__locals1 = obj;
					if (value.Unloading)
					{
						value.Resource.OnUnloaded(obj2.CS_0024_003C_003E8__locals1._003CProvide_003Eb__0);
						return;
					}
					AssetBundleCryptResource assetBundleCryptResource;
					Action<bool> callback;
					if (flag)
					{
						assetBundleCryptResource = value.Resource;
						callback = obj2.CS_0024_003C_003E8__locals1._003CProvide_003Eb__1;
					}
					else if (value.DownloadOnly)
					{
						assetBundleCryptResource = value.Resource;
						callback = obj2.CS_0024_003C_003E8__locals1._003CProvide_003Eb__2;
					}
					else
					{
						int refCount = value.RefCount;
						obj2.sharedResource = value.Resource;
						value.RefCount = refCount + 1;
						assetBundleCryptResource = obj2.sharedResource;
						callback = obj2._003CProvide_003Eb__3;
					}
					assetBundleCryptResource.OnLoadFinished(callback);
				}
				else
				{
					StartNewShared(obj.providerInterface, bundlePathKey, flag);
				}
			}
			else
			{
				new AssetBundleCryptResource().Start(obj.providerInterface, flag);
			}
		}

		private static bool IsDownloadOnlyLocation(IResourceLocation? location)
		{
			if (location != null)
			{
				return string.Equals(location.GetType().Name, "DownloadOnlyLocation", StringComparison.Ordinal);
			}
			return false;
		}

		public override Type GetDefaultType(IResourceLocation location)
		{
			return typeof(IAssetBundleResource);
		}

		public override void Release(IResourceLocation? location, object? asset)
		{
			if (location != null)
			{
				if (asset == null)
				{
					return;
				}
				if (!(asset is AssetBundleCryptResource))
				{
					base.Release(location, asset);
					return;
				}
				AssetBundleCryptResource assetBundleCryptResource = asset as AssetBundleCryptResource;
				string path = GetBundlePathKey(location);
				if (path != null)
				{
					if (!_shared.TryGetValue(path, out SharedResource shared))
					{
						assetBundleCryptResource.Unload();
						return;
					}
					SharedResource sharedResource = shared;
					if (sharedResource.Resource != assetBundleCryptResource)
					{
						assetBundleCryptResource.Unload();
						return;
					}
					int refCount = sharedResource.RefCount;
					sharedResource.RefCount = refCount + -1;
					if (refCount + -1 > 0)
					{
						return;
					}
					sharedResource.Unloading = true;
					assetBundleCryptResource.OnUnloaded(() =>
					{
						if (_shared.TryGetValue(path, out SharedResource value))
						{
							SharedResource sharedResource2 = shared;
							if (value == sharedResource2)
							{
								bool flag = _shared.Remove(path);
							}
						}
					});
				}
				assetBundleCryptResource.Unload();
				return;
			}
			throw new ArgumentNullException("location");
		}

		private static void StartNewShared(ProvideHandle providerInterface, string path, bool downloadOnly)
		{
			AssetBundleCryptResource assetBundleCryptResource = new AssetBundleCryptResource();
			SharedResource shared = new SharedResource(assetBundleCryptResource, downloadOnly);
			_shared[path] = shared;
			assetBundleCryptResource.OnLoadFinished((bool success) =>
			{
				if ((downloadOnly | !success) && _shared.TryGetValue(path, out SharedResource value))
				{
					SharedResource sharedResource = shared;
					if (value == sharedResource)
					{
						bool flag = _shared.Remove(path);
					}
				}
			});
			assetBundleCryptResource.Start(providerInterface, downloadOnly);
		}

		private static string? GetBundlePathKey(IResourceLocation? location)
		{
			return location?.InternalId;
		}

		private static bool IsBuiltInSharedBundle(ProvideHandle providerInterface)
		{
			ProvideHandle provideHandle = providerInterface;
			return IsBuiltInSharedBundle(provideHandle.Location, provideHandle.ResourceManager);
		}

		internal static bool IsBuiltInSharedBundle(IResourceLocation? location, ResourceManager resourceManager)
		{
			if (location != null)
			{
				string text = resourceManager.TransformInternalId(location);
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				return IsBuiltInSharedBundleFileName(Path.GetFileName(text).ToLowerInvariant());
			}
			return false;
		}

		internal static bool IsBuiltInSharedBundleFileName(string fileNameLower)
		{
			if (string.IsNullOrEmpty(fileNameLower))
			{
				return false;
			}
			if (!fileNameLower.Contains("_monoscripts_"))
			{
				if (fileNameLower.EndsWith("_monoscripts.bundle", StringComparison.Ordinal))
				{
					return true;
				}
				if (fileNameLower.Contains("_unitybuiltinassets_"))
				{
					return true;
				}
				return fileNameLower.EndsWith("_unitybuiltinassets.bundle", StringComparison.Ordinal);
			}
			return true;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_0
		{
			public AssetBundleCryptProvider _003C_003E4__this;

			public ProvideHandle providerInterface;

			internal void _003CProvide_003Eb__0()
			{
				_003C_003E4__this.Provide(providerInterface);
			}

			internal void _003CProvide_003Eb__1(bool success)
			{
				Exception exception = ((!success) ? new Exception("Encrypted bundle download failed.") : null);
				providerInterface.Complete<AssetBundleCryptResource>(null, success, exception);
			}

			internal void _003CProvide_003Eb__2(bool _)
			{
				_003C_003E4__this.Provide(providerInterface);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_1
		{
			public AssetBundleCryptResource sharedResource;

			public _003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals1;

			internal void _003CProvide_003Eb__3(bool success)
			{
				_003C_003Ec__DisplayClass4_0 obj = CS_0024_003C_003E8__locals1;
				AssetBundleCryptResource result = sharedResource;
				Exception exception = ((!success) ? new Exception("AssetBundle.LoadFromStreamAsync returned null.") : null);
				obj.providerInterface.Complete(result, success, exception);
			}
		}
	}
}
