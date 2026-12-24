using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine;

namespace App.Live
{
	public class MusicScoreLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _handle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			addresses.Add(LiveAddressablePath.GetMusicScorePath(param.MusicScoreData.MusicScoreTextFileName));
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			string address = LiveAddressablePath.GetMusicScorePath(param.MusicScoreData.MusicScoreTextFileName);
			_handle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<TextAsset>(address, ct, null, null, true);
			if (!ct.IsCancellationRequested)
			{
				UnityEngine.Object loadedAsset = _handle.GetLoadedAsset();
				TextAsset textAsset = ((loadedAsset is null || !(loadedAsset is TextAsset)) ? null : (loadedAsset as TextAsset));
				if (textAsset == null)
				{
					_handle.Dispose();
					_handle = null;
					throw new InvalidOperationException("[MusicScoreLoadStep] 譜面を読み込めません: " + address);
				}
				container.MusicScoreBytes = MusicScoreLoadUtility.LoadMusicScoreBytes(textAsset);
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
	}
}
