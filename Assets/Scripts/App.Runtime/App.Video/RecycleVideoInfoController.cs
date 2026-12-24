using System.Collections.Generic;
using CriWare.Assets;
using Fwk.Video;
using UnityEngine;

namespace App.Video
{
	public class RecycleVideoInfoController
	{
		private readonly VideoInfo _videoInfo;

		private readonly List<CriManaUsmAsset> _usmAssetList;

		public bool IsPlayingAssetRendered => _videoInfo.IsOverrideAssetRendered;

		public RecycleVideoInfoController(VideoInfo videoInfo, params CriManaUsmAsset[] assets)
		{
			_videoInfo = videoInfo;
			_usmAssetList = new List<CriManaUsmAsset>(assets);
		}

		public void Play(int index)
		{
			CriManaUsmAsset asset = _usmAssetList[index];
			_videoInfo.OverrideAsset(asset);
		}

		public Material GetMaterial()
		{
			return _videoInfo.Material;
		}
	}
}
