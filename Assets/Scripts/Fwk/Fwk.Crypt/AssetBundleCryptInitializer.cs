using UnityEngine;

namespace Fwk.Crypt
{
	public static class AssetBundleCryptInitializer
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Initialize()
		{
			if (!AssetBundleCryptKey.IsInitialized)
			{
				AssetBundleCryptKey.Initialize(AssetBundleCryptKeySettings.GetKey(), AssetBundleCryptKeySettings.GetNonceSeed());
			}
		}
	}
}
