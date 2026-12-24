using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using UnityEngine;

namespace CriWare
{
	public static class CriAtomPlugin
	{
		private static int initializationCount = 0;

		private static List<IntPtr> effectInterfaceList;

		private static bool isConfigured;

		private static float timeSinceStartup;

		private static int CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT;

		private static ushort CRIATOMPARAMETER2_ID_INVALID;

		private static ulong temporalStorage;

		public static bool isInitialized => initializationCount > 0;

		internal static bool UsesInGamePreview { get; private set; } = false;

		public static event Action OnBeforeInitialize;

		public static event Action OnInitialized;

		public static event Action OnBeforeFinalize;

		public static event Action OnFinalized;

		internal static byte[] PrepareAcbDataForLoad(byte[] acbData)
		{
			byte[] array;
			if (acbData == null)
			{
				array = null;
			}
			else
			{
				if (!UsesInGamePreview)
				{
					return acbData;
				}
				int extraWorkSizeForLoadAcbData = CriAtomExAcf.GetExtraWorkSizeForLoadAcbData();
				if (extraWorkSizeForLoadAcbData < 1)
				{
					return acbData;
				}
				array = new byte[extraWorkSizeForLoadAcbData + acbData.Length];
				Buffer.BlockCopy(acbData, 0, array, 0, acbData.Length);
			}
			return array;
		}

		public static void ExecuteQueuedCueLinkCallbacks()
		{
			if (CriAtom.HasCueLinkCallback)
			{
				CRIWARED047A694();
			}
		}

		public static void ExecuteQueuedEventCallbacks()
		{
			if (CriAtom.HasUserCallback)
			{
				CRIWARE4445994A();
			}
		}

		public static void ExecuteQueuedBeatSyncCallbacks()
		{
			if (CriAtom.HasBeatSyncCallback)
			{
				CRIWARE0224CD3F();
			}
		}

		public static void SetConfigParameters(int max_virtual_voices, int max_voice_limit_groups, int max_categories, byte max_aisacs, byte max_bus_sends, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int max_cuelink_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int max_faders, int num_buses, float max_pitch, CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common, bool enable_atom_sound_disabled_mode, bool disable_aisac_graph_curve_type)
		{
			CRIWARE0A79A83F(max_virtual_voices, max_voice_limit_groups, max_categories, max_aisacs, max_bus_sends, max_sequence_events_per_frame, max_beatsync_callbacks_per_frame, max_cuelink_callbacks_per_frame, num_standard_memory_voices, num_standard_streaming_voices, num_hca_mx_memory_voices, num_hca_mx_streaming_voices, output_sampling_rate, num_asr_output_channels, speakerMapping, uses_in_game_preview, server_frequency, max_parameter_blocks, categories_per_playback, max_faders, num_buses, max_pitch, sound_renderer_type, enable_sonicsync_for_common, enable_atom_sound_disabled_mode, disable_aisac_graph_curve_type);
			UsesInGamePreview = uses_in_game_preview;
			isConfigured = true;
		}

		public static void SetConfigMonitorParametes(int max_preview_objects, int communication_buffer_size, int playback_position_update_interval)
		{
			CRIWARE9292DA98((uint)max_preview_objects, (uint)((communication_buffer_size & 0x3FFFFF) << 10), playback_position_update_interval);
		}

		public static void SetConfigAdditionalParameters_EDITOR(bool enable_user_pcm_output, int user_pcm_buffer_length)
		{
			CRIWARE12689AE4(enable_user_pcm_output);
		}

		public static void SetConfigAdditionalParameters_PC(long buffering_time_pc, bool use_microsoft_spatial_sound)
		{
			CRIWARE5C95801D(buffering_time_pc, use_microsoft_spatial_sound);
		}

		public static void SetConfigAdditionalParameters_LINUX(CriAtomConfig.LinuxOutput output, int pulse_latency_usec)
		{
			CRIWARE354860E0((int)output, pulse_latency_usec);
		}

