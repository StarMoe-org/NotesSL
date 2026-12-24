using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.Generic;
using App.Live.Background;
using App.Live.GameView;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Master;
using App.Network;
using App.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Rendering;
using Fwk.Video;
using LiveLogger;
using SiriusAsset;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using ZLinq;

namespace App.Live.Presenter
{
	public sealed class LiveViewPresenter : IDisposable, ILivePausable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CStopMVVideoAsync_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LiveViewPresenter _003C_003E4__this;

			public CancellationToken ct;

			internal CancellationTokenSource _003CtimeoutCts_003E5__2;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					LiveViewPresenter liveViewPresenter = default;
					int num2;
					CancellationTokenSource cancellationTokenSource = default;
					if (num != 0)
					{
						liveViewPresenter = _003C_003E4__this;
						liveViewPresenter._liveView.MVVideoImage.Stop();
						_003CtimeoutCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
						if (num == 0)
						{
							num2 = 0;
						}
						else
						{
							cancellationTokenSource = _003CtimeoutCts_003E5__2;
							num2 = 1;
						}
					}
					else
					{
						num2 = 0;
					}
					bool flag = default;
					Exception ex = default;
					bool flag3 = default;
					Exception ex2;
					try
					{
						int num3;
						UniTask.Awaiter awaiter2 = default;
						bool flag2 = default;
						switch (num2)
						{
						case 1:
						{
							flag = (uint)num >> 31 != 0;
							ex = null;
							TimeSpan delay = TimeSpan.FromSeconds(3.0);
							flag = (uint)num >> 31 != 0;
							ex = null;
							flag = (uint)num >> 31 != 0;
							ex = null;
							cancellationTokenSource.CancelAfter(delay);
							if (num == 0)
							{
								goto default;
							}
							num3 = 0;
							break;
						}
						default:
						{
							UniTask.Awaiter awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							awaiter2 = awaiter;
							flag2 = true;
							num3 = 1;
							break;
						}
						}
						try
						{
							switch (num3)
							{
							default:
							{
								flag3 = (uint)num >> 31 != 0;
								Func<bool> predicate = liveViewPresenter._003CStopMVVideoAsync_003Eb__39_0;
								flag3 = (uint)num >> 31 != 0;
								CancellationTokenSource cancellationTokenSource2 = _003CtimeoutCts_003E5__2;
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								CancellationToken token = cancellationTokenSource2.Token;
								flag3 = (uint)num >> 31 != 0;
								UniTask task = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, token);
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								if (task.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
									flag2 = flag3;
									awaiter2 = awaiter3;
									break;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag3 = false;
								UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
								flag3 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								goto IL_066a;
							}
							case 1:
								break;
							}
							flag3 = flag2;
							awaiter2.GetResult();
							flag3 = flag2;
							ex2 = null;
							num4 = 10;
							exception = null;
						}
						catch (Exception ex3)
						{
							flag = flag3;
							ex = null;
							bool flag4 = ex3 is OperationCanceledException;
							flag = flag3;
							ex = null;
							if (flag4)
							{
								flag = flag3;
								ex = ex3;
								flag = flag3;
								ex = ex3;
								if (!ct.IsCancellationRequested)
								{
									flag = flag3;
									ex = ex3;
									flag = flag3;
									ex = ex3;
									flag = flag3;
									ex = ex3;
									LiveLog.LogError("[LiveViewPresenter] StopMVVideoAsync timed out.", LiveCategory.Exeption, throwException: false);
								}
								goto IL_069b;
							}
							flag = flag3;
							ex = null;
							throw ex3;
						}
					}
					catch (Exception ex4)
					{
						ex2 = ex4;
						flag3 = flag;
						num4 = 0;
						exception = ex;
					}
					goto IL_06b4;
					IL_066a:
					flag3 = false;
					ex2 = null;
					num4 = 6;
					exception = null;
					goto IL_06b4;
					IL_069b:
					ex2 = null;
					num4 = 10;
					exception = null;
					IL_06b4:
					if (flag3)
					{
						((IDisposable)_003CtimeoutCts_003E5__2)?.Dispose();
					}
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (Exception ex5)
				{
					exception = ex5;
					goto IL_07e0;
				}
				switch (num4)
				{
				default:
					return;
				case 10:
					_003C_003E1__state = -2;
					_003CtimeoutCts_003E5__2 = null;
					_003C_003Et__builder.SetResult();
					return;
				case 0:
					break;
				}
				IL_07e0:
				_003C_003E1__state = -2;
				_003CtimeoutCts_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private readonly LiveView _liveView;

