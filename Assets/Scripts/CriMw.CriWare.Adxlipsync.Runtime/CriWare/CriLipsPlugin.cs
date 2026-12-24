using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriLipsPlugin
	{
		private static int initializationCount;

#if !UNITY_ANDROID || UNITY_EDITOR
		private static bool s_desktopInitialized;
#endif

		public static void InitializeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num == 0)
			{
				if (criLipsUnity_IsInitialized())
				{
					FinalizeLibrary();
					initializationCount = 1;
				}
				criLipsUnity_Initialize();
			}
		}

		public static void FinalizeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + -1;
			if (num + -1 >= 0)
			{
				if (num + -1 != 0)
				{
					return;
				}
			}
			else
			{
				initializationCount = 0;
				if (!criLipsUnity_IsInitialized() || initializationCount != 0)
				{
					return;
				}
			}
			CriDisposableObjectManager.DisposeAll(CriDisposableObjectManager.ModuleType.Lips);
			criLipsUnity_Finalize();
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		internal static extern void criLipsUnity_Initialize();
#else
		internal static void criLipsUnity_Initialize(){ s_desktopInitialized = true; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		internal static extern void criLipsUnity_Finalize();
#else
		internal static void criLipsUnity_Finalize(){ s_desktopInitialized = false; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		internal static extern bool criLipsUnity_IsInitialized();
#else
		internal static bool criLipsUnity_IsInitialized(){ return s_desktopInitialized; }
#endif
	}
}
