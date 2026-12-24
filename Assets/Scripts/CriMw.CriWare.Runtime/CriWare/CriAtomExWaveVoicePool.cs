using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExWaveVoicePool : CriAtomExVoicePool
	{
		public struct Config
		{
			public uint identifier;

			public int numVoices;

			public PlayerConfig playerConfig;

			public bool isStreamingOnly;

			public int minChannels;
		}

		public CriAtomExWaveVoicePool(int numVoices, int maxChannels, int maxSamplingRate, bool streamingFlag, uint identifier = 0u)
		{
			_identifier = identifier;
			_numVoices = numVoices;
			_maxChannels = maxChannels;
			_maxSamplingRate = maxSamplingRate;
			Config config = new Config
			{
				identifier = identifier,
				numVoices = numVoices,
				playerConfig = 
				{
					maxChannels = maxChannels,
					maxSamplingRate = maxSamplingRate,
					streamingFlag = streamingFlag,
					soundRendererType = 2
				},
				minChannels = 1
			};
			if ((ulong)(nuint)(nint)(_handle = criAtomExVoicePool_AllocateWaveVoicePool(ref config, (nint)0, 0)) != 0u)
			{
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
				return;
			}
			throw new Exception("CriAtomExWaveVoicePool() failed.");
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExVoicePool_AllocateWaveVoicePool(ref Config config, IntPtr work, int work_size);
	}
}
