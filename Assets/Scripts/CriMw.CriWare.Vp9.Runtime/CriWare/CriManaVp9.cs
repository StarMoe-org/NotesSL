using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;

namespace CriWare
{
	public static class CriManaVp9
	{
		[Preserve]
		public static void SetupVp9Decoder()
		{
			if (CriManaPlugin.IsLibraryInitialized())
			{
				Debug.LogError("[CRIWARE][VP9] Mana library is already initialized.");
				return;
			}
			criVvp9_SetUserAllocator(criWareUnity_GetAllocateFunc(), criWareUnity_GetDeallocateFunc(), criManaUnity_GetAllocatorManager());
			criMvPly_AttachCodecInterface(9, criVvp9_GetInterface(), criVvp9_GetAlphaInterface());
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		private static void RegisterVp9DecoderSetup()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			CriManaPlugin.OnBeforeInitialize += SetupVp9Decoder;
#endif
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criWareUnity_GetAllocateFunc();

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criWareUnity_GetDeallocateFunc();

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criManaUnity_GetAllocatorManager();

		[DllImport("cri_ware_unity")]
		private static extern void criMvPly_AttachCodecInterface(int codec_type, IntPtr codec_if, IntPtr codecalpha_if);

		[DllImport("cri_mana_vpx")]
		private static extern void criVvp9_SetUserAllocator(IntPtr alloc_func, IntPtr free_func, IntPtr usr_obj);

		[DllImport("cri_mana_vpx")]
		private static extern IntPtr criVvp9_GetInterface();

		[DllImport("cri_mana_vpx")]
		private static extern IntPtr criVvp9_GetAlphaInterface();
	}
}
