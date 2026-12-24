using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace App.Live.Presenter
{
	public sealed class LiveUIViewPresenter : IDisposable, ILivePausable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayCountDownAsync_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public LiveUIViewPresenter _003C_003E4__this;

			internal UniTask<UILiveThreeCountDownView.StopReason>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				UniTask<UILiveThreeCountDownView.StopReason>.Awaiter awaiter2 = default;
				bool flag = default;
				bool result;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					LiveUIViewPresenter liveUIViewPresenter = _003C_003E4__this;
					int num2;
					if (num != 0)
					{
						liveUIViewPresenter.SetCountDownVisibleOverride(isOverride: true);
						if (num != 0)
						{
							num2 = 0;
							goto IL_0075;
						}
					}
					UniTask<UILiveThreeCountDownView.StopReason>.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter2 = awaiter;
					flag = true;
					num2 = 1;
					IL_0075:
					bool flag2 = default;
					try
					{
						switch (num2)
						{
						default:
						{
							flag2 = (uint)num >> 31 != 0;
							UILiveThreeCountDownView threeCountDownView = liveUIViewPresenter._threeCountDownView;
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							UniTask<UILiveThreeCountDownView.StopReason> task = threeCountDownView.PlayAsync();
							flag2 = (uint)num >> 31 != 0;
							UniTask<UILiveThreeCountDownView.StopReason>.Awaiter awaiter3 = new UniTask<UILiveThreeCountDownView.StopReason>.Awaiter(in task);
							flag2 = (uint)num >> 31 != 0;
							if (awaiter3.IsCompleted)
							{
								UniTask<UILiveThreeCountDownView.StopReason>.Awaiter awaiter4 = awaiter3;
								flag = (uint)num >> 31 != 0;
								awaiter2 = awaiter4;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter3;
							flag2 = false;
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							flag2 = false;
							result = false;
							return;
						}
						case 1:
							break;
						}
						flag2 = flag;
						UILiveThreeCountDownView.StopReason result2 = awaiter2.GetResult();
						bool flag3 = flag;
						result = result2 == UILiveThreeCountDownView.StopReason.Completed;
						flag2 = flag3;
					}
					finally
					{
						if (flag2)
						{
							liveUIViewPresenter.SetCountDownVisibleOverride(isOverride: false);
						}
					}
				}
				catch (Exception ex)
				{
					exception = ex;
					goto IL_035d;
				}
				AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = _003C_003Et__builder;
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
				return;
				IL_035d:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private readonly LiveUIView _liveUIView;

		private readonly UILiveThreeCountDownView _threeCountDownView;

		private readonly UILiveClearStatusDirectionPresenter _clearStatusDirectionPresenter;

		public LiveUIViewPresenter(LiveUIView liveUIView, UILiveThreeCountDownView threeCountDownView)
		{
			_liveUIView = liveUIView;
			_threeCountDownView = threeCountDownView;
			if ((bool)liveUIView)
			{
				_clearStatusDirectionPresenter = new UILiveClearStatusDirectionPresenter(liveUIView.ClearStatusDirectionView);
			}
		}

		public void Dispose()
		{
			_clearStatusDirectionPresenter?.Dispose();
		}

		public void Initialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore useMusicScore, ILiveDataContainer liveDataContainer, ILiveResourceContainer resourceContainer, IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect)
		{
			_liveUIView.Initialize(bootData, useMusicScore, liveDataContainer, resourceContainer, judgementRoot, laneRenderCamera, laneAreaRect);
			_clearStatusDirectionPresenter?.Initialize(bootData);
		}

		public void SetActiveLiveCover(bool isActive)
		{
			if ((bool)_liveUIView)
			{
				_liveUIView.SetActiveLiveCover(isActive);
			}
		}

		public void SetActiveLiveUI(bool isActive)
		{
			if ((bool)_liveUIView)
			{
				_liveUIView.SetActive(isActive);
			}
		}

		public void Pause()
		{
			_liveUIView.Pause();
		}

		public void Resume()
		{
			_liveUIView.Resume();
		}

		public void StateInitialize()
		{
			_liveUIView.StateInitialize();
			_clearStatusDirectionPresenter?.StateInitialize();
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			if ((bool)_liveUIView)
			{
				UniTask[] array = new UniTask[2]
				{
					_clearStatusDirectionPresenter.RenderOneFrame(ct),
					default
				};
				UniTask uniTask = _liveUIView.RenderOneFrame(ct);
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = uniTask;
				return UniTask.WhenAll(array);
			}
			UniTask completedTask = UniTask.CompletedTask;
			UniTask completedTask2 = UniTask.CompletedTask;
			return UniTask.CompletedTask;
		}

		public void ClearStatusDirection(int currentLife, bool isFullCombo, bool isAllPerfect, bool isAssistFullCombo = false, Action action = null)
		{
			UILiveClearStatusDirectionPresenter clearStatusDirectionPresenter = _clearStatusDirectionPresenter;
			if (clearStatusDirectionPresenter != null)
			{
				clearStatusDirectionPresenter.SetFinishDirectionCompleteAction(action);
				_clearStatusDirectionPresenter?.PlayFinishDirection(currentLife, isFullCombo, isAllPerfect, isAssistFullCombo);
			}
		}

		public void SetPauseAction(Action action, PauseActionType actionType)
		{
			_liveUIView.SetPauseAction(action, actionType);
		}

		public void ClearPauseAction()
		{
			_liveUIView.ClearPauseAction();
		}

		public void SetChallengeAssistMode(ChallengeAssistMode mode)
		{
			if ((bool)_liveUIView)
			{
				_liveUIView.SetChallengeAssistMode(mode);
			}
		}

		[AsyncStateMachine(typeof(_003CPlayCountDownAsync_003Ed__25))]
		public UniTask<bool> PlayCountDownAsync()
		{
			_003CPlayCountDownAsync_003Ed__25 obj = new _003CPlayCountDownAsync_003Ed__25
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		private void SetCountDownVisibleOverride(bool isOverride)
		{
			if ((bool)_liveUIView)
			{
				_liveUIView.SetCountDownVisibleOverride(isOverride);
			}
		}
	}
}
