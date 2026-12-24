using System;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;

namespace CriWare
{
	internal struct CriDurationMeasurementScope : IDisposable
	{
		private ProfilerMarker.AutoScope scope;

		public CriDurationMeasurementScope(string name)
		{
			this = default;
			IntPtr intPtr = ProfilerUnsafeUtility.CreateMarker(name, 1, MarkerFlags.Default, 0);
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				ProfilerUnsafeUtility.BeginSample(intPtr);
			}
			Unsafe.As<ProfilerMarker.AutoScope, Unity_Profiling_ProfilerMarker_AutoScope>(ref scope).m_Ptr = intPtr;
		}

		public void Dispose()
		{
			CriDurationMeasurementScope criDurationMeasurementScope = this;
			if ((ulong)(nuint)(nint)Unsafe.As<ProfilerMarker.AutoScope, Unity_Profiling_ProfilerMarker_AutoScope>(ref criDurationMeasurementScope.scope).m_Ptr != 0u)
			{
				ProfilerUnsafeUtility.EndSample(Unsafe.As<ProfilerMarker.AutoScope, Unity_Profiling_ProfilerMarker_AutoScope>(ref criDurationMeasurementScope.scope).m_Ptr);
			}
		}
	}
}