		public static void SetConfigAdditionalParameters_IOS(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios, bool enable_os_notification_handling)
		{
			CRIWARE63A16317(enable_sonicsync, buffering_time_ios, override_ipod_music_ios, enable_os_notification_handling);
		}

		public static void SetConfigAdditionalParameters_ANDROID(bool enable_sonicsync, int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool use_fast_mixer, bool use_aaudio, int stream_type)
		{
#if !UNITY_ANDROID || UNITY_EDITOR
			return;
#else
			CRIWARECB2A73EA(enable_sonicsync, num_low_delay_memory_voices, num_low_delay_streaming_voices, sound_buffering_time, sound_start_buffering_time, use_fast_mixer, enable_sonicsync ? stream_type : 0);
			if (use_fast_mixer)
			{
				int num;
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					CRIWARE3B4F97FA(androidJavaObject.GetRawObject());
					num = 3;
				}
				if (num == 3)
				{
					CRIWARE4D76BF13(use_aaudio);
					return;
				}
			}
			CRIWARE4D76BF13(use_aaudio);
#endif
		}

		public static void SetConfigAdditionalParameters_VITA(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders)
		{
		}

		public static void SetConfigAdditionalParameters_PS4(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices, int num_mp4_streaming_voices)
		{
		}

		public static void SetConfigAdditionalParameters_PS5(int max_channel_ports, int max_object_ports, int num_mp4_streaming_voices)
		{
		}

		public static void SetConfigAdditionalParameters_SWITCH(bool enable_sonicsync, int num_opus_memory_voices, int num_opus_streaming_voices, bool init_socket)
		{
		}

		public static void SetConfigAdditionalParameters_SWITCH2(int num_opus_memory_voices, int num_opus_streaming_voices, bool init_socket)
		{
		}

		public static void SetConfigAdditionalParameters_WEBGL(int num_webaudio_voices, bool use_webaudio_mixer, int webaudio_buffering_time)
		{
		}

