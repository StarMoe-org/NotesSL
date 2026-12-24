using System;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.CubismMotionSyncPlugin.Plugins;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriAnalysisConfig
	{
		internal CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisConfig_CRI _Config;

		public IntPtr Address { get; private set; }

		public void Create(CubismMotionSyncData.SerializableSetting setting)
		{
			_Config = new CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisConfig_CRI
			{
				BlendRatio = setting.PostProcessing.BlendRatio,
				Smoothing = setting.PostProcessing.Smoothing,
				AudioLevelEffectRatio = setting.EmphasisLevel
			};
			IntPtr intPtr = CubismUnmanagedMemory.Allocate(Marshal.SizeOf(typeof(CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisConfig_CRI)), 16);
			CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisConfig_CRI config = _Config;
			Address = intPtr;
			Marshal.StructureToPtr(config, intPtr, false);
		}

		public unsafe void CommitChanges()
		{
			void* ptr = (void*)Address;
			if ((ulong)ptr == null)
			{
				throw new NullReferenceException();
			}
			float blendRatio = _Config.BlendRatio;
			int smoothing = _Config.Smoothing;
			*(float*)ptr = blendRatio;
			float audioLevelEffectRatio = _Config.AudioLevelEffectRatio;
			((byte*)ptr)[8L] = (byte)(BitConverter.SingleToInt32Bits(audioLevelEffectRatio) & 0xFF);
			((byte*)ptr)[9L] = (byte)(((uint)BitConverter.SingleToInt32Bits(audioLevelEffectRatio) >> 8) & 0xFF);
			((byte*)ptr)[10L] = (byte)(((uint)BitConverter.SingleToInt32Bits(audioLevelEffectRatio) >> 16) & 0xFF);
			((byte*)ptr)[11L] = (byte)((uint)BitConverter.SingleToInt32Bits(audioLevelEffectRatio) >> 24);
			int smoothing2 = _Config.Smoothing;
			((byte*)ptr)[4L] = (byte)(smoothing2 & 0xFF);
			((byte*)ptr)[5L] = (byte)(((uint)smoothing2 >> 8) & 0xFF);
			((byte*)ptr)[6L] = (byte)(((uint)smoothing2 >> 16) & 0xFF);
			((byte*)ptr)[7L] = (byte)((uint)smoothing2 >> 24);
		}

		public void Delete()
		{
			CubismUnmanagedMemory.Deallocate(Address);
			Address = (nint)0;
		}
	}
}
