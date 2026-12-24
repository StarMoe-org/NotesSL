using System;
using Fwk.Video;

namespace App.Video
{
	public class VideoPrepareHandler : IAwaitableVideoHandler, IDisposable, IVideoPrepareHandler
	{
		private VideoAwaiterCallback _onCompleteAwaiterCallback;

		private readonly Action<VideoInfo> _onDispose;

		private Action<VideoInfo> _onPrepareComplete;

		private VideoCuePointCallback _cuePointCallback;

		private bool _isSetupFailed;

		public VideoInfo PreparedVideoInfo { get; private set; }

		public VideoPrepareHandler(Action<VideoInfo> onDispose = null)
		{
			_onDispose = onDispose;
		}

		public void Setup(VideoInfo videoInfo)
		{
			PreparedVideoInfo = videoInfo;
		}

		public void MarkSetupFailed()
		{
			_isSetupFailed = true;
		}

		public bool IsDone()
		{
			if (!IsError())
			{
				VideoInfo videoInfo = PreparedVideoInfo;
				if (videoInfo == null)
				{
					return false;
				}
				if (videoInfo.IsPrep())
				{
					return true;
				}
				if (PreparedVideoInfo.IsReady())
				{
					return true;
				}
				if (PreparedVideoInfo.IsPlaying())
				{
					return true;
				}
				return PreparedVideoInfo.IsPlayFinished();
			}
			return true;
		}

		public bool IsError()
		{
			if (_isSetupFailed)
			{
				return true;
			}
			VideoInfo videoInfo = PreparedVideoInfo;
			if (videoInfo != null)
			{
				return videoInfo.Source?.IsError() ?? false;
			}
			return false;
		}

		public VideoPrepareHandlerAwaiter GetAwaiter()
		{
			return new VideoPrepareHandlerAwaiter(this);
		}

		public void Complete()
		{
			_onCompleteAwaiterCallback?.Invoke();
			_onPrepareComplete?.Invoke(PreparedVideoInfo);
			VideoCuePointCallback cuePointCallback = _cuePointCallback;
			if (cuePointCallback != null)
			{
				PreparedVideoInfo?.SetCuePointCallback(cuePointCallback);
			}
		}

		public void Dispose()
		{
			PreparedVideoInfo?.SetCuePointCallback(null);
			_cuePointCallback = null;
			_onCompleteAwaiterCallback = null;
			_onDispose?.Invoke(PreparedVideoInfo);
		}

		public void RegisterOnComplete(VideoAwaiterCallback onComplete)
		{
			VideoInfo videoInfo = PreparedVideoInfo;
			if (videoInfo != null && videoInfo.IsReady())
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
	}
}
