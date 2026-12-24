using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Utility;
using JetBrains.Annotations;
using UnityEngine.InputSystem;

namespace Fwk.Input
{
	public sealed class InputManager : SingletonBase<InputManager>
	{
		private class Disposable : IDisposable
		{
			private bool _disposed;

			[CanBeNull]
			private Action _onDisposed;

			public Disposable(Action onDisposed)
			{
				_onDisposed = onDisposed;
			}

			public void Dispose()
			{
				if (!_disposed)
				{
					Action onDisposed = _onDisposed;
					_disposed = true;
					onDisposed?.Invoke();
					_onDisposed = null;
				}
			}
		}

		private LockCounter _lockCounter;

		private Action _onLockControl;

		private Action _onUnlockControl;

		private Action _onBackKeyEnabled;

		private CancellationTokenSource _cancellationTokenSource;

		private bool _forceUnlocking;

		public void Boot()
		{
			_lockCounter = new LockCounter();
			_forceUnlocking = false;
			ClearCancellationTokenSource();
			_cancellationTokenSource = new CancellationTokenSource();
			ObserveBackKeyEvent(_cancellationTokenSource.Token).Forget();
		}

		public void LockControl()
		{
			LockCounter lockCounter = _lockCounter;
			if (lockCounter != null)
			{
				bool forceUnlocking = _forceUnlocking;
				lockCounter.Increment();
				if (!forceUnlocking)
				{
					_onLockControl?.Invoke();
				}
			}
		}

		public bool UnlockControl()
		{
			LockCounter lockCounter = _lockCounter;
			if (lockCounter != null)
			{
				lockCounter.Decrement();
				LockCounter lockCounter2 = _lockCounter;
				if (lockCounter.IsLocking())
				{
					return false;
				}
				if (!_forceUnlocking)
				{
					Action onUnlockControl = _onUnlockControl;
					if (onUnlockControl == null)
					{
						return true;
					}
					onUnlockControl();
					return true;
				}
				return true;
			}
			return false;
		}

		public bool IsLockingControl()
		{
			if (_forceUnlocking)
			{
				return false;
			}
			return _lockCounter.IsLocking();
		}

		public void RegisterLockControlFunction(Action func)
		{
			Delegate obj = Delegate.Combine(_onLockControl, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onLockControl = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onLockControl = null;
			}
		}

		public void UnregisterLockControlFunction(Action func)
		{
			Delegate obj = Delegate.Remove(_onLockControl, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onLockControl = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onLockControl = null;
			}
		}

		public void RegisterUnlockControlFunction(Action func)
		{
			Delegate obj = Delegate.Combine(_onUnlockControl, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onUnlockControl = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onUnlockControl = null;
			}
		}

		public void UnregisterUnlockControlFunction(Action func)
		{
			Delegate obj = Delegate.Remove(_onUnlockControl, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onUnlockControl = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onUnlockControl = null;
			}
		}

		private async UniTask ObserveBackKeyEvent(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				if (_forceUnlocking || !_lockCounter.IsLocking())
				{
					Keyboard current = Keyboard.current;
					if (current != null && current.escapeKey.wasPressedThisFrame)
					{
						DelegateSubscriptionUtility.BroadcastToLatest(invoke: (Action subscription) =>
						{
							subscription();
						}, broadcaster: ref _onBackKeyEnabled, label: "BackKey");
					}
				}
				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}
		}

		public void RegisterBackKeyTappedFunction(Action func)
		{
			Delegate obj = Delegate.Combine(_onBackKeyEnabled, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onBackKeyEnabled = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onBackKeyEnabled = null;
			}
		}

		public void UnregisterBackKeyTappedFunction(Action func)
		{
			Delegate obj = Delegate.Remove(_onBackKeyEnabled, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onBackKeyEnabled = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onBackKeyEnabled = null;
			}
		}

		private void ClearCancellationTokenSource()
		{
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

		[MustUseReturnValue]
		public IDisposable UseLock()
		{
			LockControl();
			LockCounter lockCounter = _lockCounter;
			return new Disposable(() =>
			{
				InputManager inputManager = this;
				if (lockCounter == inputManager._lockCounter)
				{
					inputManager.UnlockControl();
				}
			});
		}
	}
}
