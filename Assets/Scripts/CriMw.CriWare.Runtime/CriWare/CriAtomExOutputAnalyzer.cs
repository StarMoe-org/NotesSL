using System;
using System.Runtime.InteropServices;
using AOT;

namespace CriWare
{
	public class CriAtomExOutputAnalyzer : CriDisposable
	{
		public delegate void PcmCaptureCallback(float[] dataL, float[] dataR, int numChannels, int numData);

		public struct Config
		{
			public bool enableLevelmeter;

			public bool enableSpectrumAnalyzer;

			public bool enablePcmCapture;

			public bool enablePcmCaptureCallback;

			public int numSpectrumAnalyzerBands;

			public int numCapturedPcmSamples;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		protected delegate void InternalPcmCaptureCallback(IntPtr dataL, IntPtr dataR, int numChannels, int numData);

		protected IntPtr handle = (nint)0;

		protected CriAtomExPlayer player;

		protected string busName;

		protected int numBands = 8;

		protected int numCapturedPcmSamples = 4096;

		protected PcmCaptureCallback userPcmCaptureCallback;

		protected float[] dataL;

		protected float[] dataR;

		protected static IntPtr InternalCallbackFunctionPointer = (nint)0;

		protected static InternalPcmCaptureCallback DelegateObject;

		protected static float[] DataL;

		protected static float[] DataR;

		protected static PcmCaptureCallback UserPcmCaptureCallback = null;

		public CriAtomExOutputAnalyzer(Config config)
		{
			InitializeWithConfig(config);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
		}

		protected void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if ((ulong)(nuint)(nint)handle != 0u)
			{
				DetachExPlayer();
				DetachDspBus();
				criAtomExOutputAnalyzer_Destroy(handle);
				handle = (nint)0;
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		public void DetachExPlayer()
		{
			CriAtomExPlayer criAtomExPlayer = player;
			if (criAtomExPlayer == null)
			{
				return;
			}
			IntPtr intPtr = criAtomExPlayer.nativeHandle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				IntPtr intPtr2 = handle;
				if ((ulong)(nuint)(nint)intPtr2 != 0u)
				{
					criAtomExOutputAnalyzer_DetachExPlayer(intPtr2, intPtr);
					player = null;
				}
			}
		}

		public void DetachDspBus()
		{
			string text = busName;
			if (text != null)
			{
				IntPtr intPtr = handle;
				if ((ulong)(nuint)(nint)intPtr != 0u)
				{
					criAtomExOutputAnalyzer_DetachDspBusByName(intPtr, text);
					busName = null;
				}
			}
		}

		public float GetRms(int channel)
		{
			CriAtomExPlayer criAtomExPlayer = player;
			if (criAtomExPlayer != null)
			{
				if ((ulong)(nuint)(nint)handle != 0u)
				{
					if (criAtomExPlayer.GetStatus() == CriAtomExPlayer.Status.Playing)
					{
						return criAtomExOutputAnalyzer_GetRms(handle, channel);
					}
					if (player.GetStatus() == CriAtomExPlayer.Status.Prep)
					{
						return criAtomExOutputAnalyzer_GetRms(handle, channel);
					}
				}
				return 0f;
			}
			if (busName == null)
			{
				return 0f;
			}
			if ((ulong)(nuint)(nint)handle == 0u)
			{
				return 0f;
			}
			return criAtomExOutputAnalyzer_GetRms(handle, channel);
		}

		public void GetPcmData(ref float[] data, int ch)
		{
			if (player == null && busName == null)
			{
				return;
			}
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr == 0u)
			{
				return;
			}
			float[] array = data;
			int num = numCapturedPcmSamples;
			if (array != null)
			{
				if (num > array.Length)
				{
					data = new float[num];
					intPtr = handle;
				}
			}
			else
			{
				data = new float[num];
				intPtr = handle;
			}
			IntPtr intPtr2 = criAtomExOutputAnalyzer_GetPcmData(intPtr, ch);
			if ((ulong)(nuint)(nint)intPtr2 != 0u)
			{
				Marshal.Copy(intPtr2, data, 0, numCapturedPcmSamples);
			}
		}

		public void SetPcmCaptureCallback(PcmCaptureCallback callback)
		{
			userPcmCaptureCallback = callback;
		}

		public void ExecutePcmCaptureCallback()
		{
			if ((ulong)(nuint)(nint)InternalCallbackFunctionPointer == 0u)
			{
				DelegateObject = Callback;
				InternalCallbackFunctionPointer = Marshal.GetFunctionPointerForDelegate(DelegateObject);
			}
			UserPcmCaptureCallback = userPcmCaptureCallback;
			DataL = dataL;
			DataR = dataR;
			criAtomExOutputAnalyzer_ExecuteQueuedPcmCapturerCallbacks(handle, InternalCallbackFunctionPointer);
			UserPcmCaptureCallback = null;
			DataL = null;
			DataR = null;
		}

		~CriAtomExOutputAnalyzer()
		{
			Dispose(disposing: false);
		}

		protected void InitializeWithConfig(Config config)
		{
			Config config2 = config;
			if ((ulong)(nuint)(nint)(handle = criAtomExOutputAnalyzer_Create(ref config2)) != 0u)
			{
				numBands = config.numSpectrumAnalyzerBands;
				numCapturedPcmSamples = config.numCapturedPcmSamples;
				if (config.enablePcmCaptureCallback && dataL == null)
				{
					dataL = new float[512];
					dataR = new float[512];
				}
				return;
			}
			throw new Exception("criAtomExOutputAnalyzer_Create() failed.");
		}

		[MonoPInvokeCallback(typeof(InternalPcmCaptureCallback))]
		private static void Callback(IntPtr ptrL, IntPtr ptrR, int numChannels, int numData)
		{
			if (DataL != null)
			{
				Marshal.Copy(ptrL, DataL, 0, numData);
				if (numChannels >= 2)
				{
					Marshal.Copy(ptrR, DataR, 0, numData);
				}
				if (UserPcmCaptureCallback != null)
				{
					UserPcmCaptureCallback(DataL, DataR, numChannels, numData);
				}
			}
		}

		[DllImport("cri_ware_unity")]
		protected static extern IntPtr criAtomExOutputAnalyzer_Create([In] ref Config config);

		[DllImport("cri_ware_unity")]
		protected static extern void criAtomExOutputAnalyzer_Destroy(IntPtr analyzer);

		[DllImport("cri_ware_unity")]
		protected static extern void criAtomExOutputAnalyzer_DetachExPlayer(IntPtr analyzer, IntPtr player);

		[DllImport("cri_ware_unity")]
		protected static extern void criAtomExOutputAnalyzer_DetachDspBusByName(IntPtr analyzer, string busName);

		[DllImport("cri_ware_unity")]
		protected static extern float criAtomExOutputAnalyzer_GetRms(IntPtr analyzer, int channel);

		[DllImport("cri_ware_unity")]
		protected static extern IntPtr criAtomExOutputAnalyzer_GetPcmData(IntPtr analyzer, int ch);

		[DllImport("cri_ware_unity")]
		protected static extern void criAtomExOutputAnalyzer_ExecuteQueuedPcmCapturerCallbacks(IntPtr analyzer, IntPtr callback);
	}
}
