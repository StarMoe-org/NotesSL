using System;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;

namespace Fwk.Utility
{
	public class UsingFlag
	{
		internal class ReusableDisposable : IDisposable
		{
			private readonly UsingFlag _flag;

			public ReusableDisposable(UsingFlag flag)
			{
				_flag = flag;
			}

			public void Dispose()
			{
				if (Interlocked.Decrement(ref Unsafe.As<AtomicInt, int>(ref _flag._count)) == 0)
				{
					_flag._isUse = false;
				}
			}
		}

		internal AtomicInt _count;

		private bool _isUse;

		internal readonly ReusableDisposable _reusableDisposable;

		public static implicit operator bool(UsingFlag? flag)
		{
			if (flag == null)
			{
				return false;
			}
			return flag._isUse;
		}

		public UsingFlag()
		{
			_reusableDisposable = new ReusableDisposable(this);
		}

		~UsingFlag()
		{
			_isUse = false;
		}

		[MustUseReturnValue]
		public IDisposable Use()
		{
			if (Interlocked.Increment(ref Unsafe.As<AtomicInt, int>(ref _count)) == 1)
			{
				_isUse = true;
			}
			return _reusableDisposable;
		}
	}
}
