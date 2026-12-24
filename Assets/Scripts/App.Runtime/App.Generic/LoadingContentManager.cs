using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.Local;
using App.Master;
using App.UI;
using App.Utility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Resource;
using Fwk.UI;
using UnityEngine;

namespace App.Generic
{
	public sealed class LoadingContentManager : SingletonBase<LoadingContentManager>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LoadingContentManager _003C_003E4__this;

			public bool withProgress;

			internal UniTask<bool>.Awaiter _003C_003Eu__1;

			internal DateTime _003CnowUtc_003E5__2;

			internal UniTask.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					LoadingContentManager loadingContentManager = _003C_003E4__this;
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						if ((uint)(num + -3) > 4294967293u)
						{
							goto IL_0347;
						}
						if (!loadingContentManager._isStopping || !loadingContentManager._uiLoadingContentWidget.IsClosing)
						{
							goto IL_0215;
						}
						awaiter = new UniTask<bool>.Awaiter(loadingContentManager._stopTask.SuppressCancellationThrow());
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						num = -1;
					}
					awaiter.GetResult();
					if (!(!(loadingContentManager._uiLoadingContentWidget == null) && loadingContentManager._isPlayRequested))
					{
						goto end_IL_0006;
					}
					IL_0215:
					if (!loadingContentManager._uiLoadingContentWidget.IsShowing)
					{
						loadingContentManager.CancelSession();
						loadingContentManager._sessionCts = CancellationTokenSource.CreateLinkedTokenSource(loadingContentManager._cancellationToken);
					}
					else
					{
						loadingContentManager._displayGeneration++;
						loadingContentManager._shownRealtime = Time.realtimeSinceStartup;
						loadingContentManager.SetProgressEnabled(withProgress);
						goto end_IL_0006;
					}
					IL_0347:
					try
					{
						UniTask.Awaiter awaiter2;
						UniTask.Awaiter awaiter4;
						if (num != 1)
						{
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								goto IL_0645;
							}
							UniTask task = loadingContentManager.LoadContentAsync(_003CnowUtc_003E5__2 = AppTime.UtcNow, loadingContentManager._sessionCts.Token);
							if (task.Status == UniTaskStatus.Pending)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = new UniTask.Awaiter(in task);
								UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							awaiter4 = new UniTask.Awaiter(in task);
						}
						else
						{
							awaiter4 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
						}
						awaiter4.GetResult();
						loadingContentManager.ApplyContentToWidget(_003CnowUtc_003E5__2);
						loadingContentManager.SetProgressEnabled(withProgress);
						CancellationTokenSource sessionCts = loadingContentManager._sessionCts;
						UniTask task2 = loadingContentManager._uiLoadingContentWidget.Open(sessionCts.Token);
						if (task2.Status != UniTaskStatus.Pending)
						{
							awaiter2 = new UniTask.Awaiter(in task2);
						}
						else
						{
							_003C_003E1__state = 2;
							_003C_003Eu__2 = new UniTask.Awaiter(in task2);
							UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							return;
						}
						IL_0645:
						awaiter2.GetResult();
						float realtimeSinceStartup = Time.realtimeSinceStartup;
						CancellationTokenSource sessionCts2 = loadingContentManager._sessionCts;
						loadingContentManager._shownRealtime = realtimeSinceStartup;
						loadingContentManager.AutoSwitchLoopAsync(sessionCts2.Token).Forget();
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException))
						{
							throw ex;
						}
					}
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private UILoadingContentWidget _uiLoadingContentWidget;

		private ResourceHandle _currentComicSpriteHandle;

		private CancellationToken _cancellationToken;

		private float _minDisplaySeconds;

		private float _shownRealtime;

		private CancellationTokenSource _sessionCts;

		private int _displayGeneration;

		private UniTask _stopTask;

		private bool _isStopping;

		private int _stoppingGeneration;

		private bool _isPlayRequested;

		private CanvasSortOrder? _sortOrderAboveTransitionFront;

		private float _reportedProgress;

		public bool LastWithProgress { get; private set; }

		public float LastMinDisplaySeconds { get; private set; }

		public async UniTask SetupAsync(CancellationToken token)
		{
			if (!(_uiLoadingContentWidget != null))
			{
				_cancellationToken = token;
				_uiLoadingContentWidget = await SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<UILoadingContentWidget>(token);
				_uiLoadingContentWidget.Init();
			}
		}

		public void Play(bool withProgress, float minDisplaySeconds = 0f)
		{
			if (!(_uiLoadingContentWidget == null))
			{
				_minDisplaySeconds = minDisplaySeconds;
				LastWithProgress = withProgress;
				LastMinDisplaySeconds = minDisplaySeconds;
				_isPlayRequested = true;
				_reportedProgress = 0f;
				PlayAsync(withProgress).Forget();
			}
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__31))]
		private UniTask PlayAsync(bool withProgress)
		{
			_003CPlayAsync_003Ed__31 obj = new _003CPlayAsync_003Ed__31
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				withProgress = withProgress
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public void Stop(bool complete = true)
		{
			StopAsync(complete).Forget();
		}

		public UniTask StopAsync(bool complete = true)
		{
			UniTask completedTask;
			UniTask completedTask2;
			if (!(_uiLoadingContentWidget == null))
			{
				if (_isStopping && _stoppingGeneration == _displayGeneration)
				{
					UniTask stopTask = _stopTask;
					UniTask stopTask2 = _stopTask;
					_isPlayRequested = false;
					return _stopTask;
				}
				UILoadingContentWidget uiLoadingContentWidget = _uiLoadingContentWidget;
				_isPlayRequested = false;
				if (uiLoadingContentWidget.IsShowing)
				{
					int displayGeneration = _displayGeneration;
					_isStopping = true;
					_stoppingGeneration = displayGeneration;
					_stopTask = StopCoreAsync(complete, displayGeneration).ToAsyncLazy().Task;
					UniTask stopTask3 = _stopTask;
					UniTask stopTask4 = _stopTask;
					return _stopTask;
				}
				CancelSession();
				RestoreElevationIfActive();
				completedTask = UniTask.CompletedTask;
				completedTask2 = UniTask.CompletedTask;
				return UniTask.CompletedTask;
			}
			completedTask = UniTask.CompletedTask;
			completedTask2 = UniTask.CompletedTask;
			return UniTask.CompletedTask;
		}

		private async UniTask StopCoreAsync(bool complete, int generation)
		{
			try
			{
				if (complete)
				{
					_uiLoadingContentWidget.SetProgress(1f);
				}
				try
				{
					float minDisplaySeconds = _minDisplaySeconds;
					if (minDisplaySeconds > 0f)
					{
						float realtimeSinceStartup = Time.realtimeSinceStartup;
						float shownRealtime = _shownRealtime;
						if (minDisplaySeconds - (realtimeSinceStartup - shownRealtime) > 0f)
						{
							await UniTask.Delay(TimeSpan.FromSeconds(minDisplaySeconds - (realtimeSinceStartup - shownRealtime)), ignoreTimeScale: true, PlayerLoopTiming.Update, _cancellationToken);
						}
					}
				}
				finally
				{
					if (generation == _displayGeneration)
					{
						_minDisplaySeconds = 0f;
						CancelSession();
					}
				}
				if (generation == _displayGeneration && !(_uiLoadingContentWidget == null))
				{
					await _uiLoadingContentWidget.Close(_cancellationToken);
					if (SingletonBehaviour<UIManager>.ExistsInstance())
					{
						SingletonBehaviour<UIManager>.Instance.RefreshMainWidget();
					}
					DisposeComicHandle();
				}
			}
			finally
			{
				int stoppingGeneration = _stoppingGeneration;
				if (stoppingGeneration != generation)
				{
					if (generation == _displayGeneration)
					{
						RestoreElevationIfActive();
					}
				}
				else
				{
					_isStopping = false;
					if (generation == _displayGeneration)
					{
						RestoreElevationIfActive();
					}
				}
			}
		}

		private void CancelSession()
		{
			CancellationTokenSource sessionCts = _sessionCts;
			if (sessionCts != null)
			{
				sessionCts.Cancel();
				_sessionCts.Dispose();
				_sessionCts = null;
			}
		}

		private void DisposeComicHandle()
		{
			if (_currentComicSpriteHandle != null && SingletonBehaviour<ResourceManager>.ExistsInstance())
			{
				_currentComicSpriteHandle.Dispose();
				_currentComicSpriteHandle = null;
			}
		}

		private async UniTask LoadContentAsync(DateTime nowUtc, CancellationToken token)
		{
			DisposeComicHandle();
			MasterLoadingComicsBox masterLoadingComicsBox = SingletonBase<MasterLoader>.Instance.Get<MasterLoadingComicsBox>();
			MasterLoadingTipsBox masterLoadingTipsBox = SingletonBase<MasterLoader>.Instance.Get<MasterLoadingTipsBox>();
			int deliveredComicsCount = masterLoadingComicsBox.GetDeliveredComicsCount(CanShowComic, nowUtc);
			int deliveredTipsCount = masterLoadingTipsBox.GetDeliveredTipsCount(nowUtc);
			if (deliveredTipsCount + deliveredComicsCount != 0)
			{
				if (new System.Random().Next(0, deliveredTipsCount + deliveredComicsCount) < deliveredComicsCount && masterLoadingComicsBox.TryGetRandomDeliveredComic(CanShowComic, nowUtc, out var comic))
				{
					_currentComicSpriteHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(comic.ComicSpriteAddressableKey, token, null, null, autoUnload: false);
				}
			}
			else
			{
				Debug.LogWarning("No loading content found.");
			}
		}

		internal static bool CanShowComic(MasterLoadingComics comic)
		{
			return comic.ReleaseStoryChapterId <= 0L;
		}

		private void ApplyContentToWidget(DateTime nowUtc)
		{
			_uiLoadingContentWidget.ClearContent();
			ResourceHandle currentComicSpriteHandle = _currentComicSpriteHandle;
			MasterLoadingTips tip;
			if (currentComicSpriteHandle != null)
			{
				_uiLoadingContentWidget.SetComicSprite(currentComicSpriteHandle.GetLoadedSprite());
			}
			else if (SingletonBase<MasterLoader>.Instance.Get<MasterLoadingTipsBox>().TryGetRandomDeliveredTip(nowUtc, out tip))
			{
				_uiLoadingContentWidget.SetTips(tip.Title, tip.Description);
			}
		}

		private async UniTask AutoSwitchLoopAsync(CancellationToken token)
		{
			try
			{
				while (!token.IsCancellationRequested)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
					DateTime utcNow = AppTime.UtcNow;
					DateTime nowUtc = utcNow;
					await LoadContentAsync(utcNow, token);
					ApplyContentToWidget(nowUtc);
				}
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		public void SetProgress(float progress)
		{
			if (!(_uiLoadingContentWidget == null))
			{
				UILoadingContentWidget uiLoadingContentWidget = _uiLoadingContentWidget;
				_reportedProgress = progress;
				uiLoadingContentWidget.SetProgress(progress);
			}
		}

		private void SetProgressEnabled(bool withProgress)
		{
			_uiLoadingContentWidget.SetProgressEnabled(withProgress);
			if (withProgress)
			{
				_uiLoadingContentWidget.SetProgress(_reportedProgress);
			}
		}

		public void SetRenderMode(RenderMode renderMode)
		{
			if (!(_uiLoadingContentWidget == null))
			{
				_uiLoadingContentWidget.SetRenderMode(renderMode);
			}
		}

		private void RestoreElevationIfActive()
		{
			if (((CanvasSortOrder?)_sortOrderAboveTransitionFront).HasValue)
			{
				if (_uiLoadingContentWidget != null)
				{
					_uiLoadingContentWidget.SetSortOrder(_sortOrderAboveTransitionFront.Value);
					SetRenderMode(RenderMode.ScreenSpaceCamera);
				}
				_sortOrderAboveTransitionFront = null;
			}
		}
	}
}
