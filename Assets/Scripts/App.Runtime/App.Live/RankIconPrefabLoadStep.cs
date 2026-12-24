using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using LiveLogger;
using UnityEngine;

namespace App.Live
{
	public class RankIconPrefabLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _handle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return NeedsLoad(param) ? 1 : 0;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			if (NeedsLoad(param))
			{
				addresses.Add("Effect/Live/RankIcon/RankIconView");
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			if (!NeedsLoad(param))
			{
				return;
			}
			string address = "Effect/Live/RankIcon/RankIconView";
			ResourceHandle<GameObject> resourceHandle = await ResourceManager.LoadAsync<GameObject>(address, ct);
			if (resourceHandle == null)
			{
				resourceHandle = null;
			}
			else
			{
				_handle = resourceHandle;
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
					container.RankIconInstance = loadedGameObject;
				}
				else
				{
					LiveLog.LogError("[RankIconPrefabLoadStep] Failed to load: " + address, LiveCategory.View, throwException: false);
				}
			}
			onTaskCompleted();
		}

		public void Unload()
		{
			_handle?.Dispose();
			_handle = null;
		}

		private static bool NeedsLoad(ILiveResourceLoadParameter param)
		{
			LiveMode liveMode = param.LiveMode;
			return ((int)(liveMode & LiveMode.BattleLive) | (int)((uint)liveMode >> 2 << 2)) == 0;
		}
	}
}
