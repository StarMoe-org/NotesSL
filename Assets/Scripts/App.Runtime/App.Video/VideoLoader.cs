using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Common.Master;
using CriWare.Assets;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Resource;
using Fwk.Video;
using UnityEngine;

namespace App.Video
{
	public class VideoLoader : IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<VideoLoadHandler> _003C_003Et__builder;

			public VideoLoader _003C_003E4__this;

			public CancellationToken cancellationToken;

			public long masterVideoId;

			public VideoLoadHandler useHandle;

			internal CancellationTokenSource _003Ccts_003E5__2;

			internal VideoLoadHandler _003Chandler_003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			internal UniTask<ResourceHandle>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					VideoLoader videoLoader = _003C_003E4__this;
					UniTask.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						goto IL_02c2;
					}
					UniTask<ResourceHandle>.Awaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						_003C_003E1__state = -1;
					}
					else
					{
						_003Ccts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(videoLoader._cancellationTokenSource.Token, cancellationToken);
						if (!videoLoader._loadHandlers.TryGetValue(masterVideoId, out _003Chandler_003E5__3))
						{
							goto IL_0325;
						}
						if (!_003Chandler_003E5__3.IsDone())
						{
							UniTask task = UniTask.WaitUntil(_003Chandler_003E5__3.IsDone, PlayerLoopTiming.Update, _003Ccts_003E5__2.Token);
							if (task.Status != UniTaskStatus.Pending)
							{
								awaiter = new UniTask.Awaiter(in task);
								goto IL_02c2;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task);
							UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto end_IL_0006;
					}
					IL_0503:
					ResourceHandle result = awaiter2.GetResult();
					useHandle.Setup(result);
					useHandle.Complete();
					goto IL_063d;
					IL_0325:
					if (useHandle == null)
					{
						useHandle = new VideoLoadHandler(OnDisposeLoadHandler);
					}
					string assetAddress = VideoAssetHelper.GetAssetAddress(SingletonBase<MasterLoader>.Instance.GetVideo(masterVideoId).AssetName);
					videoLoader._loadHandlers.Add(masterVideoId, useHandle);
					CancellationTokenSource cancellationTokenSource = _003Ccts_003E5__2;
					awaiter2 = new UniTask<ResourceHandle>.Awaiter(SingletonBehaviour<ResourceManager>.Instance.LoadAsync<CriManaUsmAsset>(assetAddress, cancellationTokenSource.Token, null, null, autoUnload: false));
					if (awaiter2.IsCompleted)
					{
						goto IL_0503;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
					IL_02c2:
					awaiter.GetResult();
					if (_003Ccts_003E5__2.Token.IsCancellationRequested)
					{
						goto IL_0325;
					}
					goto IL_0665;
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ccts_003E5__2 = null;
					_003Chandler_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				VideoLoadHandler result2 = _003Chandler_003E5__3;
				_003C_003E1__state = -2;
				_003Ccts_003E5__2 = null;
				IL_0687:
				_003Chandler_003E5__3 = null;
				_003C_003Et__builder.SetResult(result2);
				return;
				IL_0665:
				result2 = _003Chandler_003E5__3;
				_003C_003E1__state = -2;
				_003Ccts_003E5__2 = null;
				goto IL_0687;
				IL_063d:
				result2 = useHandle;
				_003C_003E1__state = -2;
				_003Ccts_003E5__2 = null;
				goto IL_0687;
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private readonly Dictionary<long, VideoLoadHandler> _loadHandlers;

		private readonly Dictionary<long, VideoPrepareHandler> _prepareHandlers;

		private VideoLoadHandler _loadHandlerByAddress;

		private VideoPrepareHandler _prepareHandlerByAddress;

		private CancellationTokenSource _cancellationTokenSource;

		public bool IsDisposed { get; private set; }

		public VideoLoader(int handleCapacity = 1)
		{
			_loadHandlers = new Dictionary<long, VideoLoadHandler>(handleCapacity);
			_prepareHandlers = new Dictionary<long, VideoPrepareHandler>(handleCapacity);
			_cancellationTokenSource = new CancellationTokenSource();
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__14))]
		public UniTask<VideoLoadHandler> Load(long masterVideoId, CancellationToken cancellationToken, VideoLoadHandler useHandle = null)
		{
			_003CLoad_003Ed__14 obj = new _003CLoad_003Ed__14
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				cancellationToken = cancellationToken,
				masterVideoId = masterVideoId,
				useHandle = useHandle
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<VideoLoadHandler>)obj._003C_003Et__builder).Task;
		}

		public VideoPrepareHandler Prepare(long masterVideoId, CriManaUsmAsset asset, float volume, CancellationToken cancellationToken, VideoPrepareHandler useHandle = null, Player.TimerType timerType = Player.TimerType.Audio, bool isOverrideShader = true, string shaderNameOverride = null, int maxFrameDrop = 0)
		{
			VideoPrepareHandler videoPrepareHandler;
			if (_prepareHandlers.TryGetValue(masterVideoId, out var value))
			{
				videoPrepareHandler = value;
			}
			else
			{
				videoPrepareHandler = ((useHandle == null) ? new VideoPrepareHandler(OnDisposePrepareHandler) : useHandle);
				MasterVideo video = SingletonBase<MasterLoader>.Instance.GetVideo(masterVideoId);
				string shaderName = ((shaderNameOverride == null) ? ((!isOverrideShader) ? "" : video.OverrideShaderName) : shaderNameOverride);
				int width = video.Width;
				int height = video.Height;
				int uniqueID = SingletonBehaviour<VideoManager>.Instance.Prepare(hasAudio: video.HasAudio, autoStop: video.AutoStop, masterVideoID: video.GetMasterID(), usmAsset: asset, size: new Vector2
				{
					x = width,
					y = height
				}, volume: volume, uiRenderMode: true, shaderName: shaderName, advancedAudioMode: false, timerType: timerType, maxFrameDrop: maxFrameDrop);
				VideoInfo video2 = SingletonBehaviour<VideoManager>.Instance.GetVideo(uniqueID);
				if (video2 == null)
				{
					Debug.LogException(new InvalidOperationException($"[VideoLoader] 動画の再生準備に失敗しました。masterVideoId: {masterVideoId}"));
					videoPrepareHandler.MarkSetupFailed();
				}
				videoPrepareHandler.Setup(video2);
				_prepareHandlers.Add(masterVideoId, videoPrepareHandler);
				WaitComplete(videoPrepareHandler, CancellationTokenSource.CreateLinkedTokenSource(_cancellationTokenSource.Token, cancellationToken).Token).Forget();
			}
			return videoPrepareHandler;
		}

		public VideoPrepareHandler LoadAndPrepare(long masterVideoId, float volume, CancellationToken cancellationToken, bool isOverrideShader = true, Player.TimerType timerType = Player.TimerType.Audio, string shaderNameOverride = null, int maxFrameDrop = 0)
		{
			VideoPrepareHandler videoPrepareHandler;
			if (_prepareHandlers.TryGetValue(masterVideoId, out var value))
			{
				videoPrepareHandler = value;
			}
			else
			{
				videoPrepareHandler = new VideoPrepareHandler(OnDisposePrepareHandler);
				LoadAndPrepareInternal(masterVideoId, volume, videoPrepareHandler, timerType, isOverrideShader, shaderNameOverride, maxFrameDrop, cancellationToken).Forget();
			}
			return videoPrepareHandler;
		}

		private async UniTask LoadAndPrepareInternal(long masterVideoId, float volume, VideoPrepareHandler prepareHandler, Player.TimerType timerType, bool isOverrideShader, string shaderNameOverride, int maxFrameDrop, CancellationToken cancellationToken)
		{
			VideoLoadHandler videoLoadHandler = await Load(masterVideoId, cancellationToken);
			if (!_cancellationTokenSource.Token.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
			{
				CriManaUsmAsset loadedVideo = videoLoadHandler.LoadedVideo;
				if (loadedVideo == null)
				{
					Debug.LogException(new InvalidOperationException($"[VideoLoader] LoadedVideo is null. masterVideoId: {masterVideoId}, {videoLoadHandler.DescribeLoadState()}"));
					prepareHandler.MarkSetupFailed();
					prepareHandler.Complete();
				}
				else
				{
					await Prepare(masterVideoId, loadedVideo, volume, cancellationToken, prepareHandler, timerType, isOverrideShader, shaderNameOverride, maxFrameDrop);
				}
			}
		}

		private static async UniTask WaitComplete(IAwaitableVideoHandler handle, CancellationToken ct)
		{
			if (handle == null)
			{
				throw new NullReferenceException();
			}
			await UniTask.WaitUntil(handle.IsDone, PlayerLoopTiming.Update, ct);
			if (!ct.IsCancellationRequested)
			{
				handle.Complete();
			}
		}

		private static void OnDisposeLoadHandler(ResourceHandle handle)
		{
			handle?.Dispose();
		}

		private static void OnDisposePrepareHandler(VideoInfo video)
		{
			if (video != null)
			{
				SingletonBehaviour<VideoManager>.Instance.ClearVideoByMasterId(video.MasterVideoId);
			}
		}

		public void UnLoad()
		{
			foreach (VideoLoadHandler value in _loadHandlers.Values)
			{
				value.Dispose();
			}
			foreach (VideoPrepareHandler value2 in _prepareHandlers.Values)
			{
				value2.Dispose();
			}
			_loadHandlers.Clear();
			_prepareHandlers.Clear();
			VideoLoadHandler loadHandlerByAddress = _loadHandlerByAddress;
			if (loadHandlerByAddress != null)
			{
				loadHandlerByAddress.Dispose();
				_loadHandlerByAddress = null;
			}
			VideoPrepareHandler prepareHandlerByAddress = _prepareHandlerByAddress;
			if (prepareHandlerByAddress != null)
			{
				prepareHandlerByAddress.Dispose();
				_prepareHandlerByAddress = null;
			}
		}

		public void Dispose()
		{
			UnLoad();
			_cancellationTokenSource.Cancel();
			_cancellationTokenSource.Dispose();
			_cancellationTokenSource = null;
			IsDisposed = true;
		}
	}
}
