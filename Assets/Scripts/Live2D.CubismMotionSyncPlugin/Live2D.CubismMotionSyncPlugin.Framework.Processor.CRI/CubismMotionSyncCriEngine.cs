using Live2D.CubismMotionSyncPlugin.Plugins;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public static class CubismMotionSyncCriEngine
	{
		public static bool IsInitialized => ReferenceCount > 0;

		private static int ReferenceCount { get; set; }

		public static void InitializeEngine()
		{
			int num = ReferenceCount;
			if (num < 1)
			{
				if (CubismMotionSyncEngine_CRI.InitializeEngine((nint)0) == 0)
				{
					Debug.LogError("[CubismMotionSyncCriProcessor.InitializeEngine] Failed to initialize Engine.");
					return;
				}
				num = ReferenceCount;
			}
			ReferenceCount = num + 1;
		}

		public static void DisposeEngine()
		{
			int num = ReferenceCount;
			if (num >= 1)
			{
				if (num == 1)
				{
					CubismMotionSyncEngine_CRI.DisposeEngine();
				}
				ReferenceCount += -1;
			}
		}
	}
}
