using System;
using System.Runtime.CompilerServices;
using Fwk.Video;

namespace App.Video
{
	public readonly struct VideoPrepareHandlerAwaiter : ICriticalNotifyCompletion, INotifyCompletion
	{
		private readonly VideoPrepareHandler _handler;

		public bool IsCompleted => _handler.IsDone();

		public VideoPrepareHandlerAwaiter(VideoPrepareHandler handler)
		{
			_handler = handler;
		}

		public VideoInfo GetResult()
		{
			if (_handler.IsDone())
			{
				return _handler.PreparedVideoInfo;
			}
			throw new InvalidOperationException("Video prepare failed.");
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