		public static int GetRequiredMaxVirtualVoices(CriAtomConfig atomConfig)
		{
			CriAtomConfig.StandardVoicePoolConfig standardVoicePoolConfig = atomConfig.standardVoicePoolConfig;
			CriAtomConfig.HcaMxVoicePoolConfig hcaMxVoicePoolConfig = atomConfig.hcaMxVoicePoolConfig;
			CriAtomConfig.AndroidLowLatencyStandardVoicePoolConfig androidLowLatencyStandardVoicePoolConfig = atomConfig.androidLowLatencyStandardVoicePoolConfig;
			int memoryVoices = hcaMxVoicePoolConfig.memoryVoices;
			int streamingVoices = hcaMxVoicePoolConfig.streamingVoices;
			int memoryVoices2 = androidLowLatencyStandardVoicePoolConfig.memoryVoices;
			int streamingVoices2 = androidLowLatencyStandardVoicePoolConfig.streamingVoices;
			int memoryVoices3 = standardVoicePoolConfig.memoryVoices;
			return memoryVoices2 + streamingVoices2 + memoryVoices + streamingVoices + (standardVoicePoolConfig.streamingVoices + memoryVoices3);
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
				Debug.Log("[CRIWARE] Atom initialization parameters are not configured. Initializes Atom by default parameters.");
			}
			CriFsPlugin.InitializeLibrary();
			CriAtomPlugin.OnBeforeInitialize?.Invoke();
			CRIWARE9097DE07();
			CriAtomPlugin.OnInitialized?.Invoke();
			CriAtomPlugin.OnInitialized = null;
			if (effectInterfaceList != null)
			{
				for (int num2 = 0; num2 < effectInterfaceList.Count; num2++)
				{
					CriAtomExAsr.RegisterEffectInterface(effectInterfaceList[num2]);
				}
				CriAtomServer.CreateInstance();
				CriAtomListener.CreateDummyNativeListener();
			}
			else
			{
				CriAtomServer.CreateInstance();
				CriAtomListener.CreateDummyNativeListener();
			}
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARE5768A47A();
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
				CriAtomListener.DestroyDummyNativeListener();
				CriAtomServer.DestroyInstance();
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Atom);
				List<IntPtr> list = effectInterfaceList;
				if (list != null)
				{
					List<IntPtr> list2 = effectInterfaceList;
					effectInterfaceList = null;
					list.Clear();
				}
				CriAtomPlugin.OnBeforeFinalize?.Invoke();
				CRIWARE532AF215();
				Action onFinalized = CriAtomPlugin.OnFinalized;
				UsesInGamePreview = false;
				onFinalized?.Invoke();
				CriAtomPlugin.OnFinalized = null;
				CriFsPlugin.FinalizeLibrary();
			}
		}

		public static void Pause(bool pause)
		{
			if (isInitialized)
			{
				CRIWARE1871298F(pause);
			}
		}

		public static ushort GetLoopCountParameterId()
		{
			ushort num = CRIWAREB188A16E(CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT);
			if (CRIATOMPARAMETER2_ID_INVALID != num)
			{
				return num;
			}
			throw new Exception("GetNativeParameterId failed.");
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE0A79A83F)]
		private static extern void CRIWARE0A79A83F(int max_virtual_voices, int max_voice_limit_groups, int max_categories, byte max_aisacs, byte max_bus_sends, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int max_cuelink_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int max_faders, int num_buses, float max_pitch, CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common, bool enable_atom_sound_disabled_mode, bool disable_aisac_graph_curve_type);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE9292DA98)]
		private static extern void CRIWARE9292DA98(uint max_preivew_objects, uint communication_buffer_size, int playback_position_update_interval);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE12689AE4)]
		private static extern void CRIWARE12689AE4(bool enable_user_pcm_out_mode);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE5C95801D)]
		private static extern void CRIWARE5C95801D(long buffering_time_pc, bool use_microsoft_spatial_sound);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE354860E0)]
		private static extern void CRIWARE354860E0(int output, int pulse_latency_usec);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE63A16317)]
		private static extern void CRIWARE63A16317(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios, bool enable_os_notification_handling);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARECB2A73EA)]
		private static extern void CRIWARECB2A73EA(bool enable_sonicsync, int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool apply_hw_property, int stream_type);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE3B4F97FA)]
		private static extern void CRIWARE3B4F97FA(IntPtr android_context);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4D76BF13)]
		private static extern void CRIWARE4D76BF13(bool flag);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE9097DE07)]
		private static extern void CRIWARE9097DE07();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE5768A47A)]
		public static extern bool CRIWARE5768A47A();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE532AF215)]
		private static extern void CRIWARE532AF215();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE1871298F)]
		private static extern void CRIWARE1871298F(bool pause);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE3638AB60)]
		public static extern uint CRIWARE3638AB60();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE2B411B8D)]
		public static extern void CRIWARE2B411B8D(IntPtr cbfunc);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4445994A)]
		private static extern void CRIWARE4445994A();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREBB897EE9)]
		public static extern void CRIWAREBB897EE9(IntPtr cbfunc);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE0224CD3F)]
		private static extern void CRIWARE0224CD3F();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARED047A694)]
		private static extern void CRIWARED047A694();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREB188A16E)]
		public static extern ushort CRIWAREB188A16E(int id);

		static CriAtomPlugin()
		{
			CriAtomPlugin.OnBeforeInitialize = null;
			CriAtomPlugin.OnInitialized = null;
			CriAtomPlugin.OnBeforeFinalize = null;
			CriAtomPlugin.OnFinalized = null;
			effectInterfaceList = null;
			isConfigured = false;
			timeSinceStartup = 0f;
			CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT = 0;
			CRIATOMPARAMETER2_ID_INVALID = ushort.MaxValue;
			temporalStorage = 0uL;
		}
	}
}
