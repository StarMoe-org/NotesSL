using DG.Tweening;
using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIButton))]
	public class ButtonAnimationScale : ButtonAnimation
	{
		[Header("アニメーション対象")]
		[SerializeField]
		private Transform _target;

		[Header("タップ時のスケール")]
		[SerializeField]
		private float _pressedScale = 0.9f;

		[Header("タップにかかる秒数")]
		[SerializeField]
		private float _pressedTime = 0.15f;

		[Header("リセットにかかる秒数")]
		[SerializeField]
		private float _resetTime = 0.1f;

		[Header("タップ時のイージング設定")]
		[SerializeField]
		private Ease _fixPressedEaseType = Ease.InBack;

		[Header("リセット時のイージング設定")]
		[SerializeField]
		private Ease _resetEaseType = Ease.OutCubic;

		private Vector3 _defaultScale;

		private DG.Tweening.Tween _scaleTween;

		protected override void OnDestroy()
		{
			_scaleTween?.Kill();
			_scaleTween = null;
		}

		protected override void OnSoftReset()
		{
			if (_target != null)
			{
				_target.localScale = _defaultScale;
			}
			_scaleTween?.Kill();
			_scaleTween = null;
		}

		protected override void OnInit()
		{
			if (!(_target == null))
			{
				_defaultScale = _target.localScale;
			}
		}

		protected override void OnPlayPressedAnimation()
		{
			if (!(_target == null))
			{
				_scaleTween?.Kill();
				_scaleTween = ShortcutExtensions.DOScale(_target, _pressedScale, _pressedTime).SetEase(_fixPressedEaseType).OnComplete(() =>
				{
					_scaleTween = null;
				});
			}
		}

		protected override void OnPlayResetAnimation()
		{
			if (!(_target == null))
			{
				_scaleTween?.Kill();
				_scaleTween = _target.transform.DOScale(_defaultScale, _resetTime).SetEase(_resetEaseType).OnComplete(() =>
				{
					_scaleTween = null;
				});
			}
		}
	}
}
