using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using CriWare.CriMana.Detail;
using UnityEngine;

namespace CriWare.CriMana
{
	public class Player : CriDisposable
	{
		public enum Status
		{
			Stop,
			Dechead,
			WaitPrep,
			Prep,
			Ready,
			Playing,
			PlayEnd,
			Error,
			StopProcessing,
			ReadyForRendering
		}

		public enum SetMode
		{
			New,
			Append,
			AppendRepeatedly
		}

		public enum TimerType
		{
			None,
			System,
			Audio,
			User,
			Manual
		}

		public delegate void CuePointCallback(ref EventPoint eventPoint);

		public delegate void StatusChangeCallback(Status status);

		public delegate void SubtitleChangeCallback(IntPtr subtitleBuffer);

		public delegate Shader ShaderDispatchCallback(MovieInfo movieInfo, bool additiveMode);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void CuePointCallbackFromNativeDelegate(IntPtr ptr1, IntPtr ptr2, [In] ref EventPoint eventPoint);

		public enum CriManaUnityPlayer_RenderEventAction
		{
			UPDATE = 0,
			INITIALIZE = 256,
			RENDER = 512,
			DESTROY = 768
		}

		[CompilerGenerated]
		private sealed class _003CIssuePluginUpdatesForFrames_003Ed__158 : IEnumerator<object>, IEnumerator, IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public Player _003C_003E4__this;

			public int playerId;

			public int frameCount;

			public bool destroy;

			public MonoBehaviour playerHolder;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			[DebuggerHidden]
			public _003CIssuePluginUpdatesForFrames_003Ed__158(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				if ((uint)_003C_003E1__state < 2u)
				{
					int num = frameCount;
					Player player = _003C_003E4__this;
					_003C_003E1__state = -1;
					if (num > 0)
					{
						player.IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.UPDATE);
						NativeMethods_SyncUpdate(playerId);
						_003C_003E2__current = null;
						frameCount += -1;
						_003C_003E1__state = 1;
						return true;
					}
					if (destroy)
					{
						UnityEngine.Object.Destroy(playerHolder.gameObject);
					}
				}
				return false;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private static Player updatingPlayer;

		private int playerId = -1;

		private bool isDisposed;

		private Status internalrequiredStatus;

		private Status _nativeStatus;

		private Status? lastNativeStatus;

		private Status? lastPlayerStatus;

		private bool wasStopping;

		private bool isPreparingForRendering;

		private bool isNativeStartInvoked;

		private bool isNativeInitialized;

		private RendererResource rendererResource;

		private MovieInfo _movieInfo = new MovieInfo();

		private FrameInfo _frameInfo = new FrameInfo();

		private bool isMovieInfoAvailable;

		private bool isFrameInfoAvailable;

		private ShaderDispatchCallback _shaderDispatchCallback;

		private bool enableSubtitle;

		private int subtitleBufferSize;

		private uint droppedFrameCount;

		private CriAtomExPlayer _atomExPlayer;

		private CriAtomExPlayer _subAtomExPlayer;

		private CriAtomExPlayer _extraAtomExPlayer;

		private CriAtomEx3dSource _atomEx3Dsource;

		private TimerType _timerType = TimerType.Audio;

		private bool isStoppingForSeek;

		public CuePointCallback cuePointCallback;

		public StatusChangeCallback statusChangeCallback;

		public bool additiveMode { get; set; }

		public int maxFrameDrop { get; set; }

		public bool applyTargetAlpha { get; set; }

		public bool uiRenderMode { get; set; }

		public bool isFrameAvailable => isFrameInfoAvailable;

		public MovieInfo movieInfo
		{
			get
			{
				if (isMovieInfoAvailable)
				{
					return _movieInfo;
				}
				return null;
			}
		}

		public FrameInfo frameInfo
		{
			get
			{
				if (isFrameInfoAvailable)
				{
					return _frameInfo;
				}
				return null;
			}
		}

