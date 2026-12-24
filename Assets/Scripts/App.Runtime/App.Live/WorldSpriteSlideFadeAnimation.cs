using System;
using DG.Tweening;
using UnityEngine;

namespace App.Live
{
	public class WorldSpriteSlideFadeAnimation : MonoBehaviour
	{
		[Header("スライドイン（左 → 中央）")]
		[SerializeField]
		[Tooltip("中央からの相対位置。負値で左から入る")]
		private float _inOffsetX = -0.4f;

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
		private float _outOffsetX = 0.4f;

		[SerializeField]
		private float _outMoveDuration = 0.15f;

		[SerializeField]
		private Ease _outMoveEase = Ease.InCubic;

		[SerializeField]
		private float _outFadeDuration = 0.15f;

		[SerializeField]
		private Ease _outFadeEase = Ease.Linear;

		[Header("フェード対象")]
		[Tooltip("空なら配下の SpriteRenderer を実行時に収集する")]
		[SerializeField]
		private SpriteRenderer[] _fadeTargets;

		private Tween _moveTween;

		private Tween _fadeTween;

		private bool _isCollected;

		private void OnDestroy()
		{
			KillTweens();
		}

		public void PlayIn(float centerLocalX)
		{
			CollectFadeTargetsIfNeeded();
			KillTweens();
			Vector3 localPosition = transform.localPosition;
			float inOffsetX = _inOffsetX;
			transform.localPosition = new Vector3
			{
				x = inOffsetX + centerLocalX,
				y = localPosition.y,
				z = localPosition.z
			};
			SetAlpha(0f);
			_moveTween = transform.DOLocalMoveX(centerLocalX, _inMoveDuration).SetEase(_inMoveEase);
			_fadeTween = DOVirtual.Float(0f, 1f, _inFadeDuration, SetAlpha).SetEase(_inFadeEase);
		}

		public void PlayOut(Action onComplete)
		{
			CollectFadeTargetsIfNeeded();
			KillTweens();
			if (gameObject.activeInHierarchy)
			{
				Vector3 localPosition = transform.localPosition;
				float outOffsetX = _outOffsetX;
				_moveTween = transform.DOLocalMoveX(duration: _outMoveDuration, endValue: localPosition.x + outOffsetX).SetEase(_outMoveEase).OnComplete(() =>
				{
					onComplete?.Invoke();
				});
				_fadeTween = DOVirtual.Float(GetAlpha(), 0f, _outFadeDuration, SetAlpha).SetEase(_outFadeEase);
			}
			else
			{
				onComplete?.Invoke();
			}
		}

		public void Initialize()
		{
			KillTweens();
			CollectFadeTargetsIfNeeded();
			SetAlpha(1f);
		}

		private void KillTweens()
		{
			_moveTween?.Kill();
			_moveTween = null;
			_fadeTween?.Kill();
			_fadeTween = null;
		}

		private void CollectFadeTargetsIfNeeded()
		{
			if (_isCollected)
			{
				return;
			}
			SpriteRenderer[] fadeTargets = _fadeTargets;
			_isCollected = true;
			if (fadeTargets != null)
			{
				if (fadeTargets.Length == 0)
				{
					_fadeTargets = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
				}
			}
			else
			{
				_fadeTargets = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			}
		}

		private void SetAlpha(float alpha)
		{
			SpriteRenderer[] fadeTargets = _fadeTargets;
			if (fadeTargets == null)
			{
				return;
			}
			for (long num = 0L; num < fadeTargets.Length; num++)
			{
				SpriteRenderer spriteRenderer = fadeTargets[(nint)num];
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					spriteRenderer.color = new Color
					{
						r = color.r,
						g = color.g,
						b = color.b,
						a = alpha
					};
				}
				fadeTargets = _fadeTargets;
			}
		}

		private float GetAlpha()
		{
			SpriteRenderer[] fadeTargets = _fadeTargets;
			if (fadeTargets == null)
			{
				return 1f;
			}
			long num = 4L;
			int num2 = 4;
			while (true)
			{
				if (num + -4L >= fadeTargets.Length)
				{
					return 1f;
				}
				if (fadeTargets[(nint)(num + -4L)] != null)
				{
					break;
				}
				fadeTargets = _fadeTargets;
				num++;
				num2++;
			}
			SpriteRenderer[] fadeTargets2 = _fadeTargets;
			if ((uint)(num2 + -4) >= (uint)fadeTargets2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			return fadeTargets2[(nint)(num + -4L)].color.a;
		}
	}
}
