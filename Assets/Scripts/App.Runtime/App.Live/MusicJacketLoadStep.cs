using System;
using System.Collections.Generic;
using System.Threading;
using App.BlurGenerator;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine;

namespace App.Live
{
	public class MusicJacketLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _handle;

		private IDisposable _disposable;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return ((!string.IsNullOrEmpty(param.MusicJacketAssetAddressPath)) ? 1 : 0) & 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			string musicJacketAssetAddressPath = param.MusicJacketAssetAddressPath;
			if (!string.IsNullOrEmpty(musicJacketAssetAddressPath))
			{
				addresses.Add(musicJacketAssetAddressPath);
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string musicJacketAssetAddressPath = param.MusicJacketAssetAddressPath;
			if (string.IsNullOrEmpty(musicJacketAssetAddressPath))
			{
				return;
			}
			_handle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(musicJacketAssetAddressPath, ct, null, null, autoUnload: false);
			if (!ct.IsCancellationRequested)
			{
				Sprite sprite = (container.MusicJacket = _handle.GetLoadedSprite());
				if (sprite != null)
				{
					container.MusicBlurJacket = ToBlurredSprite(sprite);
				}
				onTaskCompleted();
			}
		}

		private Sprite ToBlurredSprite(Sprite sprite)
		{
			Texture2D blurredTexture = RuntimeBlurGenerator.CreateBlurredTexture(blurShader: Shader.Find("Hidden/SimpleGaussianBlur"), source: sprite.texture, iterations: 2, blurSize: 1f, scale: 0.5f, textureFormat: TextureFormat.RGB565);
			blurredTexture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			Texture2D texture2D = blurredTexture;
			Sprite blurredSprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, blurredTexture.height), new Vector2
			{
				x = 0.5f,
				y = 0.5f
			}, 100f);
			_disposable?.Dispose();
			_disposable = new DisposableAction(() =>
			{
				UnityEngine.Object.Destroy(blurredSprite);
				UnityEngine.Object.Destroy(blurredTexture);
			});
			return blurredSprite;
		}

		public void Unload()
		{
			_handle?.Dispose();
			_handle = null;
			_disposable?.Dispose();
			_disposable = null;
		}
	}
}
