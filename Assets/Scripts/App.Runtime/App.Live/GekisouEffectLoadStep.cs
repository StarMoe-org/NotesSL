using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using UnityEngine;

namespace App.Live
{
	public class GekisouEffectLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _gekisouEffectHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return NeedsLoad(param) ? 1 : 0;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			if (NeedsLoad(param))
			{
				addresses.Add(GetAssetPath(param.GekisouEffectMode));
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			if (NeedsLoad(param))
			{
				_gekisouEffectHandle?.Dispose();
				_gekisouEffectHandle = await ResourceManager.LoadAsync<GameObject>(GetAssetPath(param.GekisouEffectMode), ct);
				if (!ct.IsCancellationRequested)
				{
					GameObject loadedGameObject = _gekisouEffectHandle.GetLoadedGameObject();
					loadedGameObject.SetActive(value: false);
					container.GekisouEffectInstance = loadedGameObject;
					onTaskCompleted();
				}
			}
		}

		public void Unload()
		{
			ResourceHandle gekisouEffectHandle = _gekisouEffectHandle;
			if (gekisouEffectHandle != null)
			{
				gekisouEffectHandle.Dispose();
				_gekisouEffectHandle = null;
			}
		}

		private static bool NeedsLoad(ILiveResourceLoadParameter param)
		{
			if (param.IsGekisouEnabled)
			{
				return param.GekisouEffectMode != GekisouEffectMode.Off;
			}
			return false;
		}

		private static string GetAssetPath(GekisouEffectMode effectMode)
		{
			if (effectMode == GekisouEffectMode.Light)
			{
				return "Effect/Live/Gekisou/gekisou_start_light";
			}
			return "Effect/Live/Gekisou/gekisou_start";
		}
	}
}
