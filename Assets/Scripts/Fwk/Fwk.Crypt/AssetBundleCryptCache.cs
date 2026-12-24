using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Utility;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Fwk.Crypt
{
	public static class AssetBundleCryptCache
	{
		public static bool UsesEncryptedCache(IResourceLocation? location, ResourceManager resourceManager)
		{
			if (location != null)
			{
				IResourceProvider resourceProvider = resourceManager.GetResourceProvider(typeof(IAssetBundleResource), location);
				if (resourceProvider == null)
				{
					return false;
				}
				if (!(resourceProvider is AssetBundleCryptProvider))
				{
					return false;
				}
				AssetBundleCryptProvider assetBundleCryptProvider = resourceProvider as AssetBundleCryptProvider;
				return !AssetBundleCryptProvider.IsBuiltInSharedBundle(location, resourceManager);
			}
			return false;
		}

		public static string GetCacheFilePath(IResourceLocation location)
		{
			return AssetBundleCryptResource.GetCachePathFor(location);
		}
	}
}