		public Status status
		{
			get
			{
				Status status = _nativeStatus;
				if (status != Status.Error)
				{
					if (wasStopping)
					{
						status = ((status == Status.Stop) ? ((internalrequiredStatus == Status.ReadyForRendering) ? Status.Prep : Status.Stop) : Status.StopProcessing);
					}
					else if (internalrequiredStatus == Status.ReadyForRendering)
					{
						if (status == Status.Playing)
						{
							RendererResource rendererResource = this.rendererResource;
							status = ((rendererResource != null) ? ((!rendererResource.IsPrepared()) ? Status.Prep : Status.ReadyForRendering) : Status.Prep);
						}
						else
						{
							status = Status.Prep;
						}
					}
					else if (status == Status.Ready)
					{
						status = ((this.rendererResource != null) ? Status.Ready : Status.Prep);
					}
				}
				return status;
			}
		}

		public IntPtr subtitleBuffer { get; private set; }

		public int subtitleSize { get; private set; }

		public CriAtomExPlayer atomExPlayer => _atomExPlayer;

		public TimerType timerType => _timerType;

		public CriManaMoviePlayerHolder playerHolder { get; set; }

		public event SubtitleChangeCallback OnSubtitleChanged;

		public Player()
		{
			if (CriManaPlugin.IsLibraryInitialized())
			{
				playerId = NativeMethods_Create();
				additiveMode = false;
				maxFrameDrop = 0;
				SetupPlayerHolder();
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Mana);
				return;
			}
			throw new Exception("CriManaPlugin is not initialized.");
		}

