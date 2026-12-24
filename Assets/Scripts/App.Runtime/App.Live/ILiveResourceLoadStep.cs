using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace App.Live
{
	public interface ILiveResourceLoadStep
	{
		int GetTaskCount(ILiveResourceLoadParameter param);

		void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses);

		UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct);

		void Unload();
	}
}
