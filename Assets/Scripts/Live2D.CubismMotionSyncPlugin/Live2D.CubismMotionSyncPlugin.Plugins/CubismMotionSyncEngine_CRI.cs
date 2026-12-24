using System;
using System.Runtime.InteropServices;

namespace Live2D.CubismMotionSyncPlugin.Plugins
{
	public static class CubismMotionSyncEngine_CRI
	{
		public struct csmMotionSync_ContextConfig_CRI
		{
			public int SampleRato;

			public int BitDepth;
		}

		public struct csmMotionSync_AnalysisConfig_CRI
		{
			public float BlendRatio;

			public int Smoothing;

			public float AudioLevelEffectRatio;
		}

		public struct csmMotionSync_AnalysisResult
		{
			public unsafe float* Values;

			public int ValuesCount;

			public uint ProcessedSampleCount;
		}

		public struct csmMotionSync_MappingInfo
		{
			public unsafe char* AudioParameterId;

			public unsafe char** ModelParameterIds;

			public unsafe float* ModelParameterValues;

			public uint ModelParameterCount;

			public float Scale;

			public int Enabled;
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_InitializeEngine")]
		public static extern int InitializeEngine(IntPtr engineConfiguration);
#else
		public static int InitializeEngine(IntPtr engineConfiguration){ return default; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_DisposeEngine")]
		public static extern void DisposeEngine();
#else
		public static void DisposeEngine(){ }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_CreateContext")]
		public static extern IntPtr CreateContext(IntPtr contextConfiguration, IntPtr mappingInformations, int mappingInformationCount);
#else
		public static IntPtr CreateContext(IntPtr contextConfiguration, IntPtr mappingInformations, int mappingInformationCount){ return (IntPtr)1; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_DeleteContext")]
		public static extern void DeleteContext(IntPtr context);
#else
		public static void DeleteContext(IntPtr context){ }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_GetRequireSampleCount")]
		public static extern uint GetRequireSampleCount(IntPtr context);
#else
		public static uint GetRequireSampleCount(IntPtr context){ return default; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("Live2DCubismMotionSyncEngine_CRI", EntryPoint = "csmMotionSync_Analyze")]
		public unsafe static extern int Analyze(IntPtr context, float* samples, uint sampleCount, IntPtr analysisResult, IntPtr engineConfiguration);
#else
		public unsafe static int Analyze(IntPtr context, float* samples, uint sampleCount, IntPtr analysisResult, IntPtr engineConfiguration){ return default; }
#endif
	}
}
