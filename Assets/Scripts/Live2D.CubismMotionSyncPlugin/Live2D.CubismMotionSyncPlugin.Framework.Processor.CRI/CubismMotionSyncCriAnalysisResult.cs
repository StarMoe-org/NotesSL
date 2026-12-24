using UnityEngine;
using System;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.CubismMotionSyncPlugin.Plugins;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriAnalysisResult
	{
		private CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisResult AnalysisResult { get; set; }

		public IntPtr Address { get; private set; }

		public float[] Values { get; private set; }

		public unsafe void Create(CubismMotionSyncData.SerializableSetting setting)
		{
			int num = setting.CubismParameters.Length;
			void* values = (void*)CubismUnmanagedMemory.Allocate(Marshal.SizeOf(typeof(float)) * num, 16);
			Marshal.StructureToPtr(new CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisResult
			{
				Values = (float*)values,
				ValuesCount = num
			}, Address = CubismUnmanagedMemory.Allocate(Marshal.SizeOf(typeof(CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisResult)), 16), false);
			AnalysisResult = new CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisResult
			{
				Values = (float*)values,
				ValuesCount = num
			};
			Values = new float[num];
		}

		public unsafe void Delete()
		{
			CubismUnmanagedMemory.Deallocate((IntPtr)AnalysisResult.Values);
			CubismUnmanagedMemory.Deallocate(Address);
			Address = (nint)0;
			Values = null;
		}

		public unsafe void PullData()
		{
			float* source = ((CubismMotionSyncEngine_CRI.csmMotionSync_AnalysisResult*)(void*)Address)->Values;
			float[] values = Values;
			for (int i = 0; i < values.Length; i++)
			{
				values[i] = Mathf.Clamp(source[i], -1f, 1f);
			}
		}
	}
}
