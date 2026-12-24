using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public abstract class CriAtomExVoicePool : CriDisposable
	{
		public struct PlayerConfig
		{
			public int maxChannels;

			public int maxSamplingRate;

			public bool streamingFlag;

			public int soundRendererType;

			public int decodeLatency;

			private IntPtr context;
		}

		private struct TimeStretchConfig
		{
			public int reserved;
		}

		private struct ExTimeStretchConfig
		{
			public int numDsp;

			public int maxChannels;

			public int maxSamplingRate;

			public TimeStretchConfig config;
		}

		protected IntPtr _handle = (nint)0;

		protected uint _identifier;

		protected int _numVoices;

		protected int _maxChannels;

		protected int _maxSamplingRate;

		public uint identifier => _identifier;

		public override void Dispose()
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr handle = _handle;
			if ((ulong)(nuint)(nint)handle != 0u)
			{
				criAtomExVoicePool_Free(handle);
				_handle = (nint)0;
			}
			GC.SuppressFinalize(this);
		}

		public void AttachDspTimeStretch()
		{
			IntPtr handle = _handle;
			if ((ulong)(nuint)(nint)handle != 0u)
			{
				int numDsp = _numVoices;
				int num = _maxChannels;
				int num2 = _maxSamplingRate;
				ExTimeStretchConfig config = new ExTimeStretchConfig
				{
					numDsp = numDsp,
					maxChannels = num,
					maxSamplingRate = num2
				};
				criAtomExVoicePool_AttachDspTimeStretch(handle, ref config, (nint)0, 0);
			}
		}

		~CriAtomExVoicePool()
		{
			Dispose();
		}

		[DllImport("cri_ware_unity")]
		public static extern void criAtomExVoicePool_Free(IntPtr pool);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExVoicePool_AttachDspTimeStretch(IntPtr pool, ref ExTimeStretchConfig config, IntPtr work, int work_size);
	}
}
