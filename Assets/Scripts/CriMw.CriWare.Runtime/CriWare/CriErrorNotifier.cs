using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;

namespace CriWare
{
	public static class CriErrorNotifier
	{
		public delegate void Callback(string message);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void ErrorCallbackFunc(IntPtr errmsgPtr, uint p1, uint p2, IntPtr parray);

		private static class NativeMethod
		{
			[DllImport("cri_ware_unity")]
			internal static extern void criErr_SetCallback(ErrorCallbackFunc callback);

			[DllImport("cri_ware_unity")]
			internal static extern void criErr_SetCallback(IntPtr callback);

			[DllImport("cri_ware_unity")]
			internal static extern IntPtr criErr_ConvertIdToMessage(IntPtr errmsgPtr, uint p1, uint p2);
		}

		private static object objectLock;

		private static event Callback _onCallbackThreadUnsafe;

		public static event Callback OnCallbackThreadUnsafe
		{
			add
			{
				object obj = objectLock;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					Monitor.Enter(obj, ref lockTaken);
					if (CriErrorNotifier._onCallbackThreadUnsafe == null || CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList().Length == 0)
					{
						NativeMethod.criErr_SetCallback(null);
						NativeMethod.criErr_SetCallback(ErrorCallbackFromNative);
					}
					_onCallbackThreadUnsafe += value;
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			remove
			{
				object obj = objectLock;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					Monitor.Enter(obj, ref lockTaken);
					_onCallbackThreadUnsafe -= value;
					if (CriErrorNotifier._onCallbackThreadUnsafe != null)
					{
						if (CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList().Length == 0)
						{
							NativeMethod.criErr_SetCallback(null);
						}
					}
					else
					{
						NativeMethod.criErr_SetCallback(null);
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
		}

		public static bool IsRegistered(Callback target)
		{
			bool flag;
			if (CriErrorNotifier._onCallbackThreadUnsafe != null)
			{
				Delegate[] invocationList = CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList();
				if (invocationList.Length < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					while (true)
					{
						Delegate obj = invocationList[(nint)num];
						if (obj is not null && !(obj is Callback))
						{
							throw new InvalidCastException();
						}
						flag = obj as Callback == target;
						if (flag || num + 1L >= invocationList.Length)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public static void CallEvent(string message)
		{
			if (CriErrorNotifier._onCallbackThreadUnsafe != null)
			{
				CriErrorNotifier._onCallbackThreadUnsafe(message);
			}
		}

		public static void SetCallbackNative(IntPtr errorCallback)
		{
			NativeMethod.criErr_SetCallback(errorCallback);
		}

		internal static void SetCallbackNative(ErrorCallbackFunc errorCallback)
		{
			NativeMethod.criErr_SetCallback(errorCallback);
		}

		internal static ErrorCallbackFunc GetManagedPluginFunc()
		{
			return ErrorCallbackFromNative;
		}

		[MonoPInvokeCallback(typeof(ErrorCallbackFunc))]
		private static void ErrorCallbackFromNative(IntPtr errmsgPtr, uint p1, uint p2, IntPtr parray)
		{
			CallEvent(Marshal.PtrToStringAnsi(NativeMethod.criErr_ConvertIdToMessage(errmsgPtr, p1, p2)));
		}

		static CriErrorNotifier()
		{
			CriErrorNotifier._onCallbackThreadUnsafe = null;
			objectLock = new object();
		}
	}
}
