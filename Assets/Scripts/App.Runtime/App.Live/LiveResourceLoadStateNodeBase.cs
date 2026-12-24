using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Master;
using App.Utility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk;
using Fwk.Generic;
using Fwk.Sound;
using LiveLogger;

namespace App.Live
{
	public abstract class LiveResourceLoadStateNodeBase : LiveStateNodeBase
	{
		private enum LoadingStatus
		{
			Idle,
			Downloading,
			Loading,
			Completed,
			Failed
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadResource_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LiveResourceLoadStateNodeBase _003C_003E4__this;

			public CancellationToken ct;

			internal TimeoutController _003CtimeoutController_003E5__2;

			internal CancellationTokenSource _003ClinkedCts_003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					LiveResourceLoadStateNodeBase liveResourceLoadStateNodeBase = default;
					float loadTimeoutSec = default;
					UniTask.Awaiter awaiter;
					CancellationToken token = default;
					TimeoutController timeoutController = default;
					int num2;
					if (num != 0)
					{
						if (num != 1)
						{
							liveResourceLoadStateNodeBase = _003C_003E4__this;
							loadTimeoutSec = liveResourceLoadStateNodeBase.LoadTimeoutSec;
							if (loadTimeoutSec <= 0f)
							{
								UniTask task = liveResourceLoadStateNodeBase.LoadResourceCore(ct, null);
								if (task.Status != UniTaskStatus.Pending)
								{
									awaiter = new UniTask.Awaiter(in task);
									goto IL_0799;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							_003CtimeoutController_003E5__2 = new TimeoutController();
							if (num != 1)
							{
								token = ct;
								timeoutController = _003CtimeoutController_003E5__2;
								num2 = 0;
								goto IL_0113;
							}
						}
						num2 = 1;
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						goto IL_0799;
					}
					IL_0113:
					bool flag = default;
					bool flag3 = default;
					Exception ex3;
					try
					{
						int num3;
						UniTask.Awaiter awaiter4 = default;
						bool flag2 = default;
						switch (num2)
						{
						default:
						{
							flag = (uint)num >> 31 != 0;
							TimeSpan timeout = TimeSpan.FromSeconds(loadTimeoutSec);
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							CancellationToken token2 = timeoutController.Timeout(timeout);
							flag = (uint)num >> 31 != 0;
							_003ClinkedCts_003E5__3 = CancellationTokenSource.CreateLinkedTokenSource(token, token2);
							flag = (uint)num >> 31 != 0;
							if (num != 1)
							{
								num3 = 0;
								break;
							}
							goto case 1;
						}
						case 1:
						{
							UniTask.Awaiter awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							awaiter4 = awaiter3;
							flag2 = true;
							num3 = 1;
							break;
						}
						}
						Exception ex;
						try
						{
							switch (num3)
							{
							default:
							{
								CancellationTokenSource cancellationTokenSource = _003ClinkedCts_003E5__3;
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								CancellationToken token3 = cancellationTokenSource.Token;
								TimeoutController timeoutController2 = _003CtimeoutController_003E5__2;
								flag3 = (uint)num >> 31 != 0;
								UniTask task2 = liveResourceLoadStateNodeBase.LoadResourceCore(token3, timeoutController2);
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								if (task2.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task2);
									flag2 = flag3;
									awaiter4 = awaiter5;
									break;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new UniTask.Awaiter(in task2);
								flag3 = false;
								UniTask.Awaiter awaiter6 = new UniTask.Awaiter(in task2);
								flag3 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
								goto IL_04ae;
							}
							case 1:
								break;
							}
							flag3 = flag2;
							awaiter4.GetResult();
							flag3 = flag2;
							ex = null;
							num4 = 7;
						}
						catch (Exception ex2)
						{
							ex = ex2;
							num4 = 0;
						}
						goto IL_0529;
						IL_04ae:
						flag3 = false;
						num4 = 6;
						ex = null;
						IL_0529:
						if (flag3)
						{
							CancellationTokenSource cancellationTokenSource2 = _003ClinkedCts_003E5__3;
							if (cancellationTokenSource2 != null)
							{
								flag = flag3;
								((IDisposable)cancellationTokenSource2).Dispose();
							}
						}
						if (ex != null)
						{
							flag = flag3;
							throw ex;
						}
						ex3 = null;
					}
					catch (Exception ex4)
					{
						ex3 = ex4;
						flag3 = flag;
						num4 = 0;
					}
					if (flag3)
					{
						((IDisposable)_003CtimeoutController_003E5__2)?.Dispose();
					}
					if (ex3 == null)
					{
						goto IL_07e2;
					}
					throw ex3;
					IL_0799:
					awaiter.GetResult();
				}
				catch (Exception ex5)
				{
					exception = ex5;
					goto IL_082e;
				}
				goto IL_0870;
				IL_07e2:
				if (num4 != 7)
				{
					if (num4 != 0)
					{
						return;
					}
					exception = null;
					goto IL_082e;
				}
				IL_0870:
				_003C_003E1__state = -2;
				_003CtimeoutController_003E5__2 = null;
				_003ClinkedCts_003E5__3 = null;
				_003C_003Et__builder.SetResult();
				return;
				IL_082e:
				_003C_003E1__state = -2;
				_003CtimeoutController_003E5__2 = null;
				_003ClinkedCts_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private LoadingStatus _loadingStatus;

		private bool _isLoadFailedHandled;

		private bool _isLoadCompletedHandled;

		private CancellationTokenSource _cancellationTokenSource;

		private LiveResourceLoader _loader;

		private LiveSoundCueSheetLoader _cueSheetLoader;

		private ILiveResourceContainer _loadedContainer;

		protected abstract Type NextStateType { get; }

		protected abstract float LoadTimeoutSec { get; }

		protected bool IsLoadTimedOut { get; private set; }

		protected LiveResourceLoadStateNodeBase(LiveStateProperty property)
			: base(property)
		{
		}

		public sealed override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_isLoadFailedHandled = false;
			_isLoadCompletedHandled = false;
			CancelLoad();
			_cancellationTokenSource = new CancellationTokenSource();
			LoadResource(_cancellationTokenSource.Token).Forget();
		}

