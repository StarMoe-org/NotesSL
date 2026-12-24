using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.Util;

namespace CriWare.Assets
{
	public static class CriAddressables
	{
		private static CriFsBinder _cpkBinder = null;

		internal static CriFsBinder CpkBinder
		{
			get
			{
				CriFsBinder criFsBinder = _cpkBinder;
				if (criFsBinder == null)
				{
					criFsBinder = (_cpkBinder = new CriFsBinder());
				}
				return criFsBinder;
			}
		}

		private static Dictionary<string, string> _filename2Path { get; } = new Dictionary<string, string>();

		private static Dictionary<string, long> _filename2Size { get; } = new Dictionary<string, long>();

		private static HashSet<string> _cpkFiles { get; } = new HashSet<string>();

		internal static void AddCachePath(string fileName, string path, long size)
		{
			_filename2Path[fileName] = path;
			_filename2Size[fileName] = size;
		}

		internal static void AddCpkFile(string fileName)
		{
			_cpkFiles.Add(fileName);
		}

		internal static string Filename2CachePath(string fileName)
		{
			if (_filename2Path.ContainsKey(fileName))
			{
				return _filename2Path[fileName];
			}
			return null;
		}

		internal static CriFsBinder Filename2Binder(string fileName)
		{
			if (_cpkFiles.Contains(fileName))
			{
				return CpkBinder;
			}
			return null;
		}

		internal static (string remote, string local) ResourceLocation2Path(IResourceLocation location)
		{
			string text = Addressables.ResourceManager.TransformInternalId(location);
			object data = location.Data;
			AssetBundleRequestOptions assetBundleRequestOptions = ((data == null) ? null : (data as AssetBundleRequestOptions));
			string item;
			(string, string) tuple;
			if (Application.platform != RuntimePlatform.Android || !text.StartsWith("jar:") || assetBundleRequestOptions.UseUnityWebRequestForLocalBundles)
			{
				if (!ResourceManagerConfig.ShouldPathUseWebRequest(text))
				{
					if (!assetBundleRequestOptions.UseUnityWebRequestForLocalBundles)
					{
						item = text;
						tuple = default;
						return (remote: text, local: item);
					}
					text = "file:///" + Path.GetFullPath(text);
				}
#if ENABLE_CACHING
				string path = Caching.currentCacheForWriting.path;
#else
				string path = Application.temporaryCachePath;
#endif
				if (!Directory.Exists(path))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(path);
				}
				AssetBundleRequestOptions assetBundleRequestOptions2 = location.Data as AssetBundleRequestOptions;
				item = Path.Combine(path, assetBundleRequestOptions2.BundleName, assetBundleRequestOptions2.Hash, Path.GetFileName(location.InternalId));
			}
			else
			{
				item = text;
			}
			tuple = default;
			return (remote: text, local: item);
		}
	}
}
