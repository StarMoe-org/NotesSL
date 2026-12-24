using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Localization;
using Fwk.Tween;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class UISystemMessage : UIPart
	{
		[SerializeField]
		private UIText _message;

		[SerializeField]
		private DOTweenSequence _showAnimation;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Animator _animator;

		private LocalizeFontBinder _fontBinder;

		public void Init()
		{
			_canvasGroup.alpha = 0f;
			_fontBinder = new LocalizeFontBinder(_message.TargetText, null, applyMaterial: true);
			_fontBinder.Bind();
		}

		protected override void OnKilled()
		{
			_fontBinder?.Unbind();
		}

		public async UniTask ShowMessage(string message, CancellationToken token, float timeScale = 1f)
		{
			_message.SetText(message);
			_showAnimation.SetTimeScale(timeScale);
			if (_animator != null)
			{
				_animator.speed = timeScale;
			}
			await _showAnimation.DOPlayAsync(token);
			_showAnimation.SetTimeScale(1f);
			if (_animator != null)
			{
				_animator.speed = 1f;
			}
		}
	}
}
