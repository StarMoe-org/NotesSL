using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2CS;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Generic
{
	public static class AppLogger
	{
		private static DeviceLogRecorder _recorder = null;

		public static IDisposable DeferRecordWrites()
		{
			IDisposable disposable = _recorder?.DeferWrites();
			if (disposable == null)
			{
				disposable = (Disposables.EmptyDisposable)Disposables.Empty;
			}
			return disposable;
		}
	}
}
