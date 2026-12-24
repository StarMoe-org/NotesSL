using System;
using System.Runtime.CompilerServices;
using CriWare.Assets;

namespace App.Video
{
	public readonly struct VideoLoadHandlerAwaiter : ICriticalNotifyCompletion, INotifyCompletion
	{
		private readonly VideoLoadHandler _handler;

		public bool IsCompleted => _handler.IsDone();

		public VideoLoadHandlerAwaiter(VideoLoadHandler handler)
		{
			_handler = handler;
		}

		public CriManaUsmAsset GetResult()
		{
			if (_handler.IsDone())
			{
				return _handler.LoadedVideo;
			}
			throw new InvalidOperationException("Video load failed.");
		}

		public void OnCompleted(Action continuation)
		{
			UnsafeOnCompleted(continuation);
		}

		public void UnsafeOnCompleted(Action continuation)
		{
			_handler.RegisterOnComplete(PoolVideoAwaiterCallback.Create(continuation));
		}
	}
}
