using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace CriWare
{
	public class CriFsWebInstaller : CriDisposable
	{
		public enum Status
		{
			Stop,
			Busy,
			Complete,
			Error
		}

		public enum Error
		{
			None,
			Timeout,
			Memory,
			LocalFs,
			DNS,
			Connection,
			SSL,
			HTTP,
			Internal
		}

		public struct StatusInfo
		{
			public Status status;

			public Error error;

			public int httpStatusCode;

			public long contentsSize;

			public long receivedSize;
		}

		internal IntPtr handle = (nint)0;

		public static bool isInitialized { get; private set; }

		~CriFsWebInstaller()
		{
			Dispose(disposing: false);
		}

		public override void Dispose()
		{
			Dispose(disposing: false);
			GC.SuppressFinalize(this);
		}

		public StatusInfo GetStatusInfo()
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				int num = criFsWebInstaller_GetStatusInfo(intPtr, out var status);
				return status;
			}
			return new StatusInfo
			{
				error = Error.Internal,
				httpStatusCode = -1,
				contentsSize = -1L
			};
		}

		public static void ExecuteMain()
		{
			criFsWebInstaller_ExecuteMain();
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if ((ulong)(nuint)(nint)handle == 0u)
			{
				return;
			}
			if (GetStatusInfo().status != Status.Stop)
			{
				IntPtr intPtr = handle;
				if ((ulong)(nuint)(nint)intPtr != 0u)
				{
					int num = criFsWebInstaller_Stop(intPtr);
				}
				while (true)
				{
					int num2 = criFsWebInstaller_ExecuteMain();
					if (GetStatusInfo().status == Status.Stop)
					{
						break;
					}
					Thread.Sleep(1);
				}
				int num3 = criFsWebInstaller_Destroy(handle);
				handle = (nint)0;
			}
			else
			{
				int num3 = criFsWebInstaller_Destroy(handle);
				handle = (nint)0;
			}
		}

		[DllImport("cri_ware_unity")]
		private static extern int criFsWebInstaller_ExecuteMain();

		[DllImport("cri_ware_unity")]
		private static extern int criFsWebInstaller_Destroy(IntPtr installer);

		[DllImport("cri_ware_unity")]
		private static extern int criFsWebInstaller_Stop(IntPtr installer);

		[DllImport("cri_ware_unity")]
		private static extern int criFsWebInstaller_GetStatusInfo(IntPtr installer, out StatusInfo status);
	}
}
