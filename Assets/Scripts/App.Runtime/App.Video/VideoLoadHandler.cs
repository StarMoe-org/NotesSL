using System;
using CriWare.Assets;
using Fwk.Resource;
using UnityEngine;

namespace App.Video
{
	public class VideoLoadHandler : IAwaitableVideoHandler, IDisposable
	{
		private ResourceHandle _resourceHandle;

		private CriManaUsmAsset _loadedVideoCache;

		private VideoAwaiterCallback _onCompleteAwaiterCallback;

		private readonly Action<ResourceHandle> _onDispose;

		private bool _isCompleted;

		public CriManaUsmAsset LoadedVideo => _loadedVideoCache = ((!(_loadedVideoCache != null)) ? GetLoadedVideo() : _loadedVideoCache);

		public VideoLoadHandler(Action<ResourceHandle> onDispose = null)
		{
			_onDispose = onDispose;
			_loadedVideoCache = null;
			_onCompleteAwaiterCallback = null;
		}

		public void Setup(ResourceHandle resourceHandle)
		{
			_resourceHandle = resourceHandle;
		}

		public bool IsDone()
		{
			if (_isCompleted)
			{
				return true;
			}
			return _resourceHandle?.IsAvailable ?? false;
		}

		public VideoLoadHandlerAwaiter GetAwaiter()
		{
			return new VideoLoadHandlerAwaiter(this);
		}

		public void Complete()
		{
			VideoAwaiterCallback onCompleteAwaiterCallback = _onCompleteAwaiterCallback;
			_isCompleted = true;
			onCompleteAwaiterCallback?.Invoke();
		}

		public void Dispose()
		{
			_onCompleteAwaiterCallback = null;
			_onDispose?.Invoke(_resourceHandle);
		}

		public void RegisterOnComplete(VideoAwaiterCallback onComplete)
		{
			if (IsDone())
			{
				onComplete?.Invoke();
				return;
			}
			Delegate obj = Delegate.Combine(_onCompleteAwaiterCallback, onComplete);
			if (obj is not null)
			{
				if (!(obj is VideoAwaiterCallback))
				{
					throw new InvalidCastException();
				}
				_onCompleteAwaiterCallback = obj as VideoAwaiterCallback;
				if (!(obj is VideoAwaiterCallback))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onCompleteAwaiterCallback = null;
			}
		}

		private CriManaUsmAsset GetLoadedVideo()
		{
			ResourceHandle resourceHandle = _resourceHandle;
			if (resourceHandle == null)
			{
				return null;
			}
			UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
			if (loadedAsset is null)
			{
				return null;
			}
			if (!(loadedAsset is CriManaUsmAsset))
			{
				return null;
			}
			return loadedAsset as CriManaUsmAsset;
		}

		public string DescribeLoadState()
		{
			ResourceHandle resourceHandle = _resourceHandle;
			if (resourceHandle != null)
			{
				return $"filePath={resourceHandle.FilePath}, isAvailable={_resourceHandle.IsAvailable}, isDisposed={_resourceHandle.IsDisposed}";
			}
			return "resourceHandle=null";
		}
	}
}