		public sealed override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			float progress;
			switch (_loadingStatus)
			{
			case LoadingStatus.Downloading:
				progress = _loader.DownloadProgress * 0.8f;
				break;
			case LoadingStatus.Idle:
				progress = 0f;
				break;
			case LoadingStatus.Failed:
				if (!_isLoadFailedHandled)
				{
					_isLoadFailedHandled = true;
					OnLoadFailed(finiteStateMachine);
				}
				return;
			default:
				if (!_isLoadCompletedHandled)
				{
					LiveStateProperty property = _property;
					_isLoadCompletedHandled = true;
					property.LiveResourceContainer = _loadedContainer;
					finiteStateMachine.ChangeState(NextStateType);
				}
				return;
			case LoadingStatus.Loading:
				progress = CalculateLoadingPhaseProgress();
				break;
			}
			OnUpdateProgress(progress);
		}

		public sealed override void Exit(IFiniteStateMachine finiteStateMachine)
		{
			base.Exit(finiteStateMachine);
			CancelLoad();
			_loadingStatus = LoadingStatus.Idle;
		}

		public override void Dispose()
		{
			CancelLoad();
			_loader?.Dispose();
			_cueSheetLoader?.Dispose();
			_loadingStatus = LoadingStatus.Idle;
		}

		private float CalculateLoadingPhaseProgress()
		{
			float num = _loader.LoadingProgress;
			if (_loader.HasDownloadedInLastRequest)
			{
				num = num * 0.19999999f + 0.8f;
			}
			return num;
		}

