using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace CriWare
{
	public class CriAtomExPlayer : CriDisposable
	{
		public enum Status
		{
			Stop,
			Prep,
			Playing,
			PlayEnd,
			Error
		}

		internal struct Config
		{
			public CriAtomEx.VoiceAllocationMethod voiceAllocationMethod;

			public int maxPathStrings;

			public int maxPath;

			public int maxAisacs;

			public bool updatesTime;

			public bool enableAudioSyncedTimer;
		}

		private bool hasExistingNativeHandle;

		private IntPtr entryPoolHandle = (nint)0;

		private int _entryPoolCapacity;

		private int max_path;

		private IntPtr handle = (nint)0;

		public IntPtr nativeHandle => handle;

		public bool isAvailable => (ulong)(nuint)(nint)handle != 0u;

		private event CriAtomExBeatSync.CbFunc _onBeatSyncCallback;

		public CriAtomExPlayer(bool enableAudioSyncedTimer)
			: this(0, 0, enableAudioSyncedTimer, (nint)0)
		{
		}

		public CriAtomExPlayer(int maxPath, int maxPathStrings, bool enableAudioSyncedTimer)
			: this(maxPath, maxPathStrings, enableAudioSyncedTimer, (nint)0)
		{
		}

		public CriAtomExPlayer(IntPtr existingNativeHandle)
			: this(0, 0, enableAudioSyncedTimer: false, existingNativeHandle)
		{
		}

		public CriAtomExPlayer(int maxPath, int maxPathStrings, bool enableAudioSyncedTimer, IntPtr existingNativeHandle)
		{
			if (CriAtomPlugin.IsLibraryInitialized())
			{
				hasExistingNativeHandle = (ulong)(nuint)(nint)existingNativeHandle != 0u;
				if ((ulong)(nuint)(nint)existingNativeHandle != 0u)
				{
					handle = existingNativeHandle;
				}
				else
				{
					Config config = new Config
					{
						maxPathStrings = maxPathStrings,
						maxPath = maxPath,
						maxAisacs = 8,
						updatesTime = true,
						enableAudioSyncedTimer = enableAudioSyncedTimer
					};
					handle = criAtomExPlayer_Create(ref config, (nint)0, 0);
					max_path = config.maxPath;
				}
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
				return;
			}
			throw new Exception("CriAtomPlugin is not initialized.");
		}

		public override void Dispose()
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if ((ulong)(nuint)(nint)entryPoolHandle != 0u)
			{
				StopWithoutReleaseTime();
				CRIWARE32AAE096(entryPoolHandle);
			}
			bool flag2 = hasExistingNativeHandle;
			entryPoolHandle = (nint)0;
			_entryPoolCapacity = 0;
			if (!flag2)
			{
				IntPtr intPtr = handle;
				if ((ulong)(nuint)(nint)intPtr != 0u)
				{
					criAtomExPlayer_Destroy(intPtr);
				}
			}
			if (this._onBeatSyncCallback != null)
			{
				this._onBeatSyncCallback = null;
				CriAtom.OnBeatSyncCallback -= OnBeatSyncCallbackChainInternal;
			}
			handle = (nint)0;
			GC.SuppressFinalize(this);
		}

		public void SetCue(CriAtomExAcb acb, string name)
		{
			criAtomExPlayer_SetCueName(handle, acb?.nativeHandle ?? ((IntPtr)(nint)0), name);
		}

		public void SetFile(CriFsBinder binder, string path)
		{
			criAtomExPlayer_SetFile(handle, binder?.nativeHandle ?? ((IntPtr)(nint)0), path);
		}

		public void SetFormat(CriAtomEx.Format format)
		{
			criAtomExPlayer_SetFormat(handle, format);
		}

		public void SetNumChannels(int numChannels)
		{
			criAtomExPlayer_SetNumChannels(handle, numChannels);
		}

		public void SetSamplingRate(int samplingRate)
		{
			criAtomExPlayer_SetSamplingRate(handle, samplingRate);
		}

		public CriAtomExPlayback Start()
		{
			IntPtr intPtr = entryPoolHandle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CRIWARE843DC3E8(intPtr);
			}
			return new CriAtomExPlayback(criAtomExPlayer_Start(handle));
		}

		public void Resume(CriAtomEx.ResumeMode mode)
		{
			criAtomExPlayer_Resume(handle, mode);
		}

		public bool IsPaused()
		{
			return criAtomExPlayer_IsPaused(handle);
		}

		public void SetVolume(float volume)
		{
			criAtomExPlayer_SetVolume(handle, volume);
		}

		public void SetPitch(float pitch)
		{
			criAtomExPlayer_SetPitch(handle, pitch);
		}

		public void SetPanType(CriAtomEx.PanType panType)
		{
			criAtomExPlayer_SetPanType(handle, panType);
		}

		public void Set3dSource(CriAtomEx3dSource source)
		{
			criAtomExPlayer_Set3dSourceHn(handle, source?.nativeHandle ?? ((IntPtr)(nint)0));
		}

		public void SetStartTime(long startTimeMs)
		{
			criAtomExPlayer_SetStartTime(handle, startTimeMs);
		}

		public void SetVoicePriority(int priority)
		{
			criAtomExPlayer_SetVoicePriority(handle, priority);
		}

		public void Update(CriAtomExPlayback playback)
		{
			criAtomExPlayer_Update(handle, playback.id);
		}

		public void UpdateAll()
		{
			criAtomExPlayer_UpdateAll(handle);
		}

		public Status GetStatus()
		{
			return criAtomExPlayer_GetStatus(handle);
		}

		public void Loop(bool sw)
		{
			if (sw)
			{
				criAtomExPlayer_LimitLoopCount(handle, -3);
			}
			else
			{
				criAtomExPlayerParameter_RemoveParameter(criAtomExPlayer_GetPlayerParameter(handle), CriAtomPlugin.GetLoopCountParameterId());
			}
		}

		public void SetVoicePoolIdentifier(uint identifier)
		{
			criAtomExPlayer_SetVoicePoolIdentifier(handle, identifier);
		}

		public void SetDspTimeStretchRatio(float ratio)
		{
			SetDspParameter(0, ratio);
		}

		public void SetDspParameter(int id, float value)
		{
			criAtomExPlayer_SetDspParameter(handle, id, value);
		}

		public void Stop()
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomExPlayer_Stop(intPtr);
				CRIWARE4DAE36F2(entryPoolHandle);
			}
		}

		public void StopWithoutReleaseTime()
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomExPlayer_StopWithoutReleaseTime(intPtr);
				CRIWARE4DAE36F2(entryPoolHandle);
			}
		}

		public void Pause(bool sw)
		{
			criAtomExPlayer_Pause(handle, sw);
		}

		~CriAtomExPlayer()
		{
			Dispose();
		}

		private void OnBeatSyncCallbackChainInternal(ref CriAtomExBeatSync.Info info)
		{
			if ((ulong)(nuint)(nint)info.playerHn == (nuint)(nint)handle)
			{
				this._onBeatSyncCallback(ref info);
			}
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExPlayer_Create(ref Config config, IntPtr work, int work_size);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Destroy(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetCueName(IntPtr player, IntPtr acb_hn, string cue_name);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetFile(IntPtr player, IntPtr binder, string path);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetVoicePoolIdentifier(IntPtr player, uint identifier);

		[DllImport("cri_ware_unity")]
		private static extern uint criAtomExPlayer_Start(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Stop(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_StopWithoutReleaseTime(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Pause(IntPtr player, bool sw);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Resume(IntPtr player, CriAtomEx.ResumeMode mode);

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomExPlayer_IsPaused(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern Status criAtomExPlayer_GetStatus(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetFormat(IntPtr player, CriAtomEx.Format format);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetNumChannels(IntPtr player, int num_channels);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetSamplingRate(IntPtr player, int sampling_rate);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE32AAE096)]
		private static extern void CRIWARE32AAE096(IntPtr pool);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE843DC3E8)]
		private static extern void CRIWARE843DC3E8(IntPtr pool);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4DAE36F2)]
		private static extern void CRIWARE4DAE36F2(IntPtr pool);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetStartTime(IntPtr player, long start_time_ms);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_LimitLoopCount(IntPtr player, int count);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Update(IntPtr player, uint id);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_UpdateAll(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExPlayer_GetPlayerParameter(IntPtr player);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayerParameter_RemoveParameter(IntPtr player_parameter, uint id);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetVolume(IntPtr player, float volume);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetPitch(IntPtr player, float pitch);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetPanType(IntPtr player, CriAtomEx.PanType panType);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetVoicePriority(IntPtr player, int priority);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_Set3dSourceHn(IntPtr player, IntPtr source);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayer_SetDspParameter(IntPtr player, int id, float value);
	}
}
