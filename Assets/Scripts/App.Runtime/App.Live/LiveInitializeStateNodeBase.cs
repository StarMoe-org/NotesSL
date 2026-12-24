using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using App.LiveBase;
using App.LiveLogic;
using App.Master;
using App.Utility;
using Cysharp.Threading.Tasks;
using Fwk;
using Fwk.Generic;
using UnityEngine;

namespace App.Live
{
	public abstract class LiveInitializeStateNodeBase : LiveStateNodeBase
	{
		private bool _isInitialized;

		private bool _isBackgroundWarmedUp;

		private CancellationTokenSource _cancellationSource;

		protected LiveInitializeStateNodeBase(LiveStateProperty property)
			: base(property)
		{
		}

		public sealed override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			LiveDebugServiceLocator.Service.InitializeNoteDebugSettings();
			LiveStateProperty property = _property;
			_isInitialized = false;
			_isBackgroundWarmedUp = false;
			ILiveDataContainer liveDataContainer = property.LiveDataContainer;
			IReadOnlyLiveBootData bootData = property.BootData;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			IMemberDataContainer memberDataContainer = liveDataContainer.MemberDataContainer;
			LiveStateProperty property2 = _property;
			ILiveResourceContainer liveResourceContainer = property2.LiveResourceContainer;
			LiveExecutor liveExecutor = property2.LiveExecutor;
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore = bootData.Music.OverrideMusicScore;
			if (readOnlyLiveMusicScore == null)
			{
				readOnlyLiveMusicScore = CreateMusicScore(liveDataContainer.MusicScoreData, liveResourceContainer.MusicScoreBytes, bootData);
			}
			_property.UseMusicScore = readOnlyLiveMusicScore;
			liveExecutor.Initialize(isMultiLive: bootData.Gameplay.LivePlaySettings.LiveMode.IsMultiLive(), liveSettings: bootData.Gameplay.LiveSettings, scoreSettings: bootData.Gameplay.LiveScoreSettings, musicScore: readOnlyLiveMusicScore, totalPower: memberDataContainer.SelfDeckTotalPower, assistLiveSettings: bootData.Gameplay.AssistLiveSettings, comboScoreBonusMasterTable: SingletonBase<MasterLoader>.Instance.GetComboScoreBonusMasterTable());
			liveSoundPlayer.Initialize(readOnlyLiveMusicScore.NoteLineDictionary, bootData.Sound.SoundEffectSet, liveDataContainer);
			LiveStateProperty property3 = _property;
			property3.LiveViewPresenter.FullInitialize(resourceContainer: property3.LiveResourceContainer, bootData: bootData, musicScore: readOnlyLiveMusicScore, multiPlayNetworkState: property3.MultiPlayNetworkState, dataContainer: liveDataContainer, soundPlayer: liveSoundPlayer, judgementAreaOffsetProvider: liveExecutor.OffsetProvider);
			_property.InitializeGekisouController();
			ILiveInputProvider liveInputProvider = LiveInputProviderFactory.CreateScreenTouchInputProvider(_property);
			_property.SetLiveInputProvider(liveInputProvider);
			OnInitialize(param);
			_cancellationSource = new CancellationTokenSource();
			RenderOneFrame(_cancellationSource.Token).Forget();
		}

		protected abstract void OnInitialize(IStateTransitionParam param);

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			if (_isInitialized)
			{
				finiteStateMachine.ChangeState(typeof(MusicStartAnimationStateNode));
			}
		}

		public override void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			if (_isBackgroundWarmedUp)
			{
				_property.LiveViewPresenter.ManualLateUpdate(deltaTime);
			}
		}

		private async UniTask RenderOneFrame(CancellationToken ct)
		{
			try
			{
				UniTask[] array = new UniTask[2]
				{
					RenderOneFrameDerivation(ct),
					default
				};
				UniTask uniTask = _property.LiveViewPresenter.RenderOneFrameCommonView(ct);
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = uniTask;
				await UniTask.WhenAll(array);
				await _property.LiveViewPresenter.WarmUpBackgroundAndStopLoadingAsync(() =>
				{
					_isBackgroundWarmedUp = true;
				}, ct);
			}
			catch (Exception ex)
			{
				bool flag = ex is OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					UnityEngine.Debug.LogException(ex);
				}
				return;
			}
			_isInitialized = true;
		}

		protected abstract UniTask RenderOneFrameDerivation(CancellationToken ct);

		public override void Dispose()
		{
			CancellationTokenSource cancellationSource = _cancellationSource;
			if (cancellationSource != null)
			{
				cancellationSource.Cancel();
				CancellationTokenSource cancellationSource2 = _cancellationSource;
				if (cancellationSource2 == null)
				{
					_cancellationSource = null;
					return;
				}
				cancellationSource2.Dispose();
			}
			_cancellationSource = null;
		}

		public static IReadOnlyLiveMusicScore CreateMusicScore(IReadOnlyLiveMusicScoreData musicScoreData, byte[] musicScoreBytes, IReadOnlyLiveBootData bootData)
		{
			IReadOnlyLiveMusic regulatedMusic = LiveMusicUtility.GetRegulatedMusic(bootData.Gameplay.LivePlaySettings.LiveMode, bootData.Music.OverrideMusicData, bootData.Music.UseMusic);
			return MusicScoreLoadUtility.CreateLiveMusicScore(gekisouMissionTypeList: LiveMusicUtility.GetGekisouMissionTypes(regulatedMusic), musicScoreBytes: musicScoreBytes, music: regulatedMusic, masterLiveMusicLevel: musicScoreData.MusicScoreLevel, difficulty: bootData.Music.MusicScoreDifficulty, scoreRankTable: bootData.Music.ScoreRankTable, noteSettings: bootData.Gameplay.LiveSettings.NoteSettings, scoreSettings: bootData.Gameplay.LiveScoreSettings);
		}
	}
}
