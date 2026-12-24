using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Diagnostics;

namespace CriWare
{
	[AddComponentMenu("CRIWARE/Error Handler")]
	public class CriWareErrorHandler : CriMonoBehaviour
	{
		public delegate void Callback(string message);

		private static class NativeMethod
		{
			[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE9AB44364)]
			internal static extern IntPtr CRIWARE9AB44364();
		}

		public bool enableDebugPrintOnTerminal;

		public bool enableForceCrashOnError;

		public bool dontDestroyOnLoad = true;

		public static readonly string logPrefix = "[CRIWARE]";

		[Obsolete("CriWareErrorHandler.callback is deprecated. Use CriWareErrorHandler.OnCallback event", false)]
		public static Callback callback;

		public uint messageBufferCounts = 8u;

		private ConcurrentQueue<string> unThreadSafeMessages = new ConcurrentQueue<string>();

		private static bool _enableDebugPrintOnTerminal;

		private static int initializationCount;

		private static event Callback _onCallback;

		private void Awake()
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num != 0)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
			if (!CriErrorNotifier.IsRegistered(HandleMessage))
			{
				CriErrorNotifier.OnCallbackThreadUnsafe += HandleMessage;
			}
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(transform.gameObject);
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			_enableDebugPrintOnTerminal = enableDebugPrintOnTerminal;
			RegisterErrorCallback();
			if (!CriErrorNotifier.IsRegistered(HandleMessage))
			{
				CriErrorNotifier.OnCallbackThreadUnsafe += HandleMessage;
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (CriErrorNotifier.IsRegistered(HandleMessage))
			{
				CriErrorNotifier.OnCallbackThreadUnsafe -= HandleMessage;
			}
		}

		public override void CriInternalUpdate()
		{
			DequeueErrorMessages();
		}

		public override void CriInternalLateUpdate()
		{
		}

		private void OnDestroy()
		{
			int num = initializationCount;
			initializationCount = num + -1;
			if (num == 1)
			{
				if (CriErrorNotifier.IsRegistered(HandleMessage))
				{
					CriErrorNotifier.OnCallbackThreadUnsafe -= HandleMessage;
				}
				CriErrorNotifier.SetCallbackNative((nint)0);
			}
		}

		private static bool IsEnableNativePrintMessageFunc()
		{
			if (!Application.isEditor)
			{
				if (CriWareErrorHandler._onCallback != null)
				{
					return false;
				}
				if (callback != null)
				{
					return false;
				}
				return _enableDebugPrintOnTerminal;
			}
			return false;
		}

		private static void RegisterErrorCallback()
		{
			if (IsEnableNativePrintMessageFunc())
			{
				CriErrorNotifier.SetCallbackNative((nint)0);
				CriErrorNotifier.SetCallbackNative(NativeMethod.CRIWARE9AB44364());
			}
			else
			{
				CriErrorNotifier.SetCallbackNative((nint)0);
				CriErrorNotifier.SetCallbackNative(CriErrorNotifier.GetManagedPluginFunc());
			}
		}

		private void DequeueErrorMessages()
		{
			ConcurrentQueue<string> concurrentQueue = unThreadSafeMessages;
			while (concurrentQueue.Count != 0)
			{
				if (unThreadSafeMessages.TryDequeue(out var result))
				{
					if (CriWareErrorHandler._onCallback != null)
					{
						CriWareErrorHandler._onCallback(result);
					}
					if (callback != null)
					{
						callback(result);
					}
				}
				concurrentQueue = unThreadSafeMessages;
			}
		}

		private void HandleMessage(string errmsg)
		{
			if (errmsg == null)
			{
				return;
			}
			if (CriWareErrorHandler._onCallback == null)
			{
				if (callback != null)
				{
					unThreadSafeMessages.Enqueue(errmsg);
				}
				else
				{
					OutputDefaultLog(errmsg);
				}
			}
			else
			{
				unThreadSafeMessages.Enqueue(errmsg);
			}
			if (enableForceCrashOnError)
			{
				Utils.ForceCrash(ForcedCrashCategory.Abort);
			}
		}

		private static void OutputDefaultLog(string errmsg)
		{
			if (errmsg.StartsWith("E"))
			{
				Debug.LogError(logPrefix + " Error:" + errmsg);
			}
			else if (errmsg.StartsWith("W"))
			{
				Debug.LogWarning(logPrefix + " Warning:" + errmsg);
			}
			else
			{
				Debug.Log(logPrefix + errmsg);
			}
		}

		static CriWareErrorHandler()
		{
			CriWareErrorHandler._onCallback = null;
			callback = null;
			_enableDebugPrintOnTerminal = false;
			initializationCount = 0;
		}
	}
}
