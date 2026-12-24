using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public static class CriFsPlugin
	{
		private static int initializationCount = 0;

		private static bool isConfigured = false;

		public static int defaultInstallBufferSize = 4194304;

		public static int installBufferSize = 4194304;

		public static bool isInitialized => initializationCount > 0;

		public static void SetConfigParameters(int num_loaders, int num_binders, int num_installers, int argInstallBufferSize, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check)
		{
			CRIWARE654CC57F(num_loaders, num_binders, num_installers, max_path, minimize_file_descriptor_usage, enable_crc_check);
			installBufferSize = argInstallBufferSize;
			isConfigured = true;
		}

		public static void SetConfigAdditionalParameters_ANDROID(int device_read_bps)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			criFsUnity_SetConfigAdditionalParameters_ANDROID(device_read_bps);
#endif
		}

		public static void InitializeLibrary()
		{
			bool flag = Common.CheckBinaryVersionCompatibility();
			int num = initializationCount;
			initializationCount = num + 1;
			if (num != 0)
			{
				return;
			}
			if (IsLibraryInitialized())
			{
				FinalizeLibrary();
				initializationCount = 1;
			}
			if (!isConfigured)
			{
				Debug.Log("[CRIWARE] FileSystem initialization parameters are not configured. Initializes FileSystem by default parameters.");
			}
			CRIWAREC010932C();
#if UNITY_ANDROID && !UNITY_EDITOR
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			criFs_EnableAssetsAccess_ANDROID((nint)0, androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity").GetRawObject());
#endif
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARE4328D06D();
		}

		public static void FinalizeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + -1;
			if (num + -1 < 0)
			{
				initializationCount = 0;
				if (!IsLibraryInitialized())
				{
					return;
				}
			}
			if (initializationCount == 0)
			{
				CriFsServer.DestroyInstance();
				installBufferSize = defaultInstallBufferSize;
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Fs);
				CRIWARE29607963();
#if UNITY_ANDROID && !UNITY_EDITOR
				criFs_DisableAssetsAccess_ANDROID();
#endif
			}
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE654CC57F)]
		private static extern void CRIWARE654CC57F(int num_loaders, int num_binders, int num_installers, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREC010932C)]
		private static extern void CRIWAREC010932C();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4328D06D)]
		public static extern bool CRIWARE4328D06D();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE29607963)]
		private static extern void CRIWARE29607963();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE2A04260D)]
		public static extern uint CRIWARE2A04260D();

		[DllImport("cri_ware_unity")]
		private static extern void criFsUnity_SetConfigAdditionalParameters_ANDROID(int device_read_bps);

		[DllImport("cri_ware_unity")]
		private static extern void criFs_EnableAssetsAccess_ANDROID(IntPtr javaVM, IntPtr staticActivityContext);

		[DllImport("cri_ware_unity")]
		private static extern void criFs_DisableAssetsAccess_ANDROID();
	}
}