		public Player(bool advanced_audio_mode, bool ambisonics_mode, uint max_path_length)
		{
			if (CriManaPlugin.IsLibraryInitialized())
			{
				if (max_path_length == 0 && !advanced_audio_mode)
				{
					playerId = NativeMethods_Create();
				}
				else
				{
					int player_id = (playerId = NativeMethods_CreateWithParameters(advanced_audio_mode, max_path_length));
					if (advanced_audio_mode)
					{
						_atomExPlayer = new CriAtomExPlayer(NativeMethods_GetAtomExPlayerByTrackId(player_id, 0u));
						_subAtomExPlayer = new CriAtomExPlayer(NativeMethods_GetAtomExPlayerByTrackId(playerId, 1u));
						_extraAtomExPlayer = new CriAtomExPlayer(NativeMethods_GetAtomExPlayerByTrackId(playerId, 2u));
						if (ambisonics_mode)
						{
							_atomEx3Dsource = new CriAtomEx3dSource();
							_atomExPlayer.Set3dSource(_atomEx3Dsource);
							_atomExPlayer.SetPanType(CriAtomEx.PanType.Pos3d);
							_atomExPlayer.UpdateAll();
						}
					}
				}
				additiveMode = false;
				maxFrameDrop = 0;
				SetupPlayerHolder();
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Mana);
				return;
			}
			throw new Exception("CriManaPlugin is not initialized.");
		}

		~Player()
		{
			Dispose(disposing: false);
		}

		public override void Dispose()
		{
			Dispose(disposing: false);
			GC.SuppressFinalize(this);
		}

		public void DisposeRendererResource()
		{
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource != null)
			{
				rendererResource.Dispose();
				this.rendererResource = null;
			}
		}

		public void PrepareForRendering()
		{
			if (internalrequiredStatus != Status.Ready)
			{
				Status status = _nativeStatus;
				if (status != Status.PlayEnd && status != Status.Stop)
				{
					return;
				}
				Start();
			}
			Pause(sw: true);
			isPreparingForRendering = true;
			internalrequiredStatus = Status.ReadyForRendering;
			InvokePlayerStatusCheck();
		}

		public void Start()
		{
			Status status = internalrequiredStatus;
			wasStopping = false;
			internalrequiredStatus = Status.Playing;
			InvokePlayerStatusCheck();
			if (status == Status.ReadyForRendering)
			{
				Pause(sw: false);
				UpdateNativePlayer();
			}
			else
			{
				Status status2 = _nativeStatus;
				if (status2 == Status.PlayEnd || status2 == Status.Stop)
				{
					PrepareNativePlayer();
					UpdateNativePlayer();
				}
			}
			rendererResource?.OnPlayerStart();
			isStoppingForSeek = false;
		}

		public void Stop()
		{
			isStoppingForSeek = false;
			internalrequiredStatus = Status.Stop;
			wasStopping = true;
			InvokePlayerStatusCheck();
			rendererResource?.OnPlayerStop();
			int num = playerId;
			if (num != -1)
			{
				NativeMethods_Stop(num);
				UpdateNativePlayer();
			}
			isMovieInfoAvailable = false;
			isFrameInfoAvailable = false;
			isNativeStartInvoked = false;
			subtitleSize = 0;
		}

		public void StopForSeek()
		{
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource != null && !rendererResource.OnPlayerStopForSeek())
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] StopForSeek is not supported on this platform/codec.");
				Stop();
				return;
			}
			internalrequiredStatus = Status.Stop;
			wasStopping = true;
			InvokePlayerStatusCheck();
			int num = playerId;
			if (num != -1)
			{
				isStoppingForSeek = true;
				NativeMethods_Stop(num);
				UpdateNativePlayer();
			}
			isNativeStartInvoked = false;
			subtitleSize = 0;
		}

		public void Pause(bool sw)
		{
			NativeMethods_Pause(playerId, sw ? 1 : 0);
			rendererResource?.OnPlayerPause(sw, triggredFromApplciationPause: false);
		}

		public bool IsPaused()
		{
			return NativeMethods_IsPaused(playerId);
		}

		public bool SetFile(CriFsBinder binder, string moviePath, SetMode setMode = SetMode.New)
		{
			nint binder2;
			string path;
			if (binder != null)
			{
				binder2 = binder.nativeHandle;
				path = moviePath;
			}
			else
			{
				path = (Common.IsStreamingAssetsPath(moviePath) ? Path.Combine(Common.streamingAssetsPath, moviePath) : moviePath);
				binder2 = 0;
			}
			int player_id = playerId;
			if (setMode != SetMode.New)
			{
				return NativeMethods_EntryFile(player_id, binder2, path, setMode == SetMode.AppendRepeatedly);
			}
			NativeMethods_SetFile(player_id, binder2, path);
			return true;
		}

		public bool SetData(IntPtr data, long dataSize, SetMode setMode = SetMode.New)
		{
			int player_id = playerId;
			if (setMode != SetMode.New)
			{
				return NativeMethods_EntryData(player_id, data, dataSize, setMode == SetMode.AppendRepeatedly);
			}
			NativeMethods_SetData(player_id, data, dataSize);
			return true;
		}

		public bool SetContentId(CriFsBinder binder, int contentId, SetMode setMode = SetMode.New)
		{
			if (binder != null)
			{
				int player_id = playerId;
				IntPtr nativeHandle = binder.nativeHandle;
				if (setMode != SetMode.New)
				{
					return NativeMethods_EntryContentId(player_id, nativeHandle, contentId, setMode == SetMode.AppendRepeatedly);
				}
				NativeMethods_SetContentId(player_id, nativeHandle, contentId);
				return true;
			}
			global::UnityEngine.Debug.LogError("[CRIWARE] CriFsBinder is null");
			return false;
		}

		public void Loop(bool sw)
		{
			NativeMethods_Loop(playerId, sw ? 1 : 0);
		}

		public void SetAudioBaseConcatenation(bool enabled)
		{
			NativeMethods_SetAudioBaseConcatenation(playerId, enabled);
		}

		public void SetMasterTimerType(TimerType timerType)
		{
			int player_id = playerId;
			_timerType = timerType;
			NativeMethods_SetMasterTimerType(player_id, timerType);
		}

		public void SetMaxPictureDataSize(uint maxDataSize)
		{
			NativeMethods_SetMaxPictureDataSize(playerId, maxDataSize);
		}

		public void SetVolume(float volume)
		{
			NativeMethods_SetVolume(playerId, volume);
		}

		public void SetShaderDispatchCallback(ShaderDispatchCallback shaderDispatchCallback)
		{
			_shaderDispatchCallback = shaderDispatchCallback;
		}

		public void UpdateWithUserTime(ulong timeCount, ulong timeUnit)
		{
			if (_timerType != TimerType.User)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Timer type is invalid.");
			}
			NativeMethods_SetUserTime(playerId, timeCount, timeUnit);
			InternalUpdate();
		}

		public void Update()
		{
			if ((uint)(_timerType + -3) >= 2u)
			{
				InternalUpdate();
			}
		}

		public void OnWillRenderObject(CriManaMovieMaterialBase sender)
		{
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource != null && _nativeStatus == Status.Playing)
			{
				rendererResource.UpdateTextures();
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.RENDER);
			}
		}

		public bool UpdateMaterial(Material material)
		{
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource == null)
			{
				return false;
			}
			if (isFrameInfoAvailable)
			{
				if (!rendererResource.UpdateMaterial(material))
				{
					return false;
				}
				return internalrequiredStatus != Status.ReadyForRendering;
			}
			return false;
		}

		public void IssuePluginEvent(CriManaUnityPlayer_RenderEventAction renderEventAction)
		{
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource != null && rendererResource is RendererResourceSofdecPrimeYuvRawData)
			{
				RendererResourceSofdecPrimeYuvRawData rendererResourceSofdecPrimeYuvRawData = rendererResource as RendererResourceSofdecPrimeYuvRawData;
			}
			else
			{
				int num = playerId;
				GL.IssuePluginEvent(NativeMethods_GetRenderEventFunc(), CriManaPlugin.renderingEventOffset | ((int)renderEventAction | num));
			}
		}

		private void Dispose(bool disposing)
		{
			if (isDisposed)
			{
				return;
			}
			isDisposed = true;
			bool flag = CriDisposableObjectManager.Unregister(this);
			int num;
			if (rendererResource != null)
			{
				if (playerId == -1)
				{
					num = 0;
				}
				else
				{
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
					if (rendererResource == null)
					{
						throw new NullReferenceException();
					}
					num = RendererResource.CRIWAREDF4D0B06(playerId);
				}
			}
			else
			{
				num = 0;
			}
			DisposeRendererResource();
			DeallocateSubtitleBuffer();
			if (playerId != -1)
			{
				CriAtomExPlayer criAtomExPlayer = _atomExPlayer;
				if (criAtomExPlayer != null)
				{
					criAtomExPlayer.Dispose();
					_atomExPlayer = null;
				}
				CriAtomExPlayer criAtomExPlayer2 = _subAtomExPlayer;
				if (criAtomExPlayer2 != null)
				{
					criAtomExPlayer2.Dispose();
					_subAtomExPlayer = null;
				}
				CriAtomExPlayer criAtomExPlayer3 = _extraAtomExPlayer;
				if (criAtomExPlayer3 != null)
				{
					criAtomExPlayer3.Dispose();
					_extraAtomExPlayer = null;
				}
				NativeMethods_Destroy(playerId);
				CriAtomEx3dSource atomEx3Dsource = _atomEx3Dsource;
				if (atomEx3Dsource != null)
				{
					atomEx3Dsource.Dispose();
					_atomEx3Dsource = null;
				}
			}
			if (playerHolder != null)
			{
				CriManaMoviePlayerHolder criManaMoviePlayerHolder = playerHolder;
				if (num >= 1)
				{
					Coroutine coroutine = criManaMoviePlayerHolder.StartCoroutine(IssuePluginUpdatesForFrames(num, criManaMoviePlayerHolder, destroy: true, playerId));
				}
				else
				{
					UnityEngine.Object.Destroy(criManaMoviePlayerHolder.gameObject);
				}
			}
			else if (num >= 1)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Player couldn't destroy internal resources.");
			}
			playerId = -1;
			cuePointCallback = null;
			this.OnSubtitleChanged = null;
		}

		private void InternalUpdate()
		{
			Status status4 = default;
			NativeMethods_SyncUpdate(playerId);
			Status status = internalrequiredStatus;
			Status status2 = _nativeStatus;
			Status status3;
			if (status != Status.Stop)
			{
				if (status2 <= Status.Prep)
				{
					if (status2 != Status.Dechead)
					{
						if (status2 == Status.WaitPrep)
						{
							goto IL_00e8;
						}
						if (status2 == Status.Prep)
						{
							goto IL_04e6;
						}
						status3 = _nativeStatus;
					}
					else
					{
						UpdateNativePlayer();
						status3 = _nativeStatus;
						if (status3 == Status.WaitPrep)
						{
							goto IL_00e8;
						}
					}
				}
				else
				{
					if (status2 == Status.Ready)
					{
						goto IL_05cc;
					}
					if (status2 == Status.Playing)
					{
						goto IL_06b6;
					}
					if (status2 != Status.Error)
					{
						status3 = _nativeStatus;
					}
					else
					{
						UpdateNativePlayer();
						status3 = _nativeStatus;
					}
				}
				goto IL_09b2;
			}
			if (status2 != Status.Stop)
			{
				UpdateNativePlayer();
			}
			return;
			IL_06b6:
			UpdateNativePlayer();
			status3 = _nativeStatus;
			if (status3 == Status.Playing)
			{
				int num = maxFrameDrop;
				bool frameDrop = (uint)num >> 31 << 31 != 0 || droppedFrameCount < (uint)num;
				bool flag = this.rendererResource.UpdateFrame(playerId, _frameInfo, ref frameDrop);
				int num2;
				if (flag)
				{
					num2 = (frameDrop ? 1 : 0);
					while (num2 != 0)
					{
						int num3 = maxFrameDrop;
						uint num4 = droppedFrameCount;
						if ((uint)num3 >> 31 << 31 == 0)
						{
							if (num4 < (uint)num3)
							{
								droppedFrameCount = num4 + 1;
								if (num4 + 1 == (uint)num3)
								{
									frameDrop = false;
								}
							}
						}
						else
						{
							droppedFrameCount = num4 + 1;
						}
						flag = this.rendererResource.UpdateFrame(playerId, _frameInfo, ref frameDrop);
						if (flag)
						{
							num2 = (frameDrop ? 1 : 0);
							continue;
						}
						num2 = (frameDrop ? 1 : 0);
						break;
					}
				}
				else
				{
					num2 = (frameDrop ? 1 : 0);
				}
				if (num2 == 0 && flag)
				{
					droppedFrameCount = 0u;
				}
				isFrameInfoAvailable = isFrameInfoAvailable | flag;
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.UPDATE);
				status3 = _nativeStatus;
			}
			IL_09b2:
			if (status3 == Status.Error)
			{
				isMovieInfoAvailable = false;
				isFrameInfoAvailable = false;
				isNativeStartInvoked = false;
				subtitleSize = 0;
			}
			return;
			IL_0427:
			if (status4 != Status.ReadyForRendering && status4 != Status.Playing)
			{
				status3 = _nativeStatus;
				goto IL_09b2;
			}
			NativeMethods_Start(playerId);
			bool flag2 = isNativeInitialized;
			isNativeStartInvoked = true;
			if (flag2)
			{
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
			}
			IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.INITIALIZE);
			isNativeInitialized = true;
			goto IL_04e6;
			IL_00e8:
			NativeMethods_GetMovieInfo(playerId, _movieInfo);
			bool flag3 = enableSubtitle;
			isMovieInfoAvailable = true;
			if (flag3)
			{
				AllocateSubtitleBuffer((int)_movieInfo.maxSubtitleSize);
			}
			Shader userShader = _shaderDispatchCallback?.Invoke((!isMovieInfoAvailable) ? null : _movieInfo, additiveMode);
			RendererResource rendererResource = this.rendererResource;
			if (rendererResource != null)
			{
				if (!rendererResource.IsSuitable(playerId, _movieInfo, additiveMode, userShader))
				{
					this.rendererResource.Dispose();
					isFrameInfoAvailable = false;
					this.rendererResource = null;
				}
				RendererResource rendererResource2 = this.rendererResource;
				if (rendererResource2 != null)
				{
					rendererResource2.SetApplyTargetAlpha(applyTargetAlpha);
					this.rendererResource.SetUiRenderMode(uiRenderMode);
					this.rendererResource.AttachToPlayer(playerId);
					status4 = internalrequiredStatus;
					if (status4 != Status.Ready)
					{
						goto IL_0427;
					}
					goto IL_04e6;
				}
			}
			this.rendererResource = RendererResourceFactory.DispatchAndCreate(playerId, _movieInfo, additiveMode, userShader);
			RendererResource rendererResource3 = this.rendererResource;
			if (rendererResource3 != null)
			{
				rendererResource3.SetApplyTargetAlpha(applyTargetAlpha);
				this.rendererResource.SetUiRenderMode(uiRenderMode);
				this.rendererResource.AttachToPlayer(playerId);
				status4 = internalrequiredStatus;
				if (status4 != Status.Ready)
				{
					goto IL_0427;
				}
			}
			else
			{
				Stop();
				return;
			}
			IL_04e6:
			UpdateNativePlayer();
			status3 = _nativeStatus;
			if (status3 == Status.Playing)
			{
				goto IL_06b6;
			}
			if (status3 != Status.Ready)
			{
				goto IL_09b2;
			}
			status = internalrequiredStatus;
			IL_05cc:
			if (status != Status.ReadyForRendering && status != Status.Playing)
			{
				status3 = _nativeStatus;
				goto IL_09b2;
			}
			if (!isNativeStartInvoked)
			{
				NativeMethods_Start(playerId);
				bool flag4 = isNativeInitialized;
				isNativeStartInvoked = true;
				if (flag4)
				{
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
				}
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.INITIALIZE);
				isNativeInitialized = true;
			}
			goto IL_06b6;
		}

		[IteratorStateMachine(typeof(_003CIssuePluginUpdatesForFrames_003Ed__158))]
		private IEnumerator IssuePluginUpdatesForFrames(int frameCount, MonoBehaviour playerHolder, bool destroy, int playerId)
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003CIssuePluginUpdatesForFrames_003Ed__158 obj = new _003CIssuePluginUpdatesForFrames_003Ed__158(0);
			obj._003C_003E4__this = this;
			obj.frameCount = frameCount;
			obj.playerHolder = playerHolder;
			obj.destroy = destroy;
			obj.playerId = playerId;
			return obj;
		}

		private void PrepareNativePlayer()
		{
			if (cuePointCallback != null)
			{
				NativeMethods_SetCuePointCallback(playerId, CuePointCallbackFromNative);
			}
			NativeMethods_Prepare(playerId);
		}

		private void UpdateNativePlayer()
		{
			updatingPlayer = this;
			int player_id = playerId;
			int num = subtitleBufferSize;
			int num2 = NativeMethods_Update(player_id);
			bool hasValue = ((Status?)lastNativeStatus).HasValue;
			_nativeStatus = (Status)num2;
			if (hasValue)
			{
				Status? status = lastNativeStatus;
				if (status.HasValue && num2 == (int)status.GetValueOrDefault() && !isPreparingForRendering)
				{
					goto IL_0119;
				}
			}
			Status? status2 = null;
			lastNativeStatus = (Status)num2;
			InvokePlayerStatusCheck();
			IL_0119:
			subtitleSize = num;
			updatingPlayer = null;
			if (!isNativeInitialized || (_nativeStatus | Status.StopProcessing) != Status.StopProcessing)
			{
				return;
			}
			bool flag = isStoppingForSeek;
			isNativeInitialized = false;
			if (flag)
			{
				RendererResource rendererResource = this.rendererResource;
				if (rendererResource == null)
				{
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
				}
				else if (!rendererResource.ShouldSkipDestroyOnStopForSeek())
				{
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
				}
			}
			else
			{
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
			}
		}

		private void InvokePlayerStatusCheck()
		{
			Status status = this.status;
			if (((Status?)lastPlayerStatus).HasValue)
			{
				Status? status2 = lastPlayerStatus;
				if (status2.HasValue && status == status2.GetValueOrDefault())
				{
					return;
				}
			}
			Status? status3 = null;
			status3 = status;
			StatusChangeCallback statusChangeCallback = this.statusChangeCallback;
			lastPlayerStatus = status3;
			statusChangeCallback?.Invoke(status);
			if (isPreparingForRendering && this.status != Status.Prep)
			{
				isPreparingForRendering = false;
			}
		}

		private void AllocateSubtitleBuffer(int size)
		{
			int num = subtitleBufferSize;
			if (num < size)
			{
				DeallocateSubtitleBuffer();
				IntPtr intPtr = Marshal.AllocHGlobal(size);
				subtitleBufferSize = size;
				subtitleBuffer = intPtr;
				subtitleSize = 0;
				num = size;
			}
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				Marshal.WriteByte(subtitleBuffer, num2, 0);
				if (num2 + 1 >= subtitleBufferSize)
				{
					break;
				}
				num2++;
			}
		}

		private void DeallocateSubtitleBuffer()
		{
			IntPtr intPtr = subtitleBuffer;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				Marshal.FreeHGlobal(intPtr);
				subtitleBuffer = (nint)0;
				subtitleBufferSize = 0;
				subtitleSize = 0;
			}
		}

		internal void SetupPlayerHolder()
		{
			if (Application.isPlaying)
			{
				playerHolder = new GameObject("CriManaMovieResources").AddComponent<CriManaMoviePlayerHolder>();
				playerHolder.player = this;
			}
		}

		[MonoPInvokeCallback(typeof(CuePointCallbackFromNativeDelegate))]
		private static void CuePointCallbackFromNative(IntPtr ptr1, IntPtr ptr2, [In] ref EventPoint eventPoint)
		{
			updatingPlayer.cuePointCallback?.Invoke(ref eventPoint);
		}

		internal static int NativeMethods_Create()
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREE5AC382C"))
			{
				return CRIWAREE5AC382C();
			}
		}

		internal static int NativeMethods_CreateWithParameters(bool useAtomExPlayer, uint maxPathLength)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREA2D1A6EF"))
			{
				return CRIWAREA2D1A6EF(useAtomExPlayer, maxPathLength);
			}
		}

		internal static IntPtr NativeMethods_GetAtomExPlayerByTrackId(int player_id, uint track_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE0E1609DE"))
			{
				return CRIWARE0E1609DE(player_id, track_id);
			}
		}

		internal void NativeMethods_Stop(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREF9412530"))
			{
				CRIWAREF9412530(player_id);
			}
		}

		internal void NativeMethods_Pause(int player_id, int sw)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE33E1D9B0"))
			{
				CRIWARE33E1D9B0(player_id, sw);
			}
		}

		internal static bool NativeMethods_IsPaused(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREC3791259"))
			{
				return CRIWAREC3791259(player_id);
			}
		}

		internal static void NativeMethods_SetFile(int player_id, IntPtr binder, string path)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE126D4FA9"))
			{
				CRIWARE126D4FA9(player_id, binder, path);
			}
		}

		internal static bool NativeMethods_EntryFile(int player_id, IntPtr binder, string path, bool repeat)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREF73062C5"))
			{
				return CRIWAREF73062C5(player_id, binder, path, repeat);
			}
		}

		internal static void NativeMethods_SetData(int player_id, IntPtr data, long datasize)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE8F586480"))
			{
				CRIWARE8F586480(player_id, data, datasize);
			}
		}

		internal static bool NativeMethods_EntryData(int player_id, IntPtr data, long datasize, bool repeat)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREDD2CF736"))
			{
				return CRIWAREDD2CF736(player_id, data, datasize, repeat);
			}
		}

		internal static void NativeMethods_SetContentId(int player_id, IntPtr binder, int content_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE4275D006"))
			{
				CRIWARE4275D006(player_id, binder, content_id);
			}
		}

		internal static bool NativeMethods_EntryContentId(int player_id, IntPtr binder, int content_id, bool repeat)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE1B2969C5"))
			{
				return CRIWARE1B2969C5(player_id, binder, content_id, repeat);
			}
		}

		internal void NativeMethods_Loop(int player_id, int sw)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREF42F8798"))
			{
				CRIWAREF42F8798(player_id, sw);
			}
		}

		internal static void NativeMethods_SetAudioBaseConcatenation(int player_id, bool flag)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE68732A6F"))
			{
				CRIWARE68732A6F(player_id, flag);
			}
		}

		internal static void NativeMethods_SetMasterTimerType(int player_id, TimerType timer_type)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE32D25E82"))
			{
				CRIWARE32D25E82(player_id, timer_type);
			}
		}

		internal static void NativeMethods_SetMaxPictureDataSize(int player_id, uint max_data_size)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE55625288"))
			{
				CRIWARE55625288(player_id, max_data_size);
			}
		}

		internal static void NativeMethods_SetVolume(int player_id, float vol)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARED61936A8"))
			{
				CRIWARED61936A8(player_id, vol);
			}
		}

		internal static void NativeMethods_SetUserTime(int player_id, ulong user_count, ulong user_unit)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE18578E33"))
			{
				CRIWARE18578E33(player_id, user_count, user_unit);
			}
		}

		internal static IntPtr NativeMethods_GetRenderEventFunc()
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("criWareUnity_GetRenderEventFunc"))
			{
				return criWareUnity_GetRenderEventFunc();
			}
		}

		internal static void NativeMethods_Destroy(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE263887C1"))
			{
				CRIWARE263887C1(player_id);
			}
		}

		internal static void NativeMethods_SyncUpdate(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARED7124F9F"))
			{
				CRIWARED7124F9F(player_id);
			}
		}

		internal static void NativeMethods_GetMovieInfo(int player_id, [Out] MovieInfo movie_info)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE8FCC2A1A"))
			{
				CRIWARE8FCC2A1A(player_id, movie_info);
			}
		}

		internal void NativeMethods_Start(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWAREDCA023F6"))
			{
				CRIWAREDCA023F6(player_id);
			}
		}

		internal void NativeMethods_Prepare(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE68C0F152"))
			{
				CRIWARE68C0F152(player_id);
			}
		}

		internal static int NativeMethods_Update(int player_id)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE35E3E992"))
			{
				return CRIWARE35E3E992(player_id);
			}
		}

		internal static void NativeMethods_SetCuePointCallback(int player_id, CuePointCallbackFromNativeDelegate cbfunc)
		{
			CriDurationMeasurementScope criDurationMeasurementScope = default;
			using (new CriDurationMeasurementScope("CRIWARE2B7C0A31"))
			{
				CRIWARE2B7C0A31(player_id, cbfunc);
			}
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREE5AC382C)]
		internal static extern int CRIWAREE5AC382C();

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREA2D1A6EF)]
		internal static extern int CRIWAREA2D1A6EF(bool useAtomExPlayer, uint maxPathLength);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE263887C1)]
		internal static extern void CRIWARE263887C1(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE126D4FA9)]
		internal static extern void CRIWARE126D4FA9(int player_id, IntPtr binder, string path);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4275D006)]
		internal static extern void CRIWARE4275D006(int player_id, IntPtr binder, int content_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE8F586480)]
		internal static extern void CRIWARE8F586480(int player_id, IntPtr data, long datasize);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREF73062C5)]
		internal static extern bool CRIWAREF73062C5(int player_id, IntPtr binder, string path, bool repeat);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE1B2969C5)]
		internal static extern bool CRIWARE1B2969C5(int player_id, IntPtr binder, int content_id, bool repeat);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREDD2CF736)]
		internal static extern bool CRIWAREDD2CF736(int player_id, IntPtr data, long datasize, bool repeat);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE2B7C0A31)]
		internal static extern void CRIWARE2B7C0A31(int player_id, CuePointCallbackFromNativeDelegate cbfunc);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE8FCC2A1A)]
		internal static extern void CRIWARE8FCC2A1A(int player_id, [Out] MovieInfo movie_info);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE35E3E992)]
		internal static extern int CRIWARE35E3E992(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE68C0F152)]
		internal static extern void CRIWARE68C0F152(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREDCA023F6)]
		internal static extern void CRIWAREDCA023F6(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREF9412530)]
		internal static extern void CRIWAREF9412530(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE33E1D9B0)]
		internal static extern void CRIWARE33E1D9B0(int player_id, int sw);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREC3791259)]
		internal static extern bool CRIWAREC3791259(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREF42F8798)]
		internal static extern void CRIWAREF42F8798(int player_id, int sw);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE68732A6F)]
		internal static extern void CRIWARE68732A6F(int player_id, bool flag);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE0E1609DE)]
		internal static extern IntPtr CRIWARE0E1609DE(int player_id, uint track_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARED61936A8)]
		internal static extern void CRIWARED61936A8(int player_id, float vol);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE55625288)]
		internal static extern void CRIWARE55625288(int player_id, uint max_data_size);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARED7124F9F)]
		internal static extern void CRIWARED7124F9F(int player_id);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE32D25E82)]
		internal static extern void CRIWARE32D25E82(int player_id, TimerType timer_type);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE18578E33)]
		internal static extern void CRIWARE18578E33(int player_id, ulong user_count, ulong user_unit);

		[DllImport("cri_ware_unity")]
		internal static extern IntPtr criWareUnity_GetRenderEventFunc();
	}
}
