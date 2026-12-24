using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace App.Video
{
	public class PoolVideoAwaiterCallback
	{
		private static readonly ConcurrentQueue<PoolVideoAwaiterCallback> pool = new ConcurrentQueue<PoolVideoAwaiterCallback>();

		private readonly VideoAwaiterCallback _runDelegate;

		private Action _continuation;

		private PoolVideoAwaiterCallback()
		{
			_runDelegate = Run;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static VideoAwaiterCallback Create(Action continuation)
		{
			PoolVideoAwaiterCallback poolVideoAwaiterCallback;
			PoolVideoAwaiterCallback poolVideoAwaiterCallback2;
			if (pool.TryDequeue(out var result))
			{
				poolVideoAwaiterCallback = result;
				poolVideoAwaiterCallback2 = result;
			}
			else
			{
				poolVideoAwaiterCallback = new PoolVideoAwaiterCallback();
				poolVideoAwaiterCallback2 = poolVideoAwaiterCallback;
			}
			poolVideoAwaiterCallback._continuation = continuation;
			return poolVideoAwaiterCallback2._runDelegate;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Run()
		{
			Action continuation = _continuation;
			_continuation = null;
			if (continuation != null)
			{
				pool.Enqueue(this);
				continuation();
			}
		}
	}
}