		private void CancelLoad()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
				_cancellationTokenSource = null;
			}
		}

		[AsyncStateMachine(typeof(_003CLoadResource_003Ed__25))]
		private UniTask LoadResource(CancellationToken ct)
		{
			_003CLoadResource_003Ed__25 obj = new _003CLoadResource_003Ed__25
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private async UniTask LoadResourceCore(CancellationToken ct, TimeoutController timeoutController)
		{
			IsLoadTimedOut = false;
			bool flag;
			try
			{
				_loadingStatus = LoadingStatus.Downloading;
				LiveResourceLoader loader = GetResourceLoader();
				_loader = loader;
				ILiveResourceLoadParameter loadParam = CreateLoadParameter();
#if UNITY_WEBGL && !UNITY_EDITOR
				// NotesSL: the page plays its own copies of the sounds (SoundCueSheetLoader.LoadPageCueSheet), so the game's are not downloaded.
				List<string> seAndVoiceCueSheetAddresses = new List<string>();
#else
				LiveStateProperty property = _property;
				List<string> seAndVoiceCueSheetAddresses = LiveSoundCueSheetLoader.GetSeAndVoiceCueSheetAddresses(property.BootData, property.LiveDataContainer);
				long musicMasterSoundId = _property.BootData.Music.UseMusic.MusicMasterSoundId;
				if (musicMasterSoundId >= 1L)
				{
					seAndVoiceCueSheetAddresses.Add(LiveSoundCueSheetLoader.GetCueSheetAddressFromSoundId(musicMasterSoundId));
				}
#endif
				await loader.DownloadLiveAssets(loadParam, ct, seAndVoiceCueSheetAddresses);
				_loadingStatus = LoadingStatus.Loading;
				_cueSheetLoader = new LiveSoundCueSheetLoader(SingletonBehaviour<SoundManager>.Instance);
				LiveStateProperty property2 = _property;
				UniTask uniTask = _cueSheetLoader.LoadAsync(property2.BootData, property2.LiveDataContainer, ct);
				UniTask<ILiveResourceContainer> uniTask2 = loader.LoadLiveResource(loadParam, ct);
				UniTask[] array = new UniTask[2]
				{
					uniTask,
					default
				};
				UniTask uniTask3 = uniTask2;
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = uniTask3;
				await UniTask.WhenAll(array);
				_loadedContainer = loader.LoadedLiveResourceContainerCache;
				if (_loadedContainer != null)
				{
					_loadingStatus = LoadingStatus.Completed;
					return;
				}
				flag = timeoutController?.IsTimeout() ?? false;
			}
			catch (Exception ex)
			{
				bool flag2 = ex is OperationCanceledException;
				if (!flag2)
				{
				}
				if (flag2)
				{
					IsLoadTimedOut = timeoutController?.IsTimeout() ?? false;
					_loadingStatus = LoadingStatus.Failed;
				}
				else
				{
					IsLoadTimedOut = timeoutController?.IsTimeout() ?? false;
					_loadingStatus = LoadingStatus.Failed;
					LiveLog.LogException(ex);
				}
				return;
			}
			IsLoadTimedOut = flag;
			_loadingStatus = LoadingStatus.Failed;
		}

		protected abstract void OnLoadFailed(IFiniteStateMachine finiteStateMachine);

		protected abstract ILiveResourceLoadParameter CreateLoadParameter();

		protected abstract void OnUpdateProgress(float progress);

		public static LiveResourceLoadParameter CreateCommonLoadParameter(long musicId, IReadOnlyLiveMusicScoreData musicScoreData, IMemberDataContainer memberDataContainer, ISkillDataContainer skillDataContainer, IReadOnlyDictionary<long, ILiveCharacter> liveCharacterDictionary, bool isGekisouEnable, GekisouEffectMode gekisouEffectMode, bool isShowLiveSkillEffect, LiveMode liveMode, long noteSkinId, long noteSkinEffectId, long liveSkinId, LiveScreenMode screenMode, MvQuality mvQuality)
		{
			LiveResourceLoadParameter liveResourceLoadParameter = new LiveResourceLoadParameter();
			liveResourceLoadParameter.IsGekisouEnabled = isGekisouEnable;
			liveResourceLoadParameter.ScreenMode = screenMode;
			liveResourceLoadParameter.LiveMode = liveMode;
			liveResourceLoadParameter.GekisouEffectMode = gekisouEffectMode;
			liveResourceLoadParameter.IsShowLiveSkillEffect = isShowLiveSkillEffect;
			liveResourceLoadParameter.MusicScoreData = musicScoreData;
			liveResourceLoadParameter.MemberDataContainer = memberDataContainer;
			liveResourceLoadParameter.SkillDataContainer = skillDataContainer;
			List<long> list = new List<long>();
			List<long> list2 = new List<long>(5);
			int num = 0;
			while (num < memberDataContainer.SelfMemberList.Count)
			{
				ILiveCharacter liveCharacter = liveCharacterDictionary[memberDataContainer.SelfMemberList[num].CharacterID];
				if ((uint)(screenMode + -4) <= 4294967293u)
				{
					list2.Add(liveCharacter.CharacterAssetId);
					if (isGekisouEnable)
					{
						goto IL_0185;
					}
				}
				else if (isGekisouEnable)
				{
					goto IL_0185;
				}
				num++;
				continue;
				IL_0185:
				list.Add(liveCharacter.PerformanceTimeVideoId);
				num++;
			}
			liveResourceLoadParameter.GekisouVideoIdOrderList = list;
			liveResourceLoadParameter.UseCharacterAssetIdList = list2;
			liveResourceLoadParameter.NoteSkinId = noteSkinId;
			liveResourceLoadParameter.NoteEffectSkinId = noteSkinEffectId;
			liveResourceLoadParameter.LiveSkinId = liveSkinId;
			if (musicId >= 1L)
			{
				MasterLiveMusic liveMusic = SingletonBase<MasterLoader>.Instance.GetLiveMusic(musicId);
				if (liveMusic != null)
				{
					liveResourceLoadParameter.MusicJacketAssetAddressPath = liveMusic.GetJacketAssetAddress();
				}
				liveResourceLoadParameter.LiveBackgroundMovieId = GetMovieId(screenMode, liveMusic, memberDataContainer.SelfMemberList[2].BandID, mvQuality);
			}
			return liveResourceLoadParameter;
		}

		private static long GetMovieId(LiveScreenMode screenMode, MasterLiveMusic musicMaster, long bandId, MvQuality mvQuality)
		{
			if (screenMode == LiveScreenMode.LightWeight)
			{
				return 0L;
			}
			if (musicMaster == null)
			{
				return 0L;
			}
			if ((screenMode | LiveScreenMode.MV) == LiveScreenMode.MV)
			{
				long num = musicMaster.MusicVideoIDs.RandomElement();
				if (num != 0L)
				{
					return num;
				}
			}
			LiveVideoPattern vjVideoPattern = musicMaster.VjVideoPattern;
			return SingletonBase<MasterLoader>.Instance.Get<MasterLiveStageVideoBox>().GetByStageIdAndPattern(bandId, vjVideoPattern)?.VideoID ?? 0L;
		}

		protected virtual LiveResourceLoader GetResourceLoader()
		{
			return new LiveResourceLoader();
		}
	}
}
