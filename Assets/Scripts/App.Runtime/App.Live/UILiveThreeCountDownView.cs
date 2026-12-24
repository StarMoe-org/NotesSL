using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Input;
using UnityEngine;

namespace App.Live
{
	public class UILiveThreeCountDownView : MonoBehaviour
	{
		public enum StopReason
		{
			Completed,
			Canceled
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<StopReason> _003C_003Et__builder;

			public UILiveThreeCountDownView _003C_003E4__this;

			internal CancellationToken _003Ctoken_003E5__2;

			internal IDisposable _003C__003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				StopReason result;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					UILiveThreeCountDownView uILiveThreeCountDownView = _003C_003E4__this;
					if ((uint)num >= 2u)
					{
						CancellationTokenSource cancellationTokenSource = uILiveThreeCountDownView._cancellationTokenSource;
						if (cancellationTokenSource != null)
						{
							cancellationTokenSource.Cancel();
							uILiveThreeCountDownView._cancellationTokenSource?.Dispose();
						}
						uILiveThreeCountDownView._cancellationTokenSource = new CancellationTokenSource();
						_003Ctoken_003E5__2 = uILiveThreeCountDownView._cancellationTokenSource.Token;
						uILiveThreeCountDownView._hasEnteredPlayState = false;
						uILiveThreeCountDownView._animator.SetTrigger(PLAY_ANIMATOR_HASH);
						_003C__003E5__3 = SingletonBase<InputManager>.Instance?.UseLock();
					}
					bool flag = default;
					try
					{
						UniTask.Awaiter awaiter;
						UniTask.Awaiter awaiter3;
						if (num != 0)
						{
							if (num == 1)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_04e2;
							}
							CancellationToken cancellationToken = _003Ctoken_003E5__2;
							flag = (uint)num >> 31 != 0;
							UniTask task = UniTask.NextFrame(cancellationToken);
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							if (task.Status == UniTaskStatus.Pending)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag = false;
								UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								flag = false;
								result = StopReason.Completed;
								return;
							}
							awaiter3 = new UniTask.Awaiter(in task);
						}
						else
						{
							awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						awaiter3.GetResult();
						UniTask task2 = UniTask.WaitUntil(uILiveThreeCountDownView._playAnimationCompletedChecker, PlayerLoopTiming.Update, _003Ctoken_003E5__2);
						if (task2.Status != UniTaskStatus.Pending)
						{
							awaiter = new UniTask.Awaiter(in task2);
						}
						else
						{
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new UniTask.Awaiter(in task2);
							flag = false;
							UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task2);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							flag = false;
							result = StopReason.Completed;
							return;
						}
						IL_04e2:
						awaiter.GetResult();
						result = StopReason.Completed;
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException))
						{
							throw ex;
						}
						result = StopReason.Canceled;
					}
					finally
					{
						if (flag)
						{
							_003C__003E5__3?.Dispose();
						}
					}
				}
				catch (Exception ex2)
				{
					exception = ex2;
					goto IL_0644;
				}
				_003C_003E1__state = -2;
				_003Ctoken_003E5__2 = default;
				_003C__003E5__3 = null;
				_003C_003Et__builder.SetResult(result);
				return;
				IL_0644:
				_003C_003E1__state = -2;
				_003Ctoken_003E5__2 = default;
				_003C__003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static readonly int PLAY_ANIMATOR_HASH = Animator.StringToHash("Play");

		[SerializeField]
		private Animator _animator;

		private CancellationTokenSource _cancellationTokenSource;

		private Func<bool> _playAnimationCompletedChecker;

		private bool _hasEnteredPlayState;

		private void Awake()
		{
			_playAnimationCompletedChecker = CheckPlayAnimationCompleted;
		}

		private void OnDestroy()
		{
			_animator.enabled = false;
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__9))]
		public UniTask<StopReason> PlayAsync()
		{
			_003CPlayAsync_003Ed__9 obj = new _003CPlayAsync_003Ed__9
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<StopReason>)obj._003C_003Et__builder).Task;
		}

		private bool CheckPlayAnimationCompleted()
		{
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == PLAY_ANIMATOR_HASH)
			{
				_hasEnteredPlayState = true;
				return currentAnimatorStateInfo.normalizedTime >= 1f;
			}
			return _hasEnteredPlayState;
		}
	}
}
