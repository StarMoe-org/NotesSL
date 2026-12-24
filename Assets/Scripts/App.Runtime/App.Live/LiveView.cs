using System;
using System.Threading;
using App.Live.Background;
using App.Live.GameView;
using App.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace App.Live
{
	public class LiveView : MonoBehaviour
	{
		[SerializeField]
		private Canvas[] _canvasArray;

		[SerializeField]
		private Camera _liveMainCamera;

		[SerializeField]
		private LiveUIView _liveUIView;

		[SerializeField]
		private UIBattleLiveView _battleLiveView;

		[SerializeField]
		private UISkillCutInView _skillCutInView;

		[SerializeField]
		private HapticFeedbackPlayer _hapticFeedbackPlayer;

		[SerializeField]
		private UILiveThreeCountDownView _threeCountDownView;

		[FormerlySerializedAs("_testTimelineAsset")]
		[SerializeField]
		private LiveBackgroundTimelineAsset timelineAsset;

		[SerializeField]
		private LiveBackgroundView _liveBackgroundView;

		[SerializeField]
		private RawImage _lightWeightBackgroundImage;

		[SerializeField]
		private AspectRatioFitter _lightWeightBackgroundAspectFitter;

		[SerializeField]
		private Image _lightWeightSnapImage;

		[SerializeField]
		private AspectRatioFitter _lightWeightSnapAspectFitter;

		[SerializeField]
		private CanvasGroup _lightWeightShadowCanvasGroup;

		[SerializeField]
		private LightWeightCompositeBackgroundView _lightWeightCompositeBackgroundView;

		[SerializeField]
		private UIVideoImage _mvVideoImage;

		[SerializeField]
		private LiveGameView _liveGameView;

		[SerializeField]
		private ComboCharacterAnimationView _comboCharacterAnimationView;

		[SerializeField]
		private UIComboCardCutInView _comboCardCutInView;

		[SerializeField]
		private UILiveStartCanvas _liveStartCanvas;

		[SerializeField]
		private LiveStartTimelineDirector _liveStartTimelineDirector;

		[SerializeField]
		private LiveFinishTimelineDirector _liveFinishTimelineDirector;

		[SerializeField]
		private UIGekisouLiveView _gekisouLiveView;

		[SerializeField]
		private RawImage _gameRawImage;

		[SerializeField]
		private RawImage _effectRawImage;

		public UIGekisouLiveView GekisouLiveView => _gekisouLiveView;

		public LiveUIView LiveUIView => _liveUIView;

		public LiveGameView LiveGameView => _liveGameView;

		public HapticFeedbackPlayer HapticFeedbackPlayer => _hapticFeedbackPlayer;

		public LiveBackgroundView LiveBackgroundView => _liveBackgroundView;

		public RawImage LightWeightBackgroundImage => _lightWeightBackgroundImage;

		public AspectRatioFitter LightWeightBackgroundAspectFitter => _lightWeightBackgroundAspectFitter;

		public Image LightWeightSnapImage => _lightWeightSnapImage;

		public AspectRatioFitter LightWeightSnapAspectFitter => _lightWeightSnapAspectFitter;

		public CanvasGroup LightWeightShadowCanvasGroup => _lightWeightShadowCanvasGroup;

		public LightWeightCompositeBackgroundView LightWeightCompositeBackgroundView => _lightWeightCompositeBackgroundView;

		public UIVideoImage MVVideoImage => _mvVideoImage;

		public UILiveStartCanvas LiveStartCanvas => _liveStartCanvas;

		public ComboCharacterAnimationView ComboCharacterAnimationView => _comboCharacterAnimationView;

		public UIComboCardCutInView ComboCardCutInView => _comboCardCutInView;

		public UISkillCutInView SkillCutInView => _skillCutInView;

		public LiveBackgroundTimelineAsset TimelineAsset => timelineAsset;

		public UIBattleLiveView BattleLiveView => _battleLiveView;

		public UILiveThreeCountDownView CountDownView => _threeCountDownView;

		public RectTransform GameRawImageRectTransform => _gameRawImage.rectTransform;

		public Camera GetLiveCamera()
		{
			return _liveMainCamera;
		}

		public void InitializeLiveTimelines(GameObject startTimelineObject, TimelineAsset finishTimelineAsset, string finishTimelineAssetKey)
		{
			_liveStartTimelineDirector.Initialize(startTimelineObject);
			LiveStartTimelineDirector liveStartTimelineDirector = _liveStartTimelineDirector;
			_liveFinishTimelineDirector.Initialize(finishTimelineAsset, liveStartTimelineDirector.LaneInEffectAnimator, _liveStartTimelineDirector.LiveGameViewAnimator, finishTimelineAssetKey);
		}

		public void ApplyLiveStartTimelineInitialFrame()
		{
			_liveStartTimelineDirector.ApplyInitialFrame();
		}

		public async UniTask PlayLiveStartAnimation(Action onPlayLiveStartCharacterVoice, CancellationToken ct)
		{
			await _liveStartTimelineDirector.Play(onPlayLiveStartCharacterVoice, ct);
		}

		public void ResetLiveFinishTimeline()
		{
			_liveFinishTimelineDirector.StopAndReset();
		}

		public void PlayLaneOutAnimation(Action onFinishOutLaneAnimation)
		{
			PlayLaneOutAnimationAsync(onFinishOutLaneAnimation, destroyCancellationToken).Forget();
		}

		private async UniTaskVoid PlayLaneOutAnimationAsync(Action onFinishOutLaneAnimation, CancellationToken ct)
		{
			try
			{
				if (!(await _liveFinishTimelineDirector.PlayAsync(ct)))
				{
					return;
				}
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			onFinishOutLaneAnimation?.Invoke();
		}

		public void SetRenderTexture(Texture gameRt, Texture effectRt)
		{
			_gameRawImage.texture = gameRt;
			_effectRawImage.texture = effectRt;
		}

		public void SetLightWeightBackgroundBrightness(float alpha)
		{
			_lightWeightShadowCanvasGroup.alpha = 1f - alpha;
		}
	}
}
