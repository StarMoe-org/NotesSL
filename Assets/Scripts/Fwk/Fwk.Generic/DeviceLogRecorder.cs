using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Fwk.Generic
{
	internal sealed class DeviceLogRecorder
	{
		private readonly AutoResetEvent _wakeUp = new AutoResetEvent(initialState: false);

		private int _deferCount;

		internal IDisposable DeferWrites()
		{
			int num = Interlocked.Increment(ref _deferCount);
			return new DisposableAction(() =>
			{
				int num2 = Interlocked.Decrement(ref _deferCount);
				_wakeUp.Set();
			});
		}
	}
}
