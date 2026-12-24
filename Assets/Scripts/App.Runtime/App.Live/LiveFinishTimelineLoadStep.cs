using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using LiveLogger;
using UnityEngine;
using UnityEngine.Timeline;

namespace App.Live
{
	public class LiveFinishTimelineLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _handle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			if (TryGetAssetKey(param, out var assetKey))
			{
				addresses.Add(assetKey);
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			bool flag = TryGetAssetKey(param, out var assetKey);
			container.LiveFinishTimelineAssetKey = assetKey;
			_handle?.Dispose();
			_handle = null;
			if (!flag)
			{
				onTaskCompleted();
				return;
			}
			_handle = await ResourceManager.LoadAsync<TimelineAsset>(assetKey, ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			if (_handle.IsAvailable)
			{
				UnityEngine.Object loadedAsset = _handle.GetLoadedAsset();
				TimelineAsset timelineAsset = ((loadedAsset is null || !(loadedAsset is TimelineAsset)) ? null : (loadedAsset as TimelineAsset));
				if (timelineAsset == null)
				{
					LiveLog.LogError("終了演出 Timeline の型が不正です: " + assetKey, LiveCategory.Other, throwException: false);
					_handle.Dispose();
					_handle = null;
				}
				container.LiveFinishTimelineAsset = timelineAsset;
				onTaskCompleted();
			}
			else
			{
				LiveLog.LogError("終了演出 Timeline を読み込めません（DL 失敗・型不一致）: " + assetKey, LiveCategory.Other, throwException: false);
				_handle.Dispose();
				_handle = null;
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

		private static bool TryGetAssetKey(ILiveResourceLoadParameter param, out string assetKey)
		{
			assetKey = LiveResourceBandResolver.Resolve(param).LiveFinishTimelineAssetKey;
			return SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(assetKey);
		}
	}
}
