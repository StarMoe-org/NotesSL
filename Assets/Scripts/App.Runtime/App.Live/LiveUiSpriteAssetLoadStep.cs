using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class LiveUiSpriteAssetLoadStep : ILiveResourceLoadStep
	{
		private readonly List<ResourceHandle> _handles = new List<ResourceHandle>();

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			bool flag = NeedsRankAsset(param);
			return param.IsGekisouEnabled ? ((flag ? 3 : 2) + 3) : (flag ? 3 : 2);
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("LiveJudgementSpriteAsset"));
			addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("LiveComboSpriteAsset"));
			if (NeedsRankAsset(param))
			{
				addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("LiveRankSpriteAsset"));
			}
			if (param.IsGekisouEnabled)
			{
				addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("GekisouJudgeSpriteAsset"));
				addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("GekisouNumberSpriteAsset"));
				addresses.Add(LiveAddressablePath.GetLiveUiSpriteAssetPath("GekisouRankNumberSpriteAsset"));
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			List<UniTask> list = new List<UniTask>(6);
			list.Add(LoadAsync((LiveJudgementSpriteAsset asset) =>
			{
				container.LiveJudgementSpriteAsset = asset;
			}, onTaskCompleted, ct));
			list.Add(LoadAsync((LiveComboSpriteAsset asset) =>
			{
				container.LiveComboSpriteAsset = asset;
			}, onTaskCompleted, ct));
			if (NeedsRankAsset(param))
			{
				list.Add(LoadAsync((LiveRankSpriteAsset asset) =>
				{
					container.LiveRankSpriteAsset = asset;
				}, onTaskCompleted, ct));
			}
			if (param.IsGekisouEnabled)
			{
				list.Add(LoadAsync((GekisouJudgeSpriteAsset asset) =>
				{
					container.GekisouJudgeSpriteAsset = asset;
				}, onTaskCompleted, ct));
				list.Add(LoadAsync((GekisouNumberSpriteAsset asset) =>
				{
					container.GekisouNumberSpriteAsset = asset;
				}, onTaskCompleted, ct));
				list.Add(LoadAsync((GekisouRankNumberSpriteAsset asset) =>
				{
					container.GekisouRankNumberSpriteAsset = asset;
				}, onTaskCompleted, ct));
			}
			await UniTask.WhenAll(list);
		}

		public void Unload()
		{
			foreach (ResourceHandle handle in _handles)
			{
				handle.Dispose();
			}
			_handles.Clear();
		}

		private static bool NeedsRankAsset(ILiveResourceLoadParameter param)
		{
			return param.LiveMode.IsVersusLive();
		}

		private async UniTask LoadAsync<T>(Action<T> onLoaded, Action onTaskCompleted, CancellationToken ct) where T : UnityEngine.Object
		{
			ResourceHandle<T> resourceHandle = await ResourceManager.LoadAsync<T>(LiveAddressablePath.GetLiveUiSpriteAssetPath(typeof(T).Name), ct);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			if (resourceHandle != null)
			{
				_handles.Add(resourceHandle);
				T asset = resourceHandle.GetAsset();
				if (asset != null)
				{
					onLoaded(asset);
				}
			}
			onTaskCompleted();
		}
	}
}
