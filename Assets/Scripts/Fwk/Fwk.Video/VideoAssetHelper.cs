using System;

namespace Fwk.Video
{
	public static class VideoAssetHelper
	{
		public static string GetAssetAddress(string assetName)
		{
			if (false)
			{
				throw new NullReferenceException();
			}
			return "Cri/Video/{0}".Replace("{0}", assetName);
		}
	}
}
