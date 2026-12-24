using System;
using System.Threading;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using Cysharp.Threading.Tasks;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public sealed class GekisouMissionLuckView : MonoBehaviour
	{
		[SerializeField]
		private LaneLuckSymbolView _laneLuckSymbolView;

		[SerializeField]
		private UILuckSymbolView _uiLuckSymbolView;

		[SerializeField]
		private LuckLaneEffectView _laneEffectView;

		[SerializeField]
		private LuckLaneEffectView _laneEffectViewLight;

		[SerializeField]
		private float _duration = 0.5f;

		[Header("スキル等による直接加算量の表示（配置位置に固定表示）")]
		[SerializeField]
		private GekisouSkillAddedValueView _addedValueView;

		[SerializeField]
		private UIGekisouSkillAddedValueView _uiAddedValueView;

		private readonly LuckScoreViewModel _viewModel = new LuckScoreViewModel();

		private CancellationTokenSource _cts = new CancellationTokenSource();

		private UniTask _currentTask = UniTask.CompletedTask;

		private Action<ChanceNoteLotResult, int> _onLuckLotHit;

		private float _elapsedTime;

		private ILuckSymbolView _activeLuckSymbolView;

		private GekisouSkillAddedValueViewBase _activeAddedValueView;

		private bool _isLaneEffectEnabled;

		private LuckLaneEffectView _activeLaneEffectView;

		public void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset)
		{
			_addedValueView.SetSpriteAssets(numberSpriteAsset);
			_uiAddedValueView.SetSpriteAssets(numberSpriteAsset);
		}

		public void Initialize(Action<ChanceNoteLotResult, int> onLuckLotHit, bool isOnLane, GekisouEffectMode effectMode)
		{
			_onLuckLotHit = onLuckLotHit;
			_isLaneEffectEnabled = effectMode != GekisouEffectMode.Off;
			_activeLaneEffectView = ((effectMode != GekisouEffectMode.Light) ? _laneEffectView : _laneEffectViewLight);
			gameObject.SetActive(value: false);
			_laneLuckSymbolView.SetActive(isOnLane);
			_uiLuckSymbolView.SetActive(!isOnLane);
			_activeAddedValueView = ((!isOnLane) ? ((GekisouSkillAddedValueViewBase)_uiAddedValueView) : ((GekisouSkillAddedValueViewBase)_addedValueView));
			_addedValueView.Initialize();
			_uiAddedValueView.Initialize();
			_activeLuckSymbolView = ((!isOnLane) ? ((ILuckSymbolView)_uiLuckSymbolView) : ((ILuckSymbolView)_laneLuckSymbolView));
			_activeLuckSymbolView.Initialize();
			_laneEffectView.Initialize();
			_laneEffectViewLight.Initialize();
			_viewModel.OnGaugeChanged = (float gauge, ChanceNoteLotResult next, bool isRush) =>
			{
				_activeLuckSymbolView.SetGauge(gauge, next, isRush);
			};
		}

		public void SetScale(float scale)
		{
			ILuckSymbolView activeLuckSymbolView = _activeLuckSymbolView;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			float x = Vector3.one.x;
			activeLuckSymbolView.SetRootScale(new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			});
			_activeLaneEffectView.SetScale(scale);
			Transform transform = _activeAddedValueView.transform;
			float x2 = Vector3.one.x;
			float y2 = Vector3.one.y;
			float z2 = Vector3.one.z;
			transform.localScale = new Vector3
			{
				x = x2 * scale,
				y = y2 * scale,
				z = z2 * scale
			};
		}

		private void OnDestroy()
		{
			_viewModel.OnGaugeChanged = null;
			_viewModel.OnScoreChanged = null;
			_onLuckLotHit = null;
			_cts.Cancel();
			_cts = null;
		}

		public void StateInitialize()
		{
			gameObject.SetActive(value: false);
			_cts.Cancel();
			_cts.Dispose();
			_cts = new CancellationTokenSource();
			_currentTask = UniTask.CompletedTask;
			_activeLuckSymbolView.ResetView();
			_activeLaneEffectView.ResetView();
			_activeAddedValueView.Initialize();
			_elapsedTime = 0f;
		}

		public void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			_viewModel.Update(deltaTime, frameResult);
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				_activeAddedValueView.ManualUpdate(gekisouFrameResult.SimulateTimeMs);
				TryShowAddedLuckPoint(gekisouFrameResult);
			}
			bool isActive = _viewModel.IsActive;
			gameObject.SetActiveFast(isActive);
			if (isActive)
			{
				_activeLuckSymbolView.ManualUpdate(deltaTime);
				_activeLaneEffectView.ManualUpdate(deltaTime);
				float elapsedTime = _elapsedTime;
				float duration = _duration;
				_elapsedTime = elapsedTime + deltaTime;
				if (elapsedTime + deltaTime < duration || !_viewModel.TryGetLotResult(out var lotResult))
				{
					return;
				}
				if (_currentTask.Status == UniTaskStatus.Pending)
				{
					_cts.Cancel();
					_cts = new CancellationTokenSource();
				}
				LuckScoreViewModel viewModel = _viewModel;
				_activeLuckSymbolView.SetLotResult(lotResult, viewModel.RushCombo);
				LuckScoreViewModel viewModel2 = _viewModel;
				_activeLuckSymbolView.SetGauge(viewModel2.GaugeValue, viewModel2.Next, viewModel2.IsRushMode);
				if (lotResult == ChanceNoteLotResult.Critical)
				{
					if (!_isLaneEffectEnabled)
					{
						_activeLaneEffectView.ResetView();
					}
					else
					{
						_activeLaneEffectView.Play();
					}
				}
				else
				{
					_activeLaneEffectView.ResetView();
				}
				LuckScoreViewModel viewModel3 = _viewModel;
				_onLuckLotHit(arg1: lotResult, arg2: viewModel3.RushCombo);
				_elapsedTime = 0f;
			}
			else
			{
				_activeLaneEffectView.ResetView();
				switch (_viewModel.GekisouState)
				{
				case GekisouRangeSimulateState.RangeEndFrame:
					_cts.Cancel();
					_cts = new CancellationTokenSource();
					_currentTask = UniTask.CompletedTask;
					_activeLuckSymbolView.ResetView();
					break;
				case GekisouRangeSimulateState.RangeStartFrame:
					_activeLuckSymbolView.ResetView();
					break;
				}
			}
		}

		private void TryShowAddedLuckPoint(IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			int addedLuckPointBySkill = gekisouFrameResult.LuckEvent.AddedLuckPointBySkill;
			if (addedLuckPointBySkill >= 1 && _viewModel.IsSkillAddedValueShowable)
			{
				_activeAddedValueView.Show(addedLuckPointBySkill, gekisouFrameResult.SimulateTimeMs);
			}
		}
	}
}
