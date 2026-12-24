using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Fwk.Display;
using Fwk.Tween;
using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
	public class UILoadingContentWidget : UIWidget
	{
		[SerializeField]
		private Image _comicImage;

		[SerializeField]
		private GameObject _comicContainer;

		[SerializeField]
		private GameObject _progressContainer;

		[SerializeField]
		private UISlider _progressSlider;

		[SerializeField]
		private UIText _percent;

		[SerializeField]
		private DOTweenSequence _inAnimation;

		[SerializeField]
		private DOTweenSequence _outAnimation;

		[SerializeField]
		private GameObject _tipsContainer;

		[SerializeField]
		private UIText _tipsTitleText;

		[SerializeField]
		private UIText _tipsText;

		private float? _appliedProgress;

		public void Init()
		{
			Show();
			_tipsContainer.SetActiveFast(active: true);
			Hide();
			SetProgressEnabled(flag: false);
			ClearContent();
		}

		protected override async UniTask OnOpen(TransitionType transitionType, CancellationToken token)
		{
			await _inAnimation.DOPlayAsync(token);
		}

		protected override async UniTask OnClose(TransitionType transitionType, CancellationToken token)
		{
			await _outAnimation.DOPlayAsync(token);
			ClearContent();
		}

		public void SetComicSprite(Sprite sprite)
		{
			_comicImage.sprite = sprite;
			_comicContainer.gameObject.SetActiveFast(sprite != null);
		}

		public void SetTips(string titleId, string descriptionId)
		{
			_tipsTitleText.Localize.SetMasterTextId(titleId);
			_tipsText.Localize.SetMasterTextId(descriptionId);
			_tipsContainer.SetActiveFast(active: true);
		}

		public void ClearContent()
		{
			SetComicSprite(null);
			_tipsTitleText.SetText(string.Empty);
			_tipsText.SetText(string.Empty);
			_tipsContainer.SetActiveFast(active: false);
		}

		public void SetProgressEnabled(bool flag)
		{
			_progressContainer.SetActiveFast(flag);
			if (flag)
			{
				SetProgress(0f);
			}
		}

		public void SetProgress(float progress)
		{
			if (((float?)_appliedProgress).HasValue)
			{
				float value = _appliedProgress.Value;
				float num = ((!(Math.Abs(value) > Math.Abs(progress))) ? Math.Abs(progress) : Math.Abs(value)) * 1E-06f;
				float epsilon = Mathf.Epsilon;
				if (Math.Abs(progress - value) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
				{
					return;
				}
			}
			float? num2 = null;
			_appliedProgress = progress;
			Utf16ValueStringBuilder textBuilder = ZString.CreateStringBuilder();
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			try
			{
				textBuilder.AppendFormat("{0:0.0}%", progress * 100f);
				_percent.SetTextBuilder(textBuilder);
				_progressSlider.SetValue(progress);
			}
			finally
			{
				RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
				textBuilder.Dispose();
			}
		}
	}
}
