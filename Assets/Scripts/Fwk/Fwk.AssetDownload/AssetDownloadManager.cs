using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Download;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Master;
using Fwk.Resource;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Fwk.AssetDownload
{
	public sealed class AssetDownloadManager : SingletonBehaviour<AssetDownloadManager>
	{
		private int _chunkSize = 50;

		private bool _isDownloading;

		private bool _isSuspended;

		private UniTaskCompletionSource _suspendCompletionSource;

		private CancellationTokenSource _downloadCts;

		private UniTaskCompletionSource _downloadCompletionSource;

		private IDownloadErrorHandler _errorHandler;

		private long _displayedMaxSize;

		public string FailureReason { get; private set; }

		public event Func<CancellationToken, UniTask> OnStart;

		public event Action<float, long, long> OnProgress;

		public event Func<UniTask> OnFinish;

		public event Action<AsyncOperationHandle, List<IResourceLocation>> OnStartChunk;

		public event Action OnFinishChunkDownload;

		public event Action OnFinishChunk;

		protected override async UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			_downloadCts?.Cancel();
			UniTaskCompletionSource downloadCompletionSource = _downloadCompletionSource;
			if (downloadCompletionSource != null)
			{
				await downloadCompletionSource.Task;
			}
			_suspendCompletionSource = null;
			_isDownloading = false;
			_isSuspended = false;
			FailureReason = null;
			_chunkSize = 50;
			_displayedMaxSize = 0L;
			ClearAllEvents();
			_errorHandler = null;
		}

		public void Boot(IDownloadErrorHandler errorHandler = null)
		{
			_errorHandler = errorHandler;
		}

		private void ClearAllEvents()
		{
			this.OnStart = null;
			this.OnProgress = null;
			this.OnFinish = null;
			this.OnStartChunk = null;
			this.OnFinishChunkDownload = null;
			this.OnFinishChunk = null;
		}
	}
}
