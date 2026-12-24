using System;
using Unity.Profiling;

namespace CriWare
{
	internal class CriWareMemoryReporter
	{
		private ProfilerCounterValue<uint> profilerCounter;

		private Func<uint> updateFunc;

		public CriWareMemoryReporter(string profilerLabel, Func<uint> profileUpdateFunc)
		{
			ProfilerCategory memory = ProfilerCategory.Memory;
			updateFunc = profileUpdateFunc;
			profilerCounter = default;
		}

		public uint UpdateValue()
		{
			Func<uint> func = updateFunc;
			if (func != null)
			{
				uint num = func();
			}
			return 0u;
		}
	}
}
