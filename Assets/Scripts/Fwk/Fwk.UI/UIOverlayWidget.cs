using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Display;
using Fwk.Tween;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class UIOverlayWidget : SingletonUIWidget<UIOverlayWidget>
	{
		[SerializeField]
		private DOTweenSequence _inAnimation;

		[SerializeField]
		private DOTweenSequence _outAnimation;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		protected override void OnHidden()
		{
			_canvasGroup.alpha = 0f;
		}

		protected override async UniTask OnOpen(TransitionType transitionType, CancellationToken token)
		{
			await _inAnimation.DOPlayAsync(token);
		}

		protected override async UniTask OnClose(TransitionType transitionType, CancellationToken token)
		{
			await _outAnimation.DOPlayAsync(token);
		}
	}
}
