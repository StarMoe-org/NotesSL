using System.IO;
using UnityEngine;

namespace CriWare.Assets
{
	/// <summary>登记随包 CRI 文件的路径。原包由 CriResourceProvider 从 Addressables 目录取得，本地重建的目录里没有这些条目。</summary>
	internal static class CriLocalFiles
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		private static void Register()
		{
			Add("97a0aec5c2395f8ff9bb8371bc18e571", "Cri/embcri/sound/initialvoice_167c165d96003f6e492f3aca8ceb55f9", 66880);
			Add("9aaa33aa38760c72d00aa5ca7dafd4c1", "Cri/embcri/sound/initialbgm_d326750e77b42700960fa10936504558", 3768992);
			Add("a05be6dc928cd3dcd8260c2661c69414", "Cri/embcri/sound/initialvoice_bilibili_8de49ddbf7b531021fcbfce1b1c687ad", 649984);
			Add("cbcc2537ad516f406e9f97234f79ce8b", "Cri/embcri/sound/initialse_7a6fbb6b4cd09d6972a75fcb025fe689", 331424);
		}

		private static void Add(string bundleName, string relativePath, long size)
		{
			string path = Application.streamingAssetsPath + "/" + relativePath;
			// 安卓上这些文件在 APK 里，File 看不到；CRI 用自己的方式按相对路径去读（见 CriAddressableAssetImpl.CachePath）
			if (path.Contains("://") || File.Exists(path))
			{
				CriAddressables.AddCachePath(bundleName, path, size);
			}
		}
	}
}
