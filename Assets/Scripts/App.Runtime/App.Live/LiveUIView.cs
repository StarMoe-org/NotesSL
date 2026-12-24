using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FTLiveSimulator;
using Fwk.UI;
using SiriusAsset.Live;
using UnityEngine;

namespace App.Live
{
	public class LiveUIView : UIPart, ILivePausable
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private UIComboCounterView _comboCounterView;

		[SerializeField]
		private LiveLifeGaugeView _lifeGaugeView;

		[SerializeField]
		private UIFreeLiveHeaderView freeLiveHeaderView;

		[SerializeField]
		private LiveJudgementView _judgementView;

		[SerializeField]
		private UIButton _pauseButton;

		[SerializeField]
		private UILivePauseActionIndicator _pauseActionIndicator;

		[Tooltip("この View が属するライブUIルートの Canvas")]
		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		[Header("レーン入力から除外する UI 領域")]
		private LiveLaneInputBlockArea[] _laneInputBlockAreas = Array.Empty<LiveLaneInputBlockArea>();

		[SerializeField]
		private UILiveSkillView _liveSkillView;

		[SerializeField]
		private UILiveClearStatusDirectionView _clearStatusDirectionView;

		[SerializeField]
		private LiveMissSplashView _missSplashView;

		[SerializeField]
		private UILiveJudgementCounterView _judgementCounterView;

		[SerializeField]
		private GameObject _assistModeGameObject;

		[SerializeField]
		private GameObject _challengeAssistAllPerfectLabel;

		[SerializeField]
		private GameObject _challengeAssistFullComboLabel;

		[SerializeField]
		private CanvasGroup _liveCover;

		[SerializeField]
		private CanvasGroup _waitOtherPlayerView;

		private int _laneCount;

		private bool _isShowDamageEffect = true;

		private UIFreeLiveHeaderView _currentScoreView;

		private readonly LiveUIViewProfiler _liveUIViewProfiler = new LiveUIViewProfiler();

		[SerializeField]
		private CanvasGroup _judgementViewCanvasGroup;

		[SerializeField]
		private CanvasGroup _assistModeCanvasGroup;

		[SerializeField]
		private CanvasGroup _liveSkillViewCanvasGroup;

		[SerializeField]
		private CanvasGroup _threeCountDownCanvasGroup;

		private readonly ConsecutiveTapDetector _pauseConsecutiveTapDetector = new ConsecutiveTapDetector(3, 0.5f, () => Time.unscaledTime);

		private PauseActionType _pauseActionType;

		public UILiveClearStatusDirectionView ClearStatusDirectionView => _clearStatusDirectionView;

		private void Awake()
		{
			SetActiveLiveCover(isActive: true);
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
			_canvasGroup.interactable = isActive;
			_canvasGroup.blocksRaycasts = isActive;
		}

		public void RegisterLaneInputBlockAreas(LiveLaneInputBlockAreaRegistry registry)
		{
			registry.Register(_canvas, _laneInputBlockAreas);
		}

		public void SetCountDownVisibleOverride(bool isOverride)
		{
			_threeCountDownCanvasGroup.ignoreParentGroups = isOverride;
			_threeCountDownCanvasGroup.alpha = 1f;
		}

		public void SetActiveLiveCover(bool isActive)
		{
			int num = _liveCover.DOKill();
			_liveCover.alpha = ((!isActive) ? 0f : 1f);
		}

