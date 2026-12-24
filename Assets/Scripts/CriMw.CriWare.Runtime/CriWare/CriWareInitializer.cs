using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace CriWare
{
	[AddComponentMenu("CRIWARE/Library Initializer")]
	public class CriWareInitializer : CriMonoBehaviour
	{
		public bool initializesFileSystem = true;

		public CriFsConfig fileSystemConfig = new CriFsConfig();

		public bool initializesAtom = true;

		public CriAtomConfig atomConfig = new CriAtomConfig();

		public bool initializesMana = true;

		public CriManaConfig manaConfig = new CriManaConfig();

		public bool useDecrypter;

		public CriWareDecrypter.Config DecrypterConfig = new CriWareDecrypter.Config();

		public bool dontInitializeOnAwake;

		public bool dontDestroyOnLoad;

		private static int initializationCount;

		private void Awake()
		{
			bool flag = Common.CheckBinaryVersionCompatibility();
			if (!dontInitializeOnAwake)
			{
				Initialize();
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
			Shutdown();
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
		}

		public void Initialize()
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num != 0)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
			if ((CriFsPlugin.IsLibraryInitialized() && CriAtomPlugin.IsLibraryInitialized() && CriManaPlugin.IsLibraryInitialized()) || (CriFsPlugin.IsLibraryInitialized() && CriAtomPlugin.IsLibraryInitialized() && !CriManaPlugin.IsLibraryInitialized()) || (CriFsPlugin.IsLibraryInitialized() && !CriAtomPlugin.IsLibraryInitialized() && !CriManaPlugin.IsLibraryInitialized()))
			{
				if (initializesMana)
				{
					CriManaPlugin.FinalizeLibrary();
				}
				if (initializesAtom)
				{
					if (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop)
					{
						do
						{
							CriAtomExLatencyEstimator.FinalizeModule();
						}
						while (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop);
						CriAtomPlugin.FinalizeLibrary();
					}
					else
					{
						CriAtomPlugin.FinalizeLibrary();
					}
				}
				if (initializesFileSystem)
				{
					CriFsPlugin.FinalizeLibrary();
				}
			}
			if (initializesFileSystem)
			{
				bool flag = InitializeFileSystem(fileSystemConfig);
			}
			if (initializesAtom)
			{
				CriAtomConfig criAtomConfig = atomConfig;
				CriAtomConfig.InGamePreviewSwitchMode inGamePreviewMode = criAtomConfig.inGamePreviewMode;
				switch (inGamePreviewMode)
				{
				case CriAtomConfig.InGamePreviewSwitchMode.Disable:
					criAtomConfig.usesInGamePreview = false;
					break;
				case CriAtomConfig.InGamePreviewSwitchMode.Enable:
					criAtomConfig.usesInGamePreview = (inGamePreviewMode & (CriAtomConfig.InGamePreviewSwitchMode)0xFF) != 0;
					break;
				case CriAtomConfig.InGamePreviewSwitchMode.FollowBuildSetting:
					criAtomConfig.usesInGamePreview = UnityEngine.Debug.isDebugBuild;
					criAtomConfig = atomConfig;
					break;
				}
				bool flag2 = InitializeAtom(criAtomConfig);
			}
			if (initializesMana)
			{
				bool flag3 = InitializeMana(manaConfig);
			}
			if (useDecrypter)
			{
				bool flag4 = CriWareDecrypter.Initialize(DecrypterConfig);
			}
			else
			{
				bool flag5 = CriWareDecrypter.Initialize("0", enableAtomDecryption: false, enableManaDecryption: false);
			}
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(transform.gameObject);
			}
		}

		public void Shutdown()
		{
			int num = initializationCount;
			initializationCount = num + -1;
			if (num != 1)
			{
				initializationCount = (num + -1) & ~((int)((uint)(num + -1) >> 31 << 31) >> 31);
				return;
			}
			if (initializesMana)
			{
				CriManaPlugin.FinalizeLibrary();
			}
			if (initializesAtom)
			{
				if (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop)
				{
					do
					{
						CriAtomExLatencyEstimator.FinalizeModule();
					}
					while (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop);
					CriAtomPlugin.FinalizeLibrary();
				}
				else
				{
					CriAtomPlugin.FinalizeLibrary();
				}
			}
			if (initializesFileSystem)
			{
				CriFsPlugin.FinalizeLibrary();
			}
		}

		public static bool InitializeFileSystem(CriFsConfig config)
		{
			bool flag = CriFsPlugin.IsLibraryInitialized();
			if (!flag)
			{
				CriFsPlugin.SetConfigParameters(config.numberOfLoaders, config.numberOfBinders, config.numberOfInstallers, (config.installBufferSize & 0x3FFFFF) << 10, config.maxPath, config.minimizeFileDescriptorUsage, config.enableCrcCheck);
				int num = config.androidDeviceReadBitrate;
				if (num == 0)
				{
					config.androidDeviceReadBitrate = 50000000;
					num = 50000000;
				}
				CriFsPlugin.SetConfigAdditionalParameters_ANDROID(num);
				CriFsPlugin.InitializeLibrary();
				string userAgentString = config.userAgentString;
				if (userAgentString.Length == 0)
				{
					return !flag;
				}
				CriFsUtility.SetUserAgentString(userAgentString);
			}
			return !flag;
		}

		public static bool InitializeAtom(CriAtomConfig config)
		{
			bool flag = CriAtomPlugin.IsLibraryInitialized();
			if (!flag)
			{
				bool enableAtomSoundDisabledMode = config.enableAtomSoundDisabledMode;
				int max_virtual_voices = Math.Max(config.maxVirtualVoices, CriAtomPlugin.GetRequiredMaxVirtualVoices(config));
				CriAtomConfig.StandardVoicePoolConfig standardVoicePoolConfig = config.standardVoicePoolConfig;
				CriAtomConfig.HcaMxVoicePoolConfig hcaMxVoicePoolConfig = config.hcaMxVoicePoolConfig;
				int maxVoiceLimitGroups = config.maxVoiceLimitGroups;
				int maxCategories = config.maxCategories;
				int maxAisacs = config.maxAisacs;
				int maxBusSends = config.maxBusSends;
				CriAtomPlugin.SetConfigParameters(max_virtual_voices, maxVoiceLimitGroups, maxCategories, (byte)(maxAisacs & 0xFF), (byte)(maxBusSends & 0xFF), config.maxSequenceEventsPerFrame, config.maxBeatSyncCallbacksPerFrame, config.maxCueLinkCallbacksPerFrame, standardVoicePoolConfig.memoryVoices, standardVoicePoolConfig.streamingVoices, hcaMxVoicePoolConfig.memoryVoices, hcaMxVoicePoolConfig.streamingVoices, config.outputSamplingRate, config.asrOutputChannels, config.speakerMapping, config.usesInGamePreview, config.serverFrequency, config.maxParameterBlocks, config.categoriesPerPlayback, config.maxFaders, config.maxBuses, config.maxPitch, config.soundRendererType, config.enableSonicSync, enableAtomSoundDisabledMode, config.disableAisacGraphCurveType);
				CriAtomConfig.InGamePreviewConfig inGamePreviewConfig = config.inGamePreviewConfig;
				CriAtomPlugin.SetConfigMonitorParametes(inGamePreviewConfig.maxPreviewObjects, inGamePreviewConfig.communicationBufferSize, inGamePreviewConfig.playbackPositionUpdateInterval);
				CriAtomConfig.EditorPcmOutputConfig editorPcmOutputConfig = config.editorPcmOutputConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_EDITOR(editorPcmOutputConfig.enable, editorPcmOutputConfig.bufferLength);
				CriAtomPlugin.SetConfigAdditionalParameters_PC(config.pcBufferingTime, config.useMicrosoftSpatialSound);
				CriAtomPlugin.SetConfigAdditionalParameters_LINUX(config.linuxOutput, config.linuxPulseLatencyUsec);
				CriAtomPlugin.SetConfigAdditionalParameters_IOS(config.iosEnableSonicSync, (uint)Math.Max(config.iosBufferingTime, 16), config.iosOverrideIPodMusic, config.iosEnableOSNotificationHandling);
				if (config.androidBufferingTime == 0)
				{
					float serverFrequency = config.serverFrequency;
					int androidBufferingTime;
					if (4000.0 / (double)serverFrequency == double.PositiveInfinity)
					{
						androidBufferingTime = int.MinValue;
					}
					else
					{
						double num = 4000.0 / (double)serverFrequency;
						androidBufferingTime = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
					}
					config.androidBufferingTime = androidBufferingTime;
				}
				if (config.androidStartBufferingTime == 0)
				{
					float serverFrequency2 = config.serverFrequency;
					int androidStartBufferingTime;
					if (3000.0 / (double)serverFrequency2 == double.PositiveInfinity)
					{
						androidStartBufferingTime = int.MinValue;
					}
					else
					{
						double num2 = 3000.0 / (double)serverFrequency2;
						androidStartBufferingTime = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
					}
					config.androidStartBufferingTime = androidStartBufferingTime;
				}
				bool androidForceToUseAsrForDefaultPlayback = config.androidForceToUseAsrForDefaultPlayback;
				CriAtomConfig.AndroidLowLatencyStandardVoicePoolConfig androidLowLatencyStandardVoicePoolConfig = config.androidLowLatencyStandardVoicePoolConfig;
				CriAtomEx.androidDefaultSoundRendererType = (CriAtomEx.SoundRendererType)((androidForceToUseAsrForDefaultPlayback ? 1u : 0u) << 1);
				bool androidEnableSonicSync = config.androidEnableSonicSync;
				CriAtomPlugin.SetConfigAdditionalParameters_ANDROID(androidEnableSonicSync, androidLowLatencyStandardVoicePoolConfig.memoryVoices, androidLowLatencyStandardVoicePoolConfig.streamingVoices, config.androidBufferingTime, config.androidStartBufferingTime, config.androidUsesAndroidFastMixer, config.androidUsesAAudio, config.androidStreamType);
				CriAtomConfig.VitaAtrac9VoicePoolConfig vitaAtrac9VoicePoolConfig = config.vitaAtrac9VoicePoolConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_VITA(vitaAtrac9VoicePoolConfig.memoryVoices, vitaAtrac9VoicePoolConfig.streamingVoices, config.vitaManaVoicePoolConfig.numberOfManaDecoders);
				CriAtomConfig.Ps4Atrac9VoicePoolConfig ps4Atrac9VoicePoolConfig = config.ps4Atrac9VoicePoolConfig;
				CriAtomConfig.Ps4Audio3dConfig ps4Audio3dConfig = config.ps4Audio3dConfig;
				CriAtomConfig.Ps4Audio3dConfig.VoicePoolConfig voicePoolConfig = ps4Audio3dConfig.voicePoolConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_PS4(ps4Atrac9VoicePoolConfig.memoryVoices, ps4Atrac9VoicePoolConfig.streamingVoices, ps4Audio3dConfig.useAudio3D, voicePoolConfig.memoryVoices, voicePoolConfig.streamingVoices, config.ps4Mp3StreamingVoices);
				CriAtomConfig.Ps5PortConfig ps5PortConfig = config.ps5PortConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_PS5(ps5PortConfig.maxChannelPorts, ps5PortConfig.maxObjectPorts, config.ps5Mp3StreamingVoices);
				CriAtomConfig.SwitchOpusVoicePoolConfig switchOpusVoicePoolConfig = config.switchOpusVoicePoolConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_SWITCH(config.switchEnableSonicSync, switchOpusVoicePoolConfig.memoryVoices, switchOpusVoicePoolConfig.streamingVoices, config.switchInitializeSocket);
				CriAtomConfig.Switch2OpusVoicePoolConfig switch2OpusVoicePoolConfig = config.switch2OpusVoicePoolConfig;
				CriAtomPlugin.SetConfigAdditionalParameters_SWITCH2(switch2OpusVoicePoolConfig.memoryVoices, switch2OpusVoicePoolConfig.streamingVoices, config.switch2InitializeSocket);
				CriAtomPlugin.SetConfigAdditionalParameters_WEBGL(config.webglWebAudioVoicePoolConfig.voices, config.webglUseWebAudioMixerAsDefault, config.webAudioBufferingTime);
				CriAtomPlugin.InitializeLibrary();
				if (config.useRandomSeedWithTime)
				{
					CriAtomEx.SetRandomSeed((uint)(DateTime.Now.Ticks & 0xFFFFFFFFL));
				}
				string text = config.acfFileName;
				if (text.Length != 0)
				{
					if (Common.IsStreamingAssetsPath(text))
					{
						text = Path.Combine(Common.streamingAssetsPath, text);
					}
					bool flag2 = CriAtomEx.RegisterAcf(null, text);
				}
				CriAtomServer.KeepPlayingSoundOnPause = config.keepPlayingSoundOnPause;
			}
			return !flag;
		}

		public static bool InitializeMana(CriManaConfig config)
		{
			bool flag = CriManaPlugin.IsLibraryInitialized();
			if (!flag)
			{
				CriManaPlugin.SetConfigParameters(config.graphicsMultiThreaded, config.numberOfDecoders, config.numberOfMaxEntries);
				CriManaPlugin.SetConfigAdditonalParameters_ANDROID(SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2, enable_buffer_output_for_vp9: false);
				CriManaPlugin.InitializeLibrary();
				CriManaPlugin.UseStreamerManager(config.useStreamerManager);
			}
			return !flag;
		}

		private void OnValidate()
		{
			ValidateConfigEditorForNotPublic();
		}

		private void ValidateConfigEditorForNotPublic()
		{
			if (useDecrypter)
			{
				Debug.LogWarning("[CRIWARE] \"CriWareInitializer.useDecrypter\" is for development only.Content protection is vulnerable to values set in the inspector.");
			}
		}
	}
}
