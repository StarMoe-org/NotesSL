using System;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.CubismMotionSyncPlugin.Plugins;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriContext
	{
		public IntPtr Address { get; private set; }

		private IntPtr UnmanagedSampleArrayAddress { get; set; }

		private CubismUnmanagedFloatArrayView SamplesArray { get; set; }

		public void Create(CubismMotionSyncCriContextConfig contextConfig, CubismMotionSyncCriMappingInfoCollection mappingInfoCollection)
		{
			if ((ulong)(nuint)(nint)(Address = CubismMotionSyncEngine_CRI.CreateContext(contextConfig.Address, mappingInfoCollection.Address, mappingInfoCollection.Length)) == 0u)
			{
				Debug.LogError("[CubismMotionSyncCriContext.Create]: Failed to create context. Please verify .motionsync3.json data.");
			}
			SamplesArray = new CubismUnmanagedFloatArrayView((nint)0, 0);
		}

		public void Delete()
		{
			CubismMotionSyncEngine_CRI.DeleteContext(Address);
			CubismUnmanagedMemory.Deallocate(UnmanagedSampleArrayAddress);
			Address = (nint)0;
			UnmanagedSampleArrayAddress = (nint)0;
		}

		public unsafe bool Analyze(uint requireSampleCount, CubismMotionSyncCriAnalysisResult analysisResult, CubismMotionSyncCriAnalysisConfig analysisConfig, CubismMotionSyncCriAudioInput motionSyncAudioInput)
		{
			CubismUnmanagedFloatArrayView cubismUnmanagedFloatArrayView = SamplesArray;
			if (cubismUnmanagedFloatArrayView.Length < requireSampleCount)
			{
				if (cubismUnmanagedFloatArrayView.IsValid)
				{
					CubismUnmanagedMemory.Deallocate(UnmanagedSampleArrayAddress);
				}
				SamplesArray = new CubismUnmanagedFloatArrayView(UnmanagedSampleArrayAddress = CubismUnmanagedMemory.Allocate(Marshal.SizeOf(typeof(float)) * (int)requireSampleCount, 16), (int)requireSampleCount);
			}
			if (requireSampleCount != 0)
			{
				int num = 0;
				while (true)
				{
					SamplesArray[num] = motionSyncAudioInput.ReadSample();
					if (num + 1 >= requireSampleCount)
					{
						break;
					}
					num++;
				}
			}
			return CubismMotionSyncEngine_CRI.Analyze(Address, (float*)UnmanagedSampleArrayAddress, requireSampleCount, analysisResult.Address, analysisConfig.Address) != 0;
		}
	}
}
