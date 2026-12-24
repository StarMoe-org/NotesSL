using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.AssetDownload;
using Fwk.Crypt;
using Fwk.Generic;
using Fwk.Resource;

namespace App.Live
{
	public class LiveResourceLoader : IDisposable
	{
		/// <summary>ReNotes：由应用下载这些地址要用的文件，进度报给第一个参数。</summary>
		public static Func<LiveResourceLoader, IReadOnlyList<string>, CancellationToken, UniTask> Downloader;

		private readonly LiveResourceLoadPipeline _pipeline;

		public LiveResourceContainer LoadedLiveResourceContainerCache { get; private set; }

		public float DownloadProgress { get; private set; }

		public bool HasDownloadedInLastRequest { get; private set; }

		public float LoadingProgress => _pipeline.LoadingProgress;

		public LiveResourceLoader()
		{
			_pipeline = LiveResourceLoadPipelineFactory.Create();
		}

		public async UniTask DownloadLiveAssets(ILiveResourceLoadParameter param, CancellationToken ct, IReadOnlyList<string> additionalAddresses = null)
		{
			List<string> addresses = CollectDownloadAddresses(param, additionalAddresses);
			HasDownloadedInLastRequest = false;
			await Downloader(this, addresses, ct);
		}

		private List<string> CollectDownloadAddresses(ILiveResourceLoadParameter param, IReadOnlyList<string> additionalAddresses)
		{
			List<string> list = new List<string>();
			_pipeline.CollectDownloadAddresses(param, list);
			if (additionalAddresses != null)
			{
				list.AddRange(additionalAddresses);
			}
			return list;
		}

		public async UniTask<ILiveResourceContainer> LoadLiveResource(ILiveResourceLoadParameter param, CancellationToken ct)
		{
			LiveResourceContainer liveResourceContainer = await _pipeline.LoadAsync(param, ct);
			if (!ct.IsCancellationRequested)
			{
				LoadedLiveResourceContainerCache = liveResourceContainer;
			}
			else
			{
				liveResourceContainer = null;
			}
			return liveResourceContainer;
		}

		public void OnProgress(float progress, long downloadedSize, long totalSize)
		{
			DownloadProgress = progress;
			if (totalSize >= 1L)
			{
				HasDownloadedInLastRequest = true;
			}
		}

		public void Dispose()
		{
			_pipeline?.Dispose();
		}
	}
}
