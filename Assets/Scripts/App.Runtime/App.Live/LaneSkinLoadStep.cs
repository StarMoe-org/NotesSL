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
	public class LaneSkinLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _laneBGSpriteHandle;

		private ResourceHandle _laneTapAreaSpriteHandle;

		private ResourceHandle _outSideLineTextureHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 3;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			string text = ResolveAssetName(param);
			if (text != null)
			{
				addresses.Add(LiveAddressablePath.GetLaneBGAssetPath(text));
				addresses.Add(LiveAddressablePath.GetLaneTapAreaAssetPath(text));
				addresses.Add(LiveAddressablePath.GetOutSideLineTextureAssetPath(text));
			}
		}

		private static string ResolveAssetName(ILiveResourceLoadParameter param)
		{
			long id = SingletonBase<MasterLoader>.Instance.ResolveLiveLaneSkinIdOrFirst(param.LiveSkinId);
			return SingletonBase<MasterLoader>.Instance.GetLiveLaneSkin(id)?.AssetName;
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string text = ResolveAssetName(param);
			if (text != null)
			{
				UniTask[] array = new UniTask[3]
				{
					LoadLaneBGSprite(text, container, onTaskCompleted, ct),
					default,
					default
				};
				UniTask uniTask = LoadTapAreaSprite(text, container, onTaskCompleted, ct);
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = uniTask;
				array[2] = LoadOutSideLineTexture(text, container, onTaskCompleted, ct);
				await UniTask.WhenAll(array);
			}
			else
			{
				for (int num = 0; num < GetTaskCount(param); num++)
				{
					onTaskCompleted();
				}
			}
		}

		private async UniTask LoadLaneBGSprite(string assetName, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string laneBGAssetPath = LiveAddressablePath.GetLaneBGAssetPath(assetName);
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(laneBGAssetPath, ct, null, null, autoUnload: false);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_laneBGSpriteHandle = resourceHandle;
			container.LiveLaneBGSprite = resourceHandle.GetLoadedSprite();
			onTaskCompleted();
		}

		private async UniTask LoadTapAreaSprite(string assetName, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string laneTapAreaAssetPath = LiveAddressablePath.GetLaneTapAreaAssetPath(assetName);
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(laneTapAreaAssetPath, ct, null, null, autoUnload: false);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_laneTapAreaSpriteHandle = resourceHandle;
			container.LiveTapAreaSprite = resourceHandle.GetLoadedSprite();
			onTaskCompleted();
		}

		private async UniTask LoadOutSideLineTexture(string assetName, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string outSideLineTextureAssetPath = LiveAddressablePath.GetOutSideLineTextureAssetPath(assetName);
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Texture>(outSideLineTextureAssetPath, ct, null, null, autoUnload: false);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_outSideLineTextureHandle = resourceHandle;
			UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
			container.OutSideLineTexture = ((loadedAsset is null || !(loadedAsset is Texture)) ? null : (loadedAsset as Texture));
			onTaskCompleted();
		}

		public void Unload()
		{
			ResourceHandle laneBGSpriteHandle = _laneBGSpriteHandle;
			if (laneBGSpriteHandle != null)
			{
				laneBGSpriteHandle.Dispose();
				_laneBGSpriteHandle = null;
			}
			ResourceHandle laneTapAreaSpriteHandle = _laneTapAreaSpriteHandle;
			if (laneTapAreaSpriteHandle != null)
			{
				laneTapAreaSpriteHandle.Dispose();
				_laneTapAreaSpriteHandle = null;
			}
			ResourceHandle outSideLineTextureHandle = _outSideLineTextureHandle;
			if (outSideLineTextureHandle != null)
			{
				outSideLineTextureHandle.Dispose();
				_outSideLineTextureHandle = null;
			}
		}
	}
}
