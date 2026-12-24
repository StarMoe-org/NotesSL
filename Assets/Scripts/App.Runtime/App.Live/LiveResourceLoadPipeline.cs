using System;
using System.Collections.Generic;
using System.Threading;
using App.Video;
using Cysharp.Threading.Tasks;

namespace App.Live
{
	public class LiveResourceLoadPipeline : IDisposable
	{
		private readonly List<ILiveResourceLoadStep> _steps;

		private readonly VideoLoader _videoLoader;

		public int LoadedResourceCount { get; private set; }

		public int TotalResourceCount { get; private set; }

		public float LoadingProgress
		{
			get
			{
				int num = TotalResourceCount;
				if (num >= 1)
				{
					return (float)LoadedResourceCount / (float)num;
				}
				return 0f;
			}
		}

		public bool IsDisposed { get; private set; }

		public LiveResourceLoadPipeline(List<ILiveResourceLoadStep> steps, VideoLoader videoLoader)
		{
			_steps = steps;
			_videoLoader = videoLoader;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, List<string> addresses)
		{
			foreach (ILiveResourceLoadStep step in _steps)
			{
				step.CollectDownloadAddresses(param, addresses);
			}
		}

		public async UniTask<LiveResourceContainer> LoadAsync(ILiveResourceLoadParameter param, CancellationToken ct)
		{
			Unload();
			LoadedResourceCount = 0;
			TotalResourceCount = 0;
			LiveResourceContainer container = new LiveResourceContainer();
			List<UniTask> list = new List<UniTask>(_steps.Count);
			foreach (ILiveResourceLoadStep step in _steps)
			{
				int num = TotalResourceCount;
				TotalResourceCount = step.GetTaskCount(param) + num;
				list.Add(step.LoadAsync(param, container, OnTaskCompleted, ct));
			}
			await UniTask.WhenAll(list);
			return (!ct.IsCancellationRequested) ? container : null;
		}

		private void OnTaskCompleted()
		{
			LoadedResourceCount++;
		}

		public void Unload()
		{
			foreach (ILiveResourceLoadStep step in _steps)
			{
				step.Unload();
			}
			_videoLoader?.UnLoad();
		}

		public void Dispose()
		{
			Unload();
			_videoLoader?.Dispose();
			IsDisposed = true;
		}
	}
}
