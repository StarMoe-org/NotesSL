using System;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.CubismMotionSyncPlugin.Plugins;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriContextConfig
	{
		public IntPtr Address { get; private set; }

		public void Create(int sampleRate, int bitDepth)
		{
			Marshal.StructureToPtr(new CubismMotionSyncEngine_CRI.csmMotionSync_ContextConfig_CRI
			{
				SampleRato = sampleRate,
				BitDepth = bitDepth
			}, Address = CubismUnmanagedMemory.Allocate(Marshal.SizeOf(new CubismMotionSyncEngine_CRI.csmMotionSync_ContextConfig_CRI
			{
				SampleRato = sampleRate,
				BitDepth = bitDepth
			}), 16), false);
		}

		public void Delete()
		{
			CubismUnmanagedMemory.Deallocate(Address);
			Address = (nint)0;
		}
	}
}
