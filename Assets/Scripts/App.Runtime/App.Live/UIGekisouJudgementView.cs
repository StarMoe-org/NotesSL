using FTLiveSimulator;
using Fwk.UI;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class UIGekisouJudgementView : UIPart
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private UIGekisouJudgementNumberView _numberView;

		[SerializeField]
		private CanvasGroup _zeroCanvasGroup;

		[SerializeField]
		private CanvasGroup _100CanvasGroup;

		public CanvasGroup CanvasGroup => _canvasGroup;

		public void Initialize(GekisouJudgeSpriteAsset gekisouJudgeSpriteAsset)
		{
			_numberView.SetSpriteAsset(gekisouJudgeSpriteAsset);
			_numberView.Initialize();
			_zeroCanvasGroup.alpha = 0f;
			_100CanvasGroup.alpha = 0f;
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}

		public void SetPercent(NoteSimulateJudgement judgement, int percent)
		{
			CanvasGroup canvasGroup;
			float alpha;
			if ((uint)(judgement + -2) < 4u)
			{
				CanvasGroup zeroCanvasGroup = _zeroCanvasGroup;
				if (percent < 100)
				{
					zeroCanvasGroup.alpha = 0f;
					_100CanvasGroup.alpha = 0f;
					_numberView.SetActive(isActive: true);
					_numberView.UpdateView(judgement, percent);
					return;
				}
				zeroCanvasGroup.alpha = 0f;
				canvasGroup = _100CanvasGroup;
				alpha = 1f;
			}
			else
			{
				switch (judgement)
				{
				default:
					return;
				case NoteSimulateJudgement.Miss:
					_zeroCanvasGroup.alpha = 1f;
					canvasGroup = _100CanvasGroup;
					alpha = 0f;
					break;
				case NoteSimulateJudgement.Just:
					_zeroCanvasGroup.alpha = 0f;
					canvasGroup = _100CanvasGroup;
					alpha = 1f;
					break;
				}
			}
			canvasGroup.alpha = alpha;
			_numberView.SetActive(isActive: false);
		}
	}
}
