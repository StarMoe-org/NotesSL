using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using App.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class NoteSkinLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _noteSkinAssetHandle;

		private ResourceHandle _noteEffectAssetSettingsHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 2;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			addresses.Add(LiveAddressablePath.GetLiveNoteSkinAssetPath(SingletonBase<MasterLoader>.Instance.GetLiveNoteSkin(param.NoteSkinId).AssetName));
			string assetName = SingletonBase<MasterLoader>.Instance.GetLiveNoteEffectSkin(param.NoteEffectSkinId).AssetName;
			if (param.CurrentQuality == LiveQuality.Low)
			{
				string lightQualityAddress = GetLightQualityAddress(assetName);
				if (!SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(lightQualityAddress))
				{
					addresses.Add(LiveAddressablePath.GetLiveNoteEffectSkinAssetPath(assetName));
				}
				else
				{
					addresses.Add(lightQualityAddress);
				}
			}
			else
			{
				addresses.Add(LiveAddressablePath.GetLiveNoteEffectSkinAssetPath(assetName));
			}
		}

		private static string GetLightQualityAddress(string baseAssetName)
		{
			return LiveAddressablePath.GetLiveNoteEffectSkinAssetPath(baseAssetName + "Light");
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			UniTask[] array = new UniTask[2]
			{
				LoadNoteSkinAsset(param.NoteSkinId, container, onTaskCompleted, ct),
				default
			};
			UniTask uniTask = LoadNoteEffectSkinAssetSettings(param.NoteEffectSkinId, param.CurrentQuality, container, onTaskCompleted, ct);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = uniTask;
			await UniTask.WhenAll(array);
		}

		private async UniTask LoadNoteSkinAsset(long noteSkinId, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle<LiveNoteSkinAsset> resourceHandle = await ResourceManager.LoadAsync<LiveNoteSkinAsset>(LiveAddressablePath.GetLiveNoteSkinAssetPath(SingletonBase<MasterLoader>.Instance.GetLiveNoteSkin(noteSkinId).AssetName), ct);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_noteSkinAssetHandle = resourceHandle;
			UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
			if (loadedAsset is not null && loadedAsset is LiveNoteSkinAsset)
			{
				container.LiveNoteSkinAsset = loadedAsset as LiveNoteSkinAsset;
			}
			onTaskCompleted();
		}

		private async UniTask LoadNoteEffectSkinAssetSettings(long noteEffectSkinId, LiveQuality currentQuality, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			(ResourceHandle, LiveNoteEffectAssetSettings) tuple = await LoadNoteEffectSkinAssetSettingsAsync(noteEffectSkinId, currentQuality, ct);
			ResourceHandle item = tuple.Item1;
			LiveNoteEffectAssetSettings item2 = tuple.Item2;
			ResourceHandle noteEffectAssetSettingsHandle = item;
			if (!ct.IsCancellationRequested)
			{
				_noteEffectAssetSettingsHandle = noteEffectAssetSettingsHandle;
				if (item2 != null)
				{
					container.LiveNoteEffectAssetSettings = item2;
				}
				onTaskCompleted();
			}
		}

		public static async UniTask<(ResourceHandle Handle, LiveNoteEffectAssetSettings Settings)> LoadNoteEffectSkinAssetSettingsAsync(long noteEffectSkinId, LiveQuality currentQuality, CancellationToken ct)
		{
			string baseAssetName = SingletonBase<MasterLoader>.Instance.GetLiveNoteEffectSkin(noteEffectSkinId).AssetName;
			(ResourceHandle, LiveNoteEffectAssetSettings) result;
			if (currentQuality == LiveQuality.Low)
			{
				ResourceHandle<LiveNoteEffectAssetSettings> resourceHandle = await ResourceManager.LoadAsync<LiveNoteEffectAssetSettings>(GetLightQualityAddress(baseAssetName), ct);
				if (ct.IsCancellationRequested)
				{
					if (resourceHandle == null)
					{
						result = default;
						return result;
					}
					resourceHandle.Dispose();
					result = default;
				}
				else
				{
					UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
					if (loadedAsset is null || !(loadedAsset is LiveNoteEffectAssetSettings))
					{
						resourceHandle.Dispose();
						goto IL_0291;
					}
					result = (resourceHandle, loadedAsset as LiveNoteEffectAssetSettings);
				}
				return result;
			}
			IL_0291:
			ResourceHandle<LiveNoteEffectAssetSettings> resourceHandle2 = await ResourceManager.LoadAsync<LiveNoteEffectAssetSettings>(LiveAddressablePath.GetLiveNoteEffectSkinAssetPath(baseAssetName), ct);
			if (ct.IsCancellationRequested)
			{
				if (resourceHandle2 == null)
				{
					result = default;
					return result;
				}
				resourceHandle2.Dispose();
				result = default;
			}
			else
			{
				UnityEngine.Object loadedAsset2 = resourceHandle2.GetLoadedAsset();
				result = ((loadedAsset2 is null || !(loadedAsset2 is LiveNoteEffectAssetSettings)) ? (resourceHandle2, null) : (resourceHandle2, loadedAsset2 as LiveNoteEffectAssetSettings));
			}
			return result;
		}

		public void Unload()
		{
			ResourceHandle noteSkinAssetHandle = _noteSkinAssetHandle;
			if (noteSkinAssetHandle != null)
			{
				noteSkinAssetHandle.Dispose();
				_noteSkinAssetHandle = null;
			}
			ResourceHandle noteEffectAssetSettingsHandle = _noteEffectAssetSettingsHandle;
			if (noteEffectAssetSettingsHandle != null)
			{
				noteEffectAssetSettingsHandle.Dispose();
				_noteEffectAssetSettingsHandle = null;
			}
		}
	}
}