		public void Initialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore useMusicScore, ILiveDataContainer liveDataContainer, ILiveResourceContainer resourceContainer, IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect)
		{
			IReadOnlyLiveSettings liveSettings = bootData.Gameplay.LiveSettings;
			IReadOnlyLifeSettings lifeSettings = liveSettings.LifeSettings;
			_lifeGaugeView.Initialize(lifeSettings.BaseLife, lifeSettings.DangerLife);
			LiveMode liveMode = bootData.Gameplay.LivePlaySettings.LiveMode;
			freeLiveHeaderView.gameObject.SetActiveFast(liveMode == LiveMode.Solo || liveMode == LiveMode.Tutorial);
			UIFreeLiveHeaderView currentScoreView;
			if ((liveMode | LiveMode.Tutorial) == LiveMode.Tutorial)
			{
				if ((liveMode | LiveMode.Tutorial) != LiveMode.Tutorial)
				{
					throw new NullReferenceException();
				}
				currentScoreView = freeLiveHeaderView;
			}
			else
			{
				if ((liveMode | LiveMode.Tutorial) == LiveMode.Tutorial)
				{
					throw new NullReferenceException();
				}
				currentScoreView = null;
			}
			_currentScoreView = currentScoreView;
			UIFreeLiveHeaderView currentScoreView2 = _currentScoreView;
			if (currentScoreView2 is not null)
			{
				currentScoreView2.AttachRankIcon(resourceContainer.RankIconInstance);
				_currentScoreView?.Initialize(useMusicScore.RankTable);
			}
			_pauseButton.gameObject.SetActive(liveMode == LiveMode.Solo);
			int judgementAccuracyOnePercentMs = bootData.Gameplay.MultiLiveSettings.GekisouLiveSettings.JudgementAccuracyOnePercentMs;
			_judgementView.Initialize(resourceContainer.LiveJudgementSpriteAsset, resourceContainer.GekisouJudgeSpriteAsset, judgementAccuracyOnePercentMs, bootData.View.LiveJudgementViewSettings, judgementRoot, laneRenderCamera, laneAreaRect);
			_judgementView.gameObject.SetActiveFast(active: true);
			LiveDebugServiceLocator.Service.InitializeDebugWindow(transform, bootData, useMusicScore);
			_liveSkillView.Initialize(bootData.View, liveDataContainer, resourceContainer);
			_comboCounterView.Initialize(bootData.View.LiveViewSettings, resourceContainer.LiveComboSpriteAsset);
			_laneCount = liveSettings.LaneCountMax;
			SetAssistModeVisible(bootData.Gameplay.AssistLiveSettings.IsEnableAssistLive);
			bool showJust = bootData.Gameplay.LivePlaySettings.IsGekisouEnabled && HasJustGekisouRange(useMusicScore);
			_judgementCounterView.Initialize(bootData.View.LiveViewSettings, showJust);
			_comboCounterView.gameObject.SetActiveFast(bootData.View.LiveViewSettings.IsShowComboCount);
			_isShowDamageEffect = bootData.View.LiveViewSettings.IsShowDamageEffect;
			SetChallengeAssistMode(ChallengeAssistMode.None);
		}

		public void StateInitialize()
		{
			_liveSkillView.StateInitialize();
			_judgementCounterView.StateInitialize();
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			return _liveSkillView.RenderOneFrame(ct);
		}

		public void SetPauseAction(Action action, PauseActionType actionType)
		{
			ClearPauseAction();
			UILivePauseActionIndicator pauseActionIndicator = _pauseActionIndicator;
			_pauseActionType = actionType;
			pauseActionIndicator.SetActionType(actionType);
			_pauseButton.AllowLongTap = actionType == PauseActionType.Hold;
			_pauseButton.ContinuousInputIntervalDisenabled = actionType == PauseActionType.Consecutive;
			UIButton pauseButton = _pauseButton;
			ButtonEvent buttonEvent;
			Action<TapEventData> onTapped;
			switch (actionType)
			{
			case PauseActionType.Hold:
				pauseButton.Event.RegisterLongTappedFunction((TapEventData _) =>
				{
					action();
				});
				return;
			case PauseActionType.Consecutive:
				buttonEvent = pauseButton.Event;
				onTapped = (TapEventData _) =>
				{
					if (_pauseConsecutiveTapDetector.AddTap())
					{
						action();
					}
				};
				break;
			default:
				buttonEvent = pauseButton.Event;
				onTapped = (TapEventData _) =>
				{
					action();
				};
				break;
			}
			buttonEvent.RegisterTappedFunction(onTapped);
		}

		public void ClearPauseAction()
		{
			_pauseConsecutiveTapDetector.Reset();
			UILivePauseActionIndicator pauseActionIndicator = _pauseActionIndicator;
			_pauseActionType = PauseActionType.Tap;
			pauseActionIndicator.SetActionType(PauseActionType.Tap);
			_pauseButton.Event.UnregisterTappedFunction();
			_pauseButton.Event.UnregisterLongTappedFunction();
			_pauseButton.AllowLongTap = false;
			_pauseButton.ContinuousInputIntervalDisenabled = false;
		}

		public void UpdateLiveSimulateFrame(IReadOnlyLiveFrameResult frameResult, float deltaTime)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			IDisposable disposable = _liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.Judgement);
			LiveJudgementView judgementView = _judgementView;
			try
			{
				judgementView.ShowJudgement(executorFrameResult, frameResult.GekisouFrameResult);
				_judgementCounterView.AddJudgement(executorFrameResult);
			}
			finally
			{
				disposable?.Dispose();
			}
			IDisposable disposable2 = _liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.Score);
			UIFreeLiveHeaderView currentScoreView = _currentScoreView;
			if (currentScoreView is not null)
			{
				try
				{
					currentScoreView.UpdateScore(executorFrameResult.CurrentScore);
					int num = 5;
				}
				finally
				{
					disposable2?.Dispose();
				}
			}
			else
			{
				Exception ex = null;
				int num = 5;
				disposable2?.Dispose();
				if (ex != null)
				{
					throw ex;
				}
			}
			using (_liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.Life))
			{
				_lifeGaugeView.UpdateView(executorFrameResult.CurrentLife);
			}
			using (_liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.Combo))
			{
				_comboCounterView.UpdateView(executorFrameResult.CurrentCombo, executorFrameResult.IsAllPerfect, executorFrameResult.IsFullCombo);
			}
			IDisposable disposable3 = _liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.Skill);
			UILiveSkillView liveSkillView = _liveSkillView;
			try
			{
				liveSkillView.UpdateView(frameResult.SkillFrameResult);
			}
			finally
			{
				disposable3?.Dispose();
			}
			using (_liveUIViewProfiler.BeginSample(LiveUIViewProfiler.Type.PauseAction))
			{
				switch (_pauseActionType)
				{
				case PauseActionType.Consecutive:
				{
					ConsecutiveTapDetector pauseConsecutiveTapDetector = _pauseConsecutiveTapDetector;
					_pauseActionIndicator.UpdateView(0f, pauseConsecutiveTapDetector.CurrentTapCount);
					break;
				}
				case PauseActionType.Hold:
				{
					UIButton pauseButton = _pauseButton;
					_pauseActionIndicator.UpdateView(pauseButton.LongTapProgress, 0);
					break;
				}
				}
			}
			if (!_isShowDamageEffect)
			{
				return;
			}
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = executorFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			bool flag = false;
			NoteSimulateJudgement judgement;
			while (true)
			{
				judgement = executorFrameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num2]).JudgementResult.Judgement;
				if (num2 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				long num3 = num2 + 1L;
				flag = flag || judgement == NoteSimulateJudgement.Miss;
				num2 = num3;
			}
			if (flag || judgement == NoteSimulateJudgement.Miss)
			{
				_missSplashView.Play();
			}
		}

		public void Pause()
		{
			_liveSkillView.Pause();
			_comboCounterView.Pause = true;
			_lifeGaugeView.Pause = true;
			if (_currentScoreView != null)
			{
				_currentScoreView.Pause = true;
			}
		}

		public void Resume()
		{
			_liveSkillView.Resume();
			_comboCounterView.Pause = false;
			_lifeGaugeView.Pause = false;
			if (_currentScoreView != null)
			{
				_currentScoreView.Pause = false;
			}
		}

		public void SetChallengeAssistMode(ChallengeAssistMode mode)
		{
			_challengeAssistFullComboLabel.SetActive(mode == ChallengeAssistMode.FullCombo);
			_challengeAssistAllPerfectLabel.SetActive(mode == ChallengeAssistMode.AllPerfect);
		}

		public void SetAssistModeVisible(bool isVisible)
		{
			_assistModeGameObject.SetActive(isVisible);
		}

		private static bool HasJustGekisouRange(IReadOnlyLiveMusicScore musicScore)
		{
			IReadOnlyList<IReadOnlyGekisouRange> gekisouRanges = musicScore.GetGekisouRanges();
			int num = 0;
			while (true)
			{
				int count = gekisouRanges.Count;
				if (num >= count)
				{
					break;
				}
				if (gekisouRanges[num].GekisouMissionType != GekisouMissionType.JustCount)
				{
					num++;
					continue;
				}
				return num < count;
			}
			return false;
		}
	}
}
