using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using SiriusAsset.Live;
using UnityEngine;

namespace App.Live
{
	public class UIGekisouLiveView : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private GekisouLiveLane gekisouLiveLane;

		[SerializeField]
		private UIGekisouLiveLane _uiGekisouLiveLane;

		[SerializeField]
		private GekisouEffectView _gekisouEffectView;

		[SerializeField]
		private UIGekisouMemberCutInView _gekisouMemberCutInView;

		[SerializeField]
		private GekisouMissionLuckView _gekisouMissionLuckView;

		[SerializeField]
		private UIGekisouBonusScoreView _gekisouBonusScoreView;

		private bool _isGekisouEnabled;

		private bool _isBonusScoreViewEnabled = true;

		private bool _isEntryDirectionEnabled = true;

		private bool _isCountDownEnabled = true;

		private bool _isMissionCountKeptAfterRangeEnd;

		private IGekisouLiveLane _activeLiveLane;

		private bool _isEffectViewEnabled;

		public bool IsEntryDirectionEnabled => _isEntryDirectionEnabled;

		private void Awake()
		{
			SetActive(isActive: false);
		}

		public void Initialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore useMusicScore, ILiveDataContainer dataContainer, ILiveResourceContainer resourceContainer, Camera liveCamera, Action<ChanceNoteLotResult, int> onLuckLotHit, Action onGekisouInAnimationFinished)
		{
			if (_isGekisouEnabled = bootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				IReadOnlyList<IReadOnlyGekisouRange> gekisouRanges = useMusicScore.GetGekisouRanges();
				IReadOnlyLiveGekisouViewSettings liveGekisouViewSettings = bootData.View.LiveGekisouViewSettings;
				bool isGekisouDisplayPositionChanged = liveGekisouViewSettings.IsGekisouDisplayPositionChanged;
				GekisouEffectMode gekisouEffectMode = liveGekisouViewSettings.GekisouEffectMode;
				_activeLiveLane = ((!isGekisouDisplayPositionChanged) ? ((GekisouLiveLaneBase)gekisouLiveLane) : ((GekisouLiveLaneBase)_uiGekisouLiveLane));
				gekisouLiveLane.gameObject.SetActive(!isGekisouDisplayPositionChanged);
				_uiGekisouLiveLane.gameObject.SetActive(isGekisouDisplayPositionChanged);
				_activeLiveLane.Initialize(gekisouRanges, resourceContainer.GekisouNumberSpriteAsset, resourceContainer.GekisouRankNumberSpriteAsset, gekisouEffectMode);
				InitializeEffectView(gekisouEffectMode, resourceContainer, liveCamera, onGekisouInAnimationFinished);
				_gekisouMemberCutInView.Initialize(dataContainer, resourceContainer, gekisouEffectMode);
				_gekisouMissionLuckView.SetSpriteAssets(resourceContainer.GekisouNumberSpriteAsset);
				_gekisouMissionLuckView.Initialize(onLuckLotHit, !isGekisouDisplayPositionChanged, gekisouEffectMode);
				float gekisouLaneViewScale = liveGekisouViewSettings.GekisouLaneViewScale;
				_activeLiveLane.SetScale(gekisouLaneViewScale);
				_gekisouMissionLuckView.SetScale(gekisouLaneViewScale);
				_gekisouBonusScoreView.Initialize();
				_activeLiveLane.SetCountDownEnabled(_isCountDownEnabled);
				_activeLiveLane.SetMissionCountKeptAfterRangeEnd(_isMissionCountKeptAfterRangeEnd);
			}
		}

		private void InitializeEffectView(GekisouEffectMode effectMode, ILiveResourceContainer resourceContainer, Camera liveCamera, Action onGekisouInAnimationFinished)
		{
			GekisouEffectView gekisouEffectView = _gekisouEffectView;
			_isEffectViewEnabled = effectMode != GekisouEffectMode.Off;
			gekisouEffectView.gameObject.SetActiveFast(_isEffectViewEnabled);
			if (_isEffectViewEnabled)
			{
				GameObject gekisouEffectInstance = resourceContainer.GekisouEffectInstance;
				gekisouEffectInstance.transform.SetParent(_gekisouEffectView.transform, worldPositionStays: false);
				gekisouEffectInstance.SetActive(value: true);
				_gekisouEffectView.Initialize(gekisouEffectInstance.GetComponent<GekisouEffectAsset>(), liveCamera, resourceContainer.GekisouVideoInfo, resourceContainer.GekisouVideoAssetList, onGekisouInAnimationFinished);
			}
		}

		public void StateInitialize()
		{
			if (_isGekisouEnabled)
			{
				_activeLiveLane.StateInitialize();
				if (_isEffectViewEnabled)
				{
					_gekisouEffectView.StateInitialize();
				}
				_gekisouMemberCutInView.StateInitialize();
				_gekisouMissionLuckView.StateInitialize();
				_gekisouBonusScoreView.StateInitialize();
			}
		}

		public async UniTask RenderOneFrame(CancellationToken ct)
		{
			if (_isGekisouEnabled)
			{
				await LiveEffectWarmupUtility.RenderOneFrameAsync(gameObject, ct);
				StateInitialize();
			}
		}

		public void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			if (_isGekisouEnabled)
			{
				_activeLiveLane.ManualUpdate(deltaTime, frameResult);
				if (_isEffectViewEnabled && _isEntryDirectionEnabled)
				{
					_gekisouEffectView.ManualUpdate(frameResult.GekisouFrameResult, frameResult.PresentationFrameResult);
				}
				if (_isEntryDirectionEnabled)
				{
					_gekisouMemberCutInView.ManualUpdate(frameResult);
				}
				_gekisouMissionLuckView.ManualUpdate(deltaTime, frameResult);
				_gekisouBonusScoreView.ManualUpdate(deltaTime);
				if (frameResult != null && _isBonusScoreViewEnabled && frameResult.GekisouRankingFrameResult != null)
				{
					_gekisouBonusScoreView.Play(frameResult);
				}
			}
		}

		public void Pause()
		{
			if (_isGekisouEnabled && _isEffectViewEnabled)
			{
				_gekisouEffectView.Pause();
			}
		}

		public void Resume()
		{
			if (_isGekisouEnabled && _isEffectViewEnabled)
			{
				_gekisouEffectView.Resume();
			}
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}
