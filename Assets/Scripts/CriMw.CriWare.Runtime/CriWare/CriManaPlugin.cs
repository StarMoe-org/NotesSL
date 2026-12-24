using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CriWare.CriMana;
using CriWare.CriMana.Detail;
using UnityEngine;
using UnityEngine.Rendering;

namespace CriWare
{
	public class CriManaPlugin
	{
		private static int initializationCount = 0;

		private static bool isConfigured = false;

		private static bool enabledMultithreadedRendering = false;

		public static int renderingEventOffset = 1129775104;

		public static bool isInitialized => initializationCount > 0;

		public static event Action OnBeforeInitialize;

		public static event Action OnInitialized;

		public static event Action OnBeforeFinalize;

		public static event Action OnFinalized;

		public static void SetConfigParameters(bool graphicsMultiThreaded, int num_decoders, int max_num_of_entries)
		{
			GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
			int offset = renderingEventOffset;
			enabledMultithreadedRendering = graphicsMultiThreaded;
			Common.criWareUnity_SetRenderingEventOffsetForMana(offset);
			CRIWARE6045EC0B((int)graphicsDeviceType, enabledMultithreadedRendering, num_decoders, max_num_of_entries);
			isConfigured = true;
		}

		public static void SetConfigAdditonalParameters_ANDROID(bool enable_buffer_output_for_h264, bool enable_buffer_output_for_vp9)
		{
#if !UNITY_ANDROID || UNITY_EDITOR
			return;
#else
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
			if (androidJavaClass.GetStatic<int>("SDK_INT") >= 16)
			{
				criManaUnity_SetConfigAdditionalParameters_ANDROID(enable_buffer_output_for_h264, enable_buffer_output_for_vp9);
			}
#endif
		}

		public static void InitializeLibrary()
		{
			bool flag = Common.CheckBinaryVersionCompatibility();
			int num = initializationCount;
			initializationCount = num + 1;
			if (num == 0)
			{
				if (IsLibraryInitialized())
				{
					FinalizeLibrary();
					initializationCount = 1;
				}
				if (!isConfigured)
				{
					Debug.Log("[CRIWARE] Mana initialization parameters are not configured. Initializes Mana by default parameters.");
				}
				CriFsPlugin.InitializeLibrary();
				CriAtomPlugin.InitializeLibrary();
				CriManaPlugin.OnBeforeInitialize?.Invoke();
				CRIWAREB233CBAE();
				CriManaPlugin.OnInitialized?.Invoke();
				CriManaPlugin.OnInitialized = null;
				AutoResisterRendererResourceFactories.InvokeAutoRegister();
			}
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWAREC9ADBF64();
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
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Mana);
				CriManaPlugin.OnBeforeFinalize?.Invoke();
				CRIWARE0AD48CD8();
				CriManaPlugin.OnFinalized?.Invoke();
				CriManaPlugin.OnFinalized = null;
				RendererResourceFactory.DisposeAllFactories();
				CriAtomPlugin.FinalizeLibrary();
				CriFsPlugin.FinalizeLibrary();
			}
		}

		public static void SetDecodeThreadPriorityAndroidExperimental(int prio)
		{
			criManaUnity_SetDecodeThreadPriority_ANDROID(prio);
		}

		public static void UseStreamerManager(bool flag)
		{
			criMana_UseStreamerManager(flag);
		}

		public static uint GetPrimeBufferAlignmentSize()
		{
			return CRIWARED6F854D3();
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE6045EC0B)]
		private static extern void CRIWARE6045EC0B(int graphics_api, bool graphics_multi_threaded, int num_decoders, int num_of_max_entries);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREB233CBAE)]
		private static extern void CRIWAREB233CBAE();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREC9ADBF64)]
		public static extern bool CRIWAREC9ADBF64();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE0AD48CD8)]
		private static extern void CRIWARE0AD48CD8();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARED6F854D3)]
		private static extern uint CRIWARED6F854D3();

		[DllImport("cri_ware_unity")]
		public static extern void criMana_UseStreamerManager(bool flag);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE45BE1C3D)]
		public static extern uint CRIWARE45BE1C3D();

		[DllImport("cri_ware_unity")]
		public static extern void criManaUnity_SetDecodeThreadPriority_ANDROID(int prio);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnity_SetConfigAdditionalParameters_ANDROID(bool buffer_h264, bool buffer_vp9);

		[DllImport("cri_ware_unity")]
		public static extern bool criManaUnity_IsBufferOutputForH264Enabled_ANDROID();

		static CriManaPlugin()
		{
			CriManaPlugin.OnBeforeInitialize = null;
			CriManaPlugin.OnInitialized = null;
			CriManaPlugin.OnBeforeFinalize = null;
			CriManaPlugin.OnFinalized = null;
		}
	}
}
