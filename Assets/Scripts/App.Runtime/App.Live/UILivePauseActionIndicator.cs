using System;
using App.LiveBase;
using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UILivePauseActionIndicator : UIPart
	{
		[SerializeField]
		[Header("ホールド")]
		private GameObject _holdRoot;

		[SerializeField]
		[Tooltip("長押しの進み具合で塗る。Image Type は Filled を前提とする")]
		private Image _holdFillImage;

		[SerializeField]
		[Header("連続")]
		private GameObject _consecutiveRoot;

		[SerializeField]
		[Tooltip("続いたタップの回数ぶん先頭から点灯する")]
		private Image[] _consecutiveSegmentImages;

		[SerializeField]
		private Color _segmentOnColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[SerializeField]
		private Color _segmentOffColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private PauseActionType _actionType;

		private float _appliedHoldProgress = -1f;

		private int _appliedTapCount = -1;

		public void SetActionType(PauseActionType actionType)
		{
			GameObject holdRoot = _holdRoot;
			_actionType = actionType;
			holdRoot.SetActiveFast(actionType == PauseActionType.Hold);
			_consecutiveRoot.SetActiveFast(actionType == PauseActionType.Consecutive);
			_appliedHoldProgress = -1f;
			_appliedTapCount = -1;
			UpdateView(0f, 0);
		}

		public void UpdateView(float holdProgress, int tapCount)
		{
			switch (_actionType)
			{
			case PauseActionType.Hold:
				ApplyHoldProgress(holdProgress);
				break;
			case PauseActionType.Consecutive:
				ApplyTapCount(tapCount);
				break;
			}
		}

		private void ApplyHoldProgress(float holdProgress)
		{
			float appliedHoldProgress = _appliedHoldProgress;
			float num = ((!(Math.Abs(appliedHoldProgress) > Math.Abs(holdProgress))) ? Math.Abs(holdProgress) : Math.Abs(appliedHoldProgress)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (!(Math.Abs(holdProgress - appliedHoldProgress) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num)))
			{
				Image holdFillImage = _holdFillImage;
				_appliedHoldProgress = holdProgress;
				holdFillImage.fillAmount = holdProgress;
			}
		}

		private void ApplyTapCount(int tapCount)
		{
			if (_appliedTapCount != tapCount)
			{
				Image[] consecutiveSegmentImages = _consecutiveSegmentImages;
				_appliedTapCount = tapCount;
				int num = 0;
				long num2 = 0L;
				while (num < consecutiveSegmentImages.Length)
				{
					Image image = consecutiveSegmentImages[(nint)num2];
					float b = _segmentOnColor.b;
					float b2 = _segmentOffColor.b;
					float g = _segmentOnColor.g;
					float g2 = _segmentOffColor.g;
					float a = _segmentOnColor.a;
					float a2 = _segmentOffColor.a;
					float r = _segmentOnColor.r;
					float r2 = _segmentOffColor.r;
					image.color = new Color
					{
						r = ((num >= tapCount) ? r2 : r),
						g = ((num >= tapCount) ? g2 : g),
						b = ((num >= tapCount) ? b2 : b),
						a = ((num >= tapCount) ? a2 : a)
					};
					consecutiveSegmentImages = _consecutiveSegmentImages;
					num++;
					num2++;
				}
			}
		}
	}
}
