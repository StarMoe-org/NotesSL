using System;
using DG.Tweening;
using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(CanvasGroup))]
	public class UISpriteSlideFadeAnimation : MonoBehaviour
	{
		[Tooltip("中央からの相対位置。負値で左から入る")]
		[SerializeField]
		[Header("スライドイン（左 → 中央）")]
		private float _inOffsetX = -40f;

		[SerializeField]
		private float _inMoveDuration = 0.15f;

		[SerializeField]
		private Ease _inMoveEase = Ease.OutCubic;

		[SerializeField]
		private float _inFadeDuration = 0.12f;

		[SerializeField]
		private Ease _inFadeEase = Ease.Linear;

		[Header("スライドアウト（中央 → 右）")]
		[Tooltip("中央からの相対位置。正値で右へ抜ける")]
		[SerializeField]
		private float _outOffsetX = 40f;

		[SerializeField]
		private float _outMoveDuration = 0.15f;

		[SerializeField]
		private Ease _outMoveEase = Ease.InCubic;

		[SerializeField]
		private float _outFadeDuration = 0.15f;

		[SerializeField]
		private Ease _outFadeEase = Ease.Linear;

		[SerializeField]
		[Header("フェード対象")]
		private CanvasGroup _canvasGroup;

		private RectTransform _rectTransformCache;

		private Tween _moveTween;

		private Tween _fadeTween;

		private RectTransform RectTransform
		{
			get
			{
				RectTransform result;
				if (_rectTransformCache == null)
				{
					Transform transform = base.transform;
					if (transform is not null && !(transform is RectTransform))
					{
						throw new InvalidCastException();
					}
					result = (_rectTransformCache = transform as RectTransform);
				}
				else
				{
					result = _rectTransformCache;
				}
				return result;
			}
		}

		private void OnDestroy()
		{
			KillTweens();
		}

		public void PlayIn(float centerAnchoredX)
		{
			KillTweens();
			Vector2 anchoredPosition = RectTransform.anchoredPosition;
			float inOffsetX = _inOffsetX;
			RectTransform.anchoredPosition = new Vector2
			{
				x = inOffsetX + centerAnchoredX,
				y = anchoredPosition.y
			};
			SetAlpha(0f);
			_moveTween = RectTransform.DOAnchorPosX(centerAnchoredX, _inMoveDuration).SetEase(_inMoveEase);
			_fadeTween = DOVirtual.Float(0f, 1f, _inFadeDuration, SetAlpha).SetEase(_inFadeEase);
		}

		public void PlayOut(Action onComplete)
		{
			KillTweens();
			if (gameObject.activeInHierarchy)
			{
				Vector2 anchoredPosition = RectTransform.anchoredPosition;
				float outOffsetX = _outOffsetX;
				_moveTween = RectTransform.DOAnchorPosX(duration: _outMoveDuration, endValue: anchoredPosition.x + outOffsetX).SetEase(_outMoveEase).OnComplete(() =>
				{
					onComplete?.Invoke();
				});
				_fadeTween = DOVirtual.Float(_canvasGroup.alpha, 0f, _outFadeDuration, SetAlpha).SetEase(_outFadeEase);
			}
			else
			{
				onComplete?.Invoke();
			}
		}

		public void Initialize()
		{
			KillTweens();
			SetAlpha(1f);
		}

		private void KillTweens()
		{
			_moveTween?.Kill();
			_moveTween = null;
			_fadeTween?.Kill();
			_fadeTween = null;
		}

		private void SetAlpha(float alpha)
		{
			_canvasGroup.alpha = alpha;
		}
	}
}
