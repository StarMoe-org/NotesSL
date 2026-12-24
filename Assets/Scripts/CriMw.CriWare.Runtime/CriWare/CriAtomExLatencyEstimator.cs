using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	[Obsolete("This feature is obsoleted. Estimation will not occur if SonicSYNC is enabled.")]
	public static class CriAtomExLatencyEstimator
	{
		public enum Status
		{
			Stop,
			Processing,
			Done,
			Error
		}

		public struct EstimatorInfo
		{
			public Status status;

			public uint estimated_latency;
		}

		public static void FinalizeModule()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			criAtomLatencyEstimator_Finalize_ANDROID();
#endif
		}

		public static EstimatorInfo GetCurrentInfo()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
#else
			return default;
#endif
		}

		[DllImport("cri_ware_unity")]
		private static extern void criAtomLatencyEstimator_Finalize_ANDROID();

		[DllImport("cri_ware_unity")]
		private static extern EstimatorInfo criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
	}
}