		private readonly LiveBackgroundViewPresenter _backgroundViewPresenter;

		private readonly LiveUIViewPresenter _uiViewPresenter;

		private readonly LiveUIBattleLiveViewPresenter _uiBattleLiveViewPresenter;

		private IReadOnlyLivePlaySettings _livePlaySettings;

		private LiveSoundPlayer _soundPlayer;

		private LiveSequencePlayer _sequencePlayer;

		private LiveViewProfiler _liveViewProfiler = new LiveViewProfiler();

		private bool _isLightweightMode;

		private bool _isLive2DMode;

		private bool _isMVOnlyMode;

		private bool _isGekisouEffectEnabled = true;

		private RenderTexture _lightWeightCompositedRt;

		private static readonly float onLuckLotHitHapticsDuration = 0.033f;

		private bool _isEnableAssist;

		private bool _playedFinishedDirection;

		private bool _finishedClearStatusDirection;

		private bool _finishedLaneOutDirection;

		private RenderTexture[] _renderTextures;

		public LiveView LiveView => _liveView;

		public LiveBackgroundViewPresenter BackgroundViewPresenter => _backgroundViewPresenter;

		public LiveUIViewPresenter UI => _uiViewPresenter;

		public bool IsFinishedFinishDirection
		{
			get
			{
				if (_finishedClearStatusDirection)
				{
					if (!_finishedLaneOutDirection)
					{
						return false;
					}
					if (_isLive2DMode)
					{
						return _backgroundViewPresenter.IsFinishedHideBackground;
					}
					return true;
				}
				return false;
			}
		}

		public LiveViewPresenter(LiveView liveView)
		{
			_liveView = liveView;
			if (liveView != null)
			{
				_backgroundViewPresenter = new LiveBackgroundViewPresenter(liveView.LiveBackgroundView);
				_uiViewPresenter = new LiveUIViewPresenter(liveView.LiveUIView, liveView.CountDownView);
				_uiBattleLiveViewPresenter = new LiveUIBattleLiveViewPresenter(liveView.BattleLiveView);
				CancellationTokenRegistration cancellationTokenRegistration = _liveView.destroyCancellationToken.Register(Dispose);
			}
		}

