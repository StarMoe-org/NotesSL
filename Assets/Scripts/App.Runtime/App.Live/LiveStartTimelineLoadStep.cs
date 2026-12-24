using System;
using System.Collections.Generic;
using System.Threading;
using App.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine;

namespace App.Live
{
	public class LiveStartTimelineLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _handle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			string assetKey = GetAssetKey(param);
			if (assetKey != null)
			{
				addresses.Add(assetKey);
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string assetKey = GetAssetKey(param);
			_handle?.Dispose();
			_handle = null;
			if (assetKey == null)
			{
				onTaskCompleted();
				return;
			}
			_handle = await ResourceManager.LoadAsync<GameObject>(assetKey, ct);
			if (!ct.IsCancellationRequested)
			{
				GameObject loadedGameObject = _handle.GetLoadedGameObject();
				loadedGameObject.SetActiveFast(active: false);
				container.LiveStartTimelineAsset = loadedGameObject;
				onTaskCompleted();
			}
		}

		public void Unload()
		{
			ResourceHandle handle = _handle;
			if (handle != null)
			{
				handle.Dispose();
				_handle = null;
			}
		}

		private static string GetAssetKey(ILiveResourceLoadParameter param)
		{
			MasterBand masterBand = LiveResourceBandResolver.Resolve(param);
			if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(masterBand.LiveStartTimelineAssetKey))
			{
				return masterBand.LiveStartTimelineAssetKey;
			}
			return null;
		}
	}
}
