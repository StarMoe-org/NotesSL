using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace CriWare.Assets
{
	public class CriDummyAssetBundleResource : IAssetBundleResource
	{
		private uint bind;

		internal CriDummyAssetBundleResource(uint bind)
		{
			this.bind = bind;
		}

		public AssetBundle GetAssetBundle()
		{
			return null;
		}

		public void Release()
		{
			uint num = bind;
			if (num != 0)
			{
				CriFsBinder.Unbind(num);
			}
		}
	}
}
