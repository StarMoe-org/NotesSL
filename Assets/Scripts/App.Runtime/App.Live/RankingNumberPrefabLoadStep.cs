using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using UnityEngine;

namespace App.Live
{
	public class RankingNumberPrefabLoadStep : ILiveResourceLoadStep
	{
		private readonly List<ResourceHandle> _handles = new List<ResourceHandle>();

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			if (NeedsLoad(param))
			{
				return LiveAddressablePath.RankingNumberAssetPaths.Count;
			}
			return 0;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			if (!NeedsLoad(param))
			{
				return;
			}
			foreach (string rankingNumberAssetPath in LiveAddressablePath.RankingNumberAssetPaths)
			{
				addresses.Add(rankingNumberAssetPath);
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			if (!NeedsLoad(param))
			{
				return;
			}
			IReadOnlyList<string> rankingNumberAssetPaths = LiveAddressablePath.RankingNumberAssetPaths;
			GameObject[] instances = new GameObject[rankingNumberAssetPaths.Count];
			List<UniTask> list = new List<UniTask>(rankingNumberAssetPaths.Count);
			for (int num = 0; num < rankingNumberAssetPaths.Count; num++)
			{
				int index = num;
				list.Add(LoadAsync(rankingNumberAssetPaths[num], (GameObject instance) =>
				{
					instances[index] = instance;
				}, onTaskCompleted, ct));
			}
			await UniTask.WhenAll(list);
			if (!ct.IsCancellationRequested)
			{
				container.RankingNumberInstances = instances;
			}
		}

		public void Unload()
		{
			foreach (ResourceHandle handle in _handles)
			{
				handle.Dispose();
			}
			_handles.Clear();
		}

		private static bool NeedsLoad(ILiveResourceLoadParameter param)
		{
			return param.LiveMode.IsVersusLive();
		}

		private async UniTask LoadAsync(string address, Action<GameObject> onLoaded, Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle<GameObject> resourceHandle = await ResourceManager.LoadAsync<GameObject>(address, ct);
			if (resourceHandle == null)
			{
				resourceHandle = null;
			}
			else
			{
				_handles.Add(resourceHandle);
			}
			if (ct.IsCancellationRequested)
			{
				return;
			}
			if (resourceHandle != null)
			{
				GameObject loadedGameObject = resourceHandle.GetLoadedGameObject();
				if (loadedGameObject != null)
				{
					loadedGameObject.SetActiveFast(active: false);
					onLoaded(loadedGameObject);
				}
			}
			onTaskCompleted();
		}
	}
}
