using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Cam;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fwk.GameLoop
{
	public static class SoftwareReset
	{
		private static CancellationTokenSource s_resetCts = new CancellationTokenSource();

		public static bool IsExecuting { get; private set; }

		public static bool IsRequested { get; private set; }

		public static bool IsRequestedOrExecuting
		{
			get
			{
				if (IsRequested)
				{
					return true;
				}
				return IsExecuting;
			}
		}

		public static CancellationToken Token => s_resetCts.Token;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			IsExecuting = false;
			CancellationTokenSource cancellationTokenSource = s_resetCts;
			IsRequested = false;
			cancellationTokenSource.Dispose();
			s_resetCts = new CancellationTokenSource();
		}
	}
}