		public void FullInitialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore musicScore, IReadOnlyMultiPlayNetworkState multiPlayNetworkState, ILiveDataContainer dataContainer, ILiveResourceContainer resourceContainer, LiveSoundPlayer soundPlayer, IJudgementAreaOffsetProvider judgementAreaOffsetProvider)
		{
			bool isEnableAssistLive = bootData.Gameplay.AssistLiveSettings.IsEnableAssistLive;
			_soundPlayer = soundPlayer;
			_isEnableAssist = isEnableAssistLive;
			_livePlaySettings = bootData.Gameplay.LivePlaySettings;
			_isGekisouEffectEnabled = bootData.View.LiveGekisouViewSettings.GekisouEffectMode != GekisouEffectMode.Off;
			LiveScreenMode screenMode = bootData.View.LiveViewSettings.ScreenMode;
			_isLightweightMode = (uint)screenMode >> 1 << 1 == 2;
			_isLive2DMode = (uint)screenMode < 2u;
			int count = bootData.Music.UseMusic.MusicVideoIDs.Count;
			ILiveResourceContainer liveResourceContainer = resourceContainer;
			_isMVOnlyMode = screenMode == LiveScreenMode.MV && count > 0;
			bool flag = liveResourceContainer.LightWeightBackgroundSnapSprite != null;
			RawImage lightWeightBackgroundImage = _liveView.LightWeightBackgroundImage;
			GameObject gameObject = lightWeightBackgroundImage.gameObject;
			if (gameObject is null)
			{
				throw new NullReferenceException();
			}
			gameObject.SetActive((byte)(sbyte)((byte)((((uint)screenMode >> 1 << 1 == 2) ? 1 : 0) & 1) & (byte)(sbyte)((byte)(sbyte)((int)(byte)(((screenMode == LiveScreenMode.MV && count > 0) ? 1 : 0) & 1) | (flag ? 1 : 0)) ^ (byte)1)) != 0);
			if (((((uint)screenMode >> 1 << 1 == 2) ? 1 : 0) & 1 & (((((screenMode == LiveScreenMode.MV && count > 0) ? 1 : 0) & 1) | (flag ? 1 : 0)) ^ 1)) != 0)
			{
				ReleaseLightWeightCompositedRt();
				_lightWeightCompositedRt = TryCreateLightWeightCompositedRenderTexture(resourceContainer);
				Sprite lightWeightBackgroundStageSprite = resourceContainer.LightWeightBackgroundStageSprite;
				Texture texture = (lightWeightBackgroundImage.texture = ((_lightWeightCompositedRt != null) ? ((Texture)_lightWeightCompositedRt) : ((Texture)((lightWeightBackgroundStageSprite != null) ? lightWeightBackgroundStageSprite.texture : null))));
				_liveView.LightWeightBackgroundAspectFitter.aspectRatio = ((texture != null) ? CalculateAspectRatio(texture.width, texture.height) : 1f);
			}
			else
			{
				Sprite lightWeightBackgroundStageSprite2 = resourceContainer.LightWeightBackgroundStageSprite;
				lightWeightBackgroundImage.texture = ((lightWeightBackgroundStageSprite2 != null) ? lightWeightBackgroundStageSprite2.texture : null);
			}
			Sprite lightWeightBackgroundSnapSprite = resourceContainer.LightWeightBackgroundSnapSprite;
			GameObject gameObject2 = _liveView.LightWeightSnapImage.gameObject;
			if (gameObject2 is null)
			{
				throw new NullReferenceException();
			}
			gameObject2.SetActive((byte)((uint)(byte)((((uint)screenMode >> 1 << 1 == 2) ? ((((screenMode == LiveScreenMode.MV && count > 0) ? 1 : 0) & 1) ^ 1) : 0) & 0xFF) & (flag ? 1u : 0u)) != 0);
			_liveView.LightWeightSnapImage.sprite = lightWeightBackgroundSnapSprite;
			if (flag)
			{
				AspectRatioFitter lightWeightSnapAspectFitter = _liveView.LightWeightSnapAspectFitter;
				Rect rect = lightWeightBackgroundSnapSprite.rect;
				Rect rect2 = lightWeightBackgroundSnapSprite.rect;
				lightWeightSnapAspectFitter.aspectRatio = CalculateAspectRatio(rect.width, rect2.height);
			}
			_liveView.LightWeightShadowCanvasGroup.gameObject.SetActive(((((uint)screenMode >> 1 << 1 == 2) ? ((((screenMode == LiveScreenMode.MV && count > 0) ? 1 : 0) & 1) ^ 1) : 0) & 0xFF) != 0);
			_liveView.SetLightWeightBackgroundBrightness(bootData.View.LiveViewSettings.BackgroundBrightness);
			UIVideoImage mVVideoImage = _liveView.MVVideoImage;
			mVVideoImage.gameObject.SetActive(screenMode == LiveScreenMode.MV && count > 0);
			if (screenMode == LiveScreenMode.MV && count > 0)
			{
				SetupMVVideo(mVVideoImage, resourceContainer.LiveBackgroundMovieVideoInfo, bootData.View.LiveViewSettings.MvModeBrightness);
			}
			_liveView.LiveGameView.FullInitialize(24, bootData.View.LiveViewSettings, bootData.View.LaneViewViewSettings, bootData.Gameplay.LiveSettings.NoteSettings, bootData.Gameplay.LiveSettings.JudgementAreaOffsetSettings, resourceContainer.LiveLaneBGSprite, resourceContainer.LiveTapAreaSprite, resourceContainer.LiveNoteSkinAsset, resourceContainer.LiveNoteEffectAssetSettings, resourceContainer.LiveLaneEffectAssetSettings, resourceContainer.OutSideLineTexture, musicScore, judgementAreaOffsetProvider, (uint)screenMode >> 1 << 1 == 2, bootData.View.GetCurrentQualitySetting());
			LiveView liveView = _liveView;
			liveView.SetRenderTexture(liveView.LiveGameView.InGameRenderTexture, _liveView.LiveGameView.EffectRenderTexture);
			ApplyQualityEffectBloomSettings(bootData.View.CurrentLiveQuality);
			_uiBattleLiveViewPresenter.Initialize(bootData, musicScore, multiPlayNetworkState, dataContainer, resourceContainer, (uint)screenMode >> 1 << 1 == 2);
			UIGekisouLiveView gekisouLiveView = _liveView.GekisouLiveView;
			LiveView liveView2 = _liveView;
			gekisouLiveView.Initialize(bootData, musicScore, dataContainer, resourceContainer, liveView2.GetLiveCamera(), (ChanceNoteLotResult result, int combo) =>
			{
				_liveView.HapticFeedbackPlayer.Play(result, onLuckLotHitHapticsDuration);
				soundPlayer.PlaySe(result switch
				{
					ChanceNoteLotResult.Critical => ((uint)(combo + -1) > 2u) ? LiveSeType.LuckRushMax : ((combo + -1 == 0) ? LiveSeType.LuckCritical : ((combo + -1 != 1) ? LiveSeType.LuckRushTriple : LiveSeType.LuckRushDouble)), 
					ChanceNoteLotResult.SuperHit => LiveSeType.LuckSuperHit, 
					ChanceNoteLotResult.Hit => LiveSeType.LuckHit, 
					_ => LiveSeType.LuckMiss, 
				});
			}, OnGekisouAnimationFinished);
			LiveView liveView3 = _liveView;
			_uiViewPresenter.Initialize(bootData, musicScore, dataContainer, resourceContainer, liveView3.LiveGameView.NoteJudgementRoot3D, _liveView.LiveGameView.InGameCamera, _liveView.GameRawImageRectTransform);
			IMemberDataContainer memberDataContainer = dataContainer.MemberDataContainer;
			IReadOnlyLivePlaySettings livePlaySettings = bootData.Gameplay.LivePlaySettings;
			ILiveQualitySetting setting = bootData.View.LiveQualitySettings.GetSetting(bootData.View.CurrentLiveQuality);
			ReleaseRenderTextures();
			ComboCutInType comboCutInType = ComboCutInTypeResolver.Resolve(bootData.View.LiveViewSettings.IsShowComboEffect, (uint)screenMode >> 1 << 1 == 2);
			if ((uint)screenMode >> 1 << 1 != 2 || comboCutInType == ComboCutInType.Live2D)
			{
				_renderTextures = CreateRenderTextures(setting.ComboCameraRenderingScale);
			}
			_sequencePlayer = new LiveSequencePlayer(CreateComboCutInSequencer(comboCutInType, resourceContainer, memberDataContainer, soundPlayer), new LiveSkillCutInSequence(_liveView.SkillCutInView, soundPlayer), new GekisouStartSequence(soundPlayer: soundPlayer, container: dataContainer), _isGekisouEffectEnabled);
			_sequencePlayer.Initialize(memberDataContainer, resourceContainer, bootData.View.LiveViewSettings);
			ILiveResourceContainer liveResourceContainer2 = resourceContainer;
			_liveView.InitializeLiveTimelines(liveResourceContainer2.LiveStartTimelineAsset, resourceContainer.LiveFinishTimelineAsset, resourceContainer.LiveFinishTimelineAssetKey);
			_liveView.LiveStartCanvas.Initialize(livePlaySettings.IsGekisouEnabled, (uint)screenMode >> 1 << 1 == 2, musicScore, resourceContainer);
			int liveSettingsValueInt = SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueInt(LiveSettingType.live_side_monitor_switch_interval);
			LiveView liveView4 = _liveView;
			_backgroundViewPresenter.Initialize(liveView4.GetLiveCamera(), resourceContainer, dataContainer, bootData.View.GetCurrentQualitySetting(), bootData.View.LiveViewSettings, _livePlaySettings, (liveSettingsValueInt != 0) ? liveSettingsValueInt : 8, (uint)screenMode >> 1 << 1 == 2, _isGekisouEffectEnabled);
			_backgroundViewPresenter.SetSideScreenTexture(_renderTextures);
			LiveBackgroundCharacterResourceInfo[] liveBackgroundCharacterResourceInfos = (((uint)screenMode >> 1 << 1 != 2) ? memberDataContainer.SelfMemberList.AsValueEnumerable().Select((IMemberData m) =>
			{
				ILiveCharacter liveCharacter = dataContainer.LiveCharacterDictionary[m.CharacterID];
				return resourceContainer.LiveBackgroundCharacterDictionary[liveCharacter.CharacterAssetId];
			}).ToArray() : null);
			LiveBackgroundTimelineAsset liveBackgroundTimelineAsset = _liveView.LiveBackgroundView.TutorialTimelineAsset;
			if (livePlaySettings.LiveMode == LiveMode.Tutorial)
			{
				if (!(liveBackgroundTimelineAsset != null))
				{
					liveBackgroundTimelineAsset = _liveView.TimelineAsset;
				}
			}
			else
			{
				liveBackgroundTimelineAsset = _liveView.TimelineAsset;
			}
			_backgroundViewPresenter.Setup(bootData.View.LiveBackgroundCameraType, liveBackgroundTimelineAsset, liveBackgroundCharacterResourceInfos, bootData.View.MotionSpeedBaseBpm, bootData.View.MotionSpeedDeltaPerBpm, bootData.Music.UseMusic.PenlightColorPairs, bootData.View.LiveStageLightSetting, livePlaySettings.LiveMode);
			_liveView.GekisouLiveView.SetActive(_livePlaySettings.IsGekisouEnabled);
			_liveView.HapticFeedbackPlayer.Initialize(bootData.Sound.HapticFeedbackParameter, musicScore);
			StateInitialize();
		}

		private static void SetupMVVideo(UIVideoImage mvVideoImage, VideoInfo bgVideo, float brightness)
		{
			Vector2 videoSize = bgVideo.VideoSize;
			Vector2 videoSize2 = bgVideo.VideoSize;
			int width = Screen.width;
			int height = Screen.height;
			RectTransform rectTransform = (RectTransform)mvVideoImage.transform;
			rectTransform.pivot = new Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			float y;
			float x;
			if ((float)width / (float)height > videoSize.x / videoSize2.y)
			{
				rectTransform.anchorMin = new Vector2
				{
					x = 0.5f - videoSize.x / videoSize2.y / ((float)width / (float)height) * 0.5f
				};
				float num = videoSize.x / videoSize2.y / ((float)width / (float)height) * 0.5f + 0.5f;
				y = 1f;
				x = num;
			}
			else
			{
				rectTransform.anchorMin = new Vector2
				{
					y = 0.5f - (float)width / (float)height / (videoSize.x / videoSize2.y) * 0.5f
				};
				y = (float)width / (float)height / (videoSize.x / videoSize2.y) * 0.5f + 0.5f;
				x = 1f;
			}
			rectTransform.anchorMax = new Vector2
			{
				x = x,
				y = y
			};
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			mvVideoImage.SetBrightness(brightness);
			mvVideoImage.SetVideo(bgVideo);
			mvVideoImage.Play();
		}

		private RenderTexture[] CreateRenderTextures(float renderingScale)
		{
			int screenWidth = ScreenManager.ScreenWidth;
			int screenHeight = ScreenManager.ScreenHeight;
			RenderTexture[] array = new RenderTexture[2];
			int num = 0;
			long num2 = 0L;
			bool flag = true;
			while (true)
			{
				float num3 = (float)Math.Ceiling((float)screenWidth * renderingScale * 0.5f);
				int width;
				if (num3 == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num4 = num3;
					width = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int height;
				if ((float)Math.Ceiling((float)screenHeight * renderingScale) == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float num5 = (float)Math.Ceiling((float)screenHeight * renderingScale);
					height = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
				renderTexture.depthStencilFormat = CameraTargetDepth.Format;
				renderTexture.name = string.Format("{0}_SideMonitor_{1}", "LiveViewPresenter", num);
				bool flag2 = renderTexture.Create();
				if (array == null)
				{
					throw new NullReferenceException();
				}
				if (!(renderTexture is RenderTexture))
				{
					break;
				}
				array[(nint)num2] = renderTexture;
				if (flag)
				{
					num = 1;
					num2 = 1L;
					flag = false;
					continue;
				}
				return array;
			}
			throw new ArrayTypeMismatchException();
		}

		private void ReleaseRenderTextures()
		{
			RenderTexture[] renderTextures = _renderTextures;
			if (renderTextures == null)
			{
				return;
			}
			if (renderTextures.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					RenderTexture renderTexture = renderTextures[(nint)num];
					if (renderTexture != null)
					{
						renderTexture.Release();
						UnityEngine.Object.Destroy(renderTexture);
					}
					if (num + 1L >= renderTextures.Length)
					{
						break;
					}
					num++;
				}
				_renderTextures = null;
			}
			else
			{
				_renderTextures = null;
			}
		}

		public void StateInitialize(bool immediateDefaultMotion = false)
		{
			LiveView liveView = _liveView;
			_playedFinishedDirection = false;
			_finishedClearStatusDirection = false;
			_finishedLaneOutDirection = false;
			liveView.LiveGameView.StateInitialize();
			_liveView.GekisouLiveView.StateInitialize();
			_liveView.SkillCutInView.StateInitialize();
			_sequencePlayer.CancelAll();
			_uiViewPresenter.StateInitialize();
			_backgroundViewPresenter.StateInitialize(immediateDefaultMotion);
			_liveView.ResetLiveFinishTimeline();
			_liveView.ApplyLiveStartTimelineInitialFrame();
		}

		public async UniTask RestartAsync(CancellationToken ct)
		{
			StateInitialize(immediateDefaultMotion: true);
			if (_isMVOnlyMode)
			{
				await StopMVVideoAsync(ct);
			}
			await _backgroundViewPresenter.RestartAsync(ct);
		}

		[AsyncStateMachine(typeof(_003CStopMVVideoAsync_003Ed__39))]
		private UniTask StopMVVideoAsync(CancellationToken ct)
		{
			_003CStopMVVideoAsync_003Ed__39 obj = new _003CStopMVVideoAsync_003Ed__39
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public void ManualLateUpdate(float deltaTime)
		{
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.BackgroundView))
			{
				_backgroundViewPresenter.ManualLateUpdate(deltaTime);
			}
		}

		public void UpdateLiveSimulateFrame(float deltaTime, IReadOnlyMultiPlayNetworkState multiPlayNetworkState, IReadOnlyLiveFrameResult frameResult, bool skipFinishDirection = false)
		{
			LiveTrackingLogger.RecordFrame(deltaTime, frameResult.ExecutorFrameResult.GetSimulateTimeMs());
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.GameView))
			{
				_liveView.LiveGameView.UpdateFrame(frameResult);
			}
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.UIView))
			{
				_liveView.LiveUIView.UpdateLiveSimulateFrame(frameResult, deltaTime);
			}
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.HapticFeedback))
			{
				_liveView.HapticFeedbackPlayer.UpdateLiveSimulateFrame(frameResult);
			}
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.BattleLiveView))
			{
				_liveView.GekisouLiveView.ManualUpdate(deltaTime, frameResult);
			}
			if (_isLive2DMode)
			{
				using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.BackgroundView))
				{
					_backgroundViewPresenter.ManualUpdate(deltaTime, frameResult, skipFinishDirection);
				}
			}
			using (_liveViewProfiler.BeginSample(LiveViewProfiler.Type.SequencePlayer))
			{
				_sequencePlayer.ManualUpdate(frameResult);
			}
			if (!skipFinishDirection && frameResult.PresentationFrameResult.LivePhaseType == LivePhaseType.Outro)
			{
				_backgroundViewPresenter.PlayFinish();
			}
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult == null)
			{
				return;
			}
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				GekisouRangeSimulateState simulateState = gekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]).SimulateState;
				LiveBackgroundViewPresenter backgroundViewPresenter;
				bool activeCamera;
				if (simulateState != GekisouRangeSimulateState.Complete)
				{
					if (simulateState != GekisouRangeSimulateState.RangeStartFrame || !_isGekisouEffectEnabled || !_liveView.GekisouLiveView.IsEntryDirectionEnabled)
					{
						goto IL_04eb;
					}
					backgroundViewPresenter = _backgroundViewPresenter;
					activeCamera = false;
				}
				else
				{
					backgroundViewPresenter = _backgroundViewPresenter;
					activeCamera = true;
				}
				backgroundViewPresenter.SetActiveCamera(activeCamera);
				IL_04eb:
				if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
				{
					break;
				}
				num++;
			}
		}

		private IComboCutInSequencer CreateComboCutInSequencer(ComboCutInType type, ILiveResourceContainer resourceContainer, IMemberDataContainer memberDataContainer, LiveSoundPlayer soundPlayer)
		{
			return type switch
			{
				ComboCutInType.Live2D => (IComboCutInSequencer)new ComboCharacterAnimationSequencer(_liveView.LiveBackgroundView.CameraController, _liveView.ComboCharacterAnimationView, liveBackgroundView: _liveView.LiveBackgroundView, liveBackgroundViewPresenter: _backgroundViewPresenter, soundPlayer: soundPlayer, renderTextures: _renderTextures), 
				ComboCutInType.Card => new ComboCardCutInSequencer(_liveView.ComboCardCutInView, soundPlayer, resourceContainer, memberDataContainer, _liveView.LiveGameView.NoteJudgementRoot3D, _liveView.LiveGameView.InGameCamera, _liveView.GameRawImageRectTransform), 
				ComboCutInType.None => NullComboCutInSequencer.Instance, 
				_ => throw new ArgumentOutOfRangeException("type", type, null), 
			};
		}

		public UniTask RenderOneFrameCommonView(CancellationToken ct)
		{
			if (_liveView.LiveBackgroundView.isActiveAndEnabled)
			{
				UniTask[] array = new UniTask[4]
				{
					_backgroundViewPresenter.RenderOneFrame(ct),
					default,
					default,
					default
				};
				UniTask uniTask = _sequencePlayer.RenderOneFrame(ct);
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = uniTask;
				array[2] = _uiViewPresenter.RenderOneFrame(ct);
				UniTask uniTask2 = _liveView.GekisouLiveView.RenderOneFrame(ct);
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = uniTask2;
				return UniTask.WhenAll(array);
			}
			UniTask completedTask = UniTask.CompletedTask;
			UniTask completedTask2 = UniTask.CompletedTask;
			return UniTask.CompletedTask;
		}

		private async UniTask WarmUpBackgroundRenderingAsync(CancellationToken ct)
		{
			if (!_liveView.LiveBackgroundView.isActiveAndEnabled)
			{
				return;
			}
			_backgroundViewPresenter.SetMonitorCutinMeshActive(isActive: true);
			int i = 0;
			try
			{
				int num;
				do
				{
					ManualLateUpdate(Time.deltaTime);
					await UniTask.NextFrame(ct);
					num = i;
					i = num + 1;
				}
				while (num + 1 < 2);
			}
			finally
			{
				_backgroundViewPresenter.SetMonitorCutinMeshActive(isActive: false);
			}
		}

		public async UniTask WarmUpBackgroundAndStopLoadingAsync(Action onBackgroundWarmedUp, CancellationToken ct)
		{
			await WarmUpBackgroundRenderingAsync(ct);
			if (!ct.IsCancellationRequested)
			{
				onBackgroundWarmedUp();
				if (SingletonBase<LoadingContentManager>.ExistsInstance())
				{
					await SingletonBase<LoadingContentManager>.Instance.StopAsync();
				}
			}
		}

		public void OnUpdateGekisouRange(GekisouRangeSimulateState gekisouRangeSimulateState)
		{
			if (gekisouRangeSimulateState == GekisouRangeSimulateState.RangeEndFrame)
			{
				_backgroundViewPresenter.SetBaseCamera();
				_backgroundViewPresenter.NotifyCameraHardCut();
			}
		}

		public void HideUI()
		{
			_uiViewPresenter.SetActiveLiveUI(isActive: false);
			_liveView.LiveGameView.SetActive(isActive: false);
			_liveView.GekisouLiveView.SetActive(isActive: false);
		}

		public async UniTask LiveStartSequenceAsync(Action onPlayLiveStartCharacterVoice, CancellationToken ct)
		{
			_liveView.LiveGameView.ReserveTapAreaFadeIn();
			_liveView.LiveGameView.SetActive(isActive: true);
			UniTask task = _liveView.PlayLiveStartAnimation(onPlayLiveStartCharacterVoice, ct);
			while (task.Status == UniTaskStatus.Pending)
			{
				_liveView.LiveGameView.UpdateFrame();
				await UniTask.NextFrame(ct);
			}
		}

		public void PlayStartTimeline()
		{
			_backgroundViewPresenter.PlayStartTimeline();
			_backgroundViewPresenter.ForceUpdateNow();
			_uiViewPresenter.SetActiveLiveCover(isActive: false);
		}

		public void SetNoteViewProgressOffset(float progressOffset)
		{
			_liveView.LiveGameView.AllNoteView.SetNoteViewProgressOffset(progressOffset);
		}

		public void SetActiveJudgementGuide(bool isActive)
		{
			_liveView.LiveGameView.AllNoteView.SetActiveJudgementGuide(isActive);
		}

		public void SetActiveLiveUI()
		{
			bool isGekisouEnabled = _livePlaySettings.IsGekisouEnabled;
			_uiViewPresenter.SetActiveLiveCover(isActive: false);
			_uiViewPresenter.SetActiveLiveUI(isActive: true);
			_liveView.GekisouLiveView.SetActive(isGekisouEnabled);
		}

		public void OnStartMusicScore()
		{
			_backgroundViewPresenter.SetCamera(App.Live.Background.LiveBackgroundCameraType.Timeline);
			_backgroundViewPresenter.OnStartMusicScore();
			if (_isMVOnlyMode)
			{
				_liveView.MVVideoImage.Play();
			}
		}

		public void OnFinishMusicScore()
		{
			_backgroundViewPresenter.OnFinishMusicScore();
		}

		public void StartFinishDirection(IReadOnlyLiveExecutorFrameResult executorResult)
		{
			if (_playedFinishedDirection)
			{
				return;
			}
			bool isEnableAssist = _isEnableAssist;
			_playedFinishedDirection = true;
			bool isAssistFullCombo;
			bool flag;
			bool flag2;
			if (isEnableAssist)
			{
				isAssistFullCombo = executorResult.IsFullCombo;
				flag = false;
				flag2 = false;
			}
			else
			{
				flag = executorResult.IsFullCombo;
				flag2 = executorResult.IsAllPerfect;
				isAssistFullCombo = false;
			}
			ClearStatusDirection(executorResult.CurrentLife, flag, flag2, isAssistFullCombo, () =>
			{
				_finishedClearStatusDirection = true;
			});
			_liveView.PlayLaneOutAnimation(() =>
			{
				_finishedLaneOutDirection = true;
			});
			if (flag2 || flag)
			{
				if (_isLive2DMode)
				{
					_sequencePlayer.CloseComboCutIn();
				}
				_backgroundViewPresenter.ReserveFinishPullBack();
			}
		}

		public void ClearStatusDirection(int currentLife, bool isFullCombo, bool isAllPerfect, bool isAssistFullCombo = false, Action action = null)
		{
			_uiViewPresenter.ClearStatusDirection(currentLife, isFullCombo, isAllPerfect, isAssistFullCombo, action);
		}

		public UniTask DeactivateAsync()
		{
			_liveView.GetLiveCamera().gameObject.SetActive(value: false);
			return UniTask.CompletedTask;
		}

		private void OnGekisouAnimationFinished()
		{
			_backgroundViewPresenter.SetActiveCamera(isActive: true);
		}

		public void Pause()
		{
			_uiViewPresenter.Pause();
			_backgroundViewPresenter.Pause();
			_sequencePlayer.Pause();
			_liveView.LiveGameView.Pause();
			_liveView.GekisouLiveView.Pause();
		}

		public void Resume()
		{
			_uiViewPresenter.Resume();
			_backgroundViewPresenter.Resume();
			_sequencePlayer.Resume();
			_liveView.LiveGameView.Resume();
			_liveView.GekisouLiveView.Resume();
		}

		private void ApplyQualityEffectBloomSettings(LiveQuality quality)
		{
			VolumeProfile volumeProfile = _liveView.LiveGameView?.EffectVolumeProfile;
			if (!(volumeProfile == null) && volumeProfile.TryGet<Bloom>(out var component))
			{
				QualityConstants.ApplyQualityBloomMaxIterations(component, quality);
			}
		}

		public void Dispose()
		{
			ReleaseRenderTextures();
			ReleaseLightWeightCompositedRt();
			_backgroundViewPresenter?.Dispose();
			_uiViewPresenter?.Dispose();
			_uiBattleLiveViewPresenter?.Dispose();
			_liveView.HapticFeedbackPlayer.Finish();
		}

		private static float CalculateAspectRatio(float width, float height)
		{
			if (!(height > 0f))
			{
				return 1f;
			}
			return width / height;
		}

		private RenderTexture TryCreateLightWeightCompositedRenderTexture(ILiveResourceContainer resourceContainer)
		{
			LightWeightCompositeBackgroundView lightWeightCompositeBackgroundView = _liveView.LightWeightCompositeBackgroundView;
			if (lightWeightCompositeBackgroundView == null)
			{
				return null;
			}
			Texture2D jacketTexture = ((resourceContainer.MusicJacket != null) ? resourceContainer.MusicJacket.texture : null);
			Sprite lightWeightBackgroundStageSprite = resourceContainer.LightWeightBackgroundStageSprite;
			return lightWeightCompositeBackgroundView.CreateCompositedRenderTexture(jacketTexture, (lightWeightBackgroundStageSprite != null) ? lightWeightBackgroundStageSprite.texture : null);
		}

		private void ReleaseLightWeightCompositedRt()
		{
			if (!(_lightWeightCompositedRt == null))
			{
				_lightWeightCompositedRt.Release();
				UnityEngine.Object.Destroy(_lightWeightCompositedRt);
				_lightWeightCompositedRt = null;
			}
		}

		[CompilerGenerated]
		private bool _003CStopMVVideoAsync_003Eb__39_0()
		{
			return _liveView.MVVideoImage.IsStopComplete();
		}
	}
}
