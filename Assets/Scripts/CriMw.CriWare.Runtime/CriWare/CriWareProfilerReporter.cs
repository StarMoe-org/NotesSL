using System;
using System.Collections.Generic;

namespace CriWare
{
	internal class CriWareProfilerReporter
	{
		private List<CriWareMemoryReporter> memoryReporters;

		private CriWareMemoryReporter totalReporter;

		public CriWareProfilerReporter()
		{
			memoryReporters = new List<CriWareMemoryReporter>();
			CriWareMemoryReporter item = new CriWareMemoryReporter(null, () => CriAtomPlugin.isInitialized ? Common.GetAtomMemoryUsage() : 0u);
			memoryReporters.Add(item);
			CriWareMemoryReporter item2 = new CriWareMemoryReporter(null, () => CriManaPlugin.isInitialized ? Common.GetManaMemoryUsage() : 0u);
			memoryReporters.Add(item2);
			CriWareMemoryReporter item3 = new CriWareMemoryReporter(null, () => CriFsPlugin.isInitialized ? Common.GetFsMemoryUsage() : 0u);
			memoryReporters.Add(item3);
			totalReporter = new CriWareMemoryReporter(null, null);
		}

		public void UpdateMeasure()
		{
			List<CriWareMemoryReporter> list = memoryReporters;
			for (int num = 0; num < list.Count; num++)
			{
				uint num2 = list[num].UpdateValue();
				list = memoryReporters;
			}
			if (totalReporter == null)
			{
				throw new NullReferenceException();
			}
		}
	}
}
