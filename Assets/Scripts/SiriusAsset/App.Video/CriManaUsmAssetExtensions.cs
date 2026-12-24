using CriWare.Assets;
using UnityEngine;

namespace App.Video
{
	public static class CriManaUsmAssetExtensions
	{
		public static bool TryGetDisplaySize(this CriManaUsmAsset? usmAsset, out Vector2 displaySize)
		{
			displaySize = Vector2.zero;
			if (usmAsset != null)
			{
				CriManaUsmAsset.ManaMovieInfo movieInfo = usmAsset.MovieInfo;
				if (movieInfo == null)
				{
					return false;
				}
				uint dispWidth = movieInfo.dispWidth;
				uint dispHeight = movieInfo.dispHeight;
				uint width = movieInfo.width;
				uint dispWidth2 = movieInfo.dispWidth;
				if (((dispWidth != 0) ? dispWidth2 : width) == 0)
				{
					return false;
				}
				uint height = movieInfo.height;
				uint dispHeight2 = movieInfo.dispHeight;
				if (((dispHeight != 0) ? dispHeight2 : height) == 0)
				{
					return false;
				}
				displaySize = new Vector2
				{
					x = ((dispWidth != 0) ? dispWidth2 : width),
					y = ((dispHeight != 0) ? dispHeight2 : height)
				};
				return true;
			}
			return false;
		}
	}
}
