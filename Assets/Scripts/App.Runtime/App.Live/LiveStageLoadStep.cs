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
	public class LiveStageLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _stageHandle;

		private ResourceHandle _stageBlinkLightHandle;

		private ResourceHandle _logoHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return (((uint)param.ScreenMode < 2u) ? 1 : 0) & 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			MasterBand masterBand = LiveResourceBandResolver.Resolve(param);
			addresses.Add((!SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(masterBand.LiveStageAssetKey)) ? MasterBand.DefaultLiveStageAssetKey : masterBand.LiveStageAssetKey);
			addresses.Add("Live/Prefabs/LiveBackground/StageBlinkLight");
			string logoSpriteAddressableKey = masterBand.LogoSpriteAddressableKey;
			if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(logoSpriteAddressableKey))
			{
				addresses.Add(logoSpriteAddressableKey);
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			if ((uint)param.ScreenMode >= 2u)
			{
				return;
			}
			MasterBand band = LiveResourceBandResolver.Resolve(param);
			string filepath = ((!SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(band.LiveStageAssetKey)) ? MasterBand.DefaultLiveStageAssetKey : band.LiveStageAssetKey);
			_stageHandle?.Dispose();
			_stageHandle = await ResourceManager.LoadAsync<GameObject>(filepath, ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			GameObject loadedGameObject = _stageHandle.GetLoadedGameObject();
			loadedGameObject.SetActiveFast(active: false);
			container.LiveStage = loadedGameObject;
			_stageBlinkLightHandle?.Dispose();
			_stageBlinkLightHandle = await ResourceManager.LoadAsync<GameObject>("Live/Prefabs/LiveBackground/StageBlinkLight", ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			GameObject loadedGameObject2 = _stageBlinkLightHandle.GetLoadedGameObject();
			loadedGameObject2.SetActiveFast(active: false);
			container.StageBlinkLight = loadedGameObject2;
			if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(band.LogoSpriteAddressableKey))
			{
				_logoHandle?.Dispose();
				_logoHandle = await ResourceManager.LoadAsync<Sprite>(band.LogoSpriteAddressableKey, ct);
				if (ct.IsCancellationRequested)
				{
					return;
				}
				container.LogoSprite = _logoHandle.GetLoadedSprite();
			}
			onTaskCompleted();
		}

		public void Unload()
		{
			ResourceHandle stageHandle = _stageHandle;
			if (stageHandle != null)
			{
				stageHandle.Dispose();
				_stageHandle = null;
			}
			ResourceHandle stageBlinkLightHandle = _stageBlinkLightHandle;
			if (stageBlinkLightHandle != null)
			{
				stageBlinkLightHandle.Dispose();
				_stageBlinkLightHandle = null;
			}
			ResourceHandle logoHandle = _logoHandle;
			if (logoHandle != null)
			{
				logoHandle.Dispose();
				_logoHandle = null;
			}
		}
	}
}
