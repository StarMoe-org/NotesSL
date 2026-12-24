using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using SiriusAsset.Live;
using UnityEngine;

namespace App.Live
{
	public class LaneEffectLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _laneEffectAssetSettingsHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			addresses.Add(GetAssetPath());
		}

		private static string GetAssetPath()
		{
			return LiveAddressablePath.GetLiveLaneEffectSkinAssetPath("effect001");
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle<LiveLaneEffectAssetSettings> resourceHandle = await ResourceManager.LoadAsync<LiveLaneEffectAssetSettings>(GetAssetPath(), ct);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_laneEffectAssetSettingsHandle = resourceHandle;
			UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
			if (loadedAsset is not null && loadedAsset is LiveLaneEffectAssetSettings)
			{
				container.LiveLaneEffectAssetSettings = loadedAsset as LiveLaneEffectAssetSettings;
			}
			onTaskCompleted();
		}

		public void Unload()
		{
			ResourceHandle laneEffectAssetSettingsHandle = _laneEffectAssetSettingsHandle;
			if (laneEffectAssetSettingsHandle != null)
			{
				laneEffectAssetSettingsHandle.Dispose();
				_laneEffectAssetSettingsHandle = null;
			}
		}
	}
}
