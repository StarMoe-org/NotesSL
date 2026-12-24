using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriLipsAtomPlugin
	{
		private static int initializationCount;

#if !UNITY_ANDROID || UNITY_EDITOR
		private static bool s_desktopInitialized;
#endif

		public static void InitializeLibrary(uint maxHandles = 8u)
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num == 0)
			{
				if (criLipsAtomUnity_IsInitialized())
				{
					FinalizeLibrary();
					initializationCount = 1;
				}
				CriAtomPlugin.InitializeLibrary();
				CriLipsPlugin.InitializeLibrary();
				criLipsAtom_SetExternalBridgeInterface(criAtomEx_GetLipsAtomBridgeInterface(), criBase_GetLipsBaseBridgeInterface());
				criLipsAtomUnity_Initialize(maxHandles);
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
				if (!criLipsAtomUnity_IsInitialized() || initializationCount != 0)
				{
					return;
				}
			}
			CriDisposableObjectManager.DisposeAll(CriDisposableObjectManager.ModuleType.Lips);
			criLipsAtomUnity_Finalize();
			CriAtomPlugin.FinalizeLibrary();
		}

		public static bool IsAnalyzerAttachedToPlayer(CriLipsAtomAnalyzer analyzer)
		{
			return criLipsAtom_IsAnalyzerAttachedToPlayer(analyzer.nativeHandle) != 0;
		}

		public static void DetachAnalyzerFromPlayer(CriAtomExPlayer player, CriLipsAtomAnalyzer analyzer)
		{
			if (player != null && player.isAvailable)
			{
				if (analyzer != null)
				{
					IntPtr nativeHandle = analyzer.nativeHandle;
					if ((ulong)(nuint)(nint)nativeHandle != 0u)
					{
						criLipsAtom_DetachAnalyzerFromPlayer(player.nativeHandle, nativeHandle);
					}
				}
			}
			else if (analyzer != null)
			{
				IntPtr nativeHandle2 = analyzer.nativeHandle;
				if ((ulong)(nuint)(nint)nativeHandle2 != 0u)
				{
					criLipsAtom_DetachAnalyzerFromInvalidPlayer(nativeHandle2);
				}
			}
		}

		public static void DetachAnalyzerFromInvalidPlayer(CriLipsAtomAnalyzer analyzer)
		{
			if (analyzer != null)
			{
				IntPtr nativeHandle = analyzer.nativeHandle;
				if ((ulong)(nuint)(nint)nativeHandle != 0u)
				{
					criLipsAtom_DetachAnalyzerFromInvalidPlayer(nativeHandle);
				}
			}
		}

		public static bool IsLibraryInitialized()
		{
			return criLipsAtomUnity_IsInitialized();
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtom_SetExternalBridgeInterface(IntPtr atom_bridge, IntPtr base_bridge);
#else
		private static void criLipsAtom_SetExternalBridgeInterface(IntPtr atom_bridge, IntPtr base_bridge){ }
#endif

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomEx_GetLipsAtomBridgeInterface();

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criBase_GetLipsBaseBridgeInterface();

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtomUnity_Initialize(uint maxHandles);
#else
		private static void criLipsAtomUnity_Initialize(uint maxHandles){ s_desktopInitialized = true; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern bool criLipsAtomUnity_IsInitialized();
#else
		private static bool criLipsAtomUnity_IsInitialized(){ return s_desktopInitialized; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtomUnity_Finalize();
#else
		private static void criLipsAtomUnity_Finalize(){ s_desktopInitialized = false; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern int criLipsAtom_IsAnalyzerAttachedToPlayer(IntPtr analyzer);
#else
		private static int criLipsAtom_IsAnalyzerAttachedToPlayer(IntPtr analyzer){ return default; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtom_DetachAnalyzerFromPlayer(IntPtr player, IntPtr analyzer);
#else
		private static void criLipsAtom_DetachAnalyzerFromPlayer(IntPtr player, IntPtr analyzer){ }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtom_DetachAnalyzerFromInvalidPlayer(IntPtr analyzer);
#else
		private static void criLipsAtom_DetachAnalyzerFromInvalidPlayer(IntPtr analyzer){ }
#endif
	}
}
