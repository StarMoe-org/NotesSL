using System;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIGekisouJudgementNumberView : UISpriteNumberView
	{
		[SerializeField]
		private NoteSimulateJudgement _currentJudgement;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Image _percentImage;

		private GekisouJudgeSpriteAsset _spriteAsset;

		public void SetSpriteAsset(GekisouJudgeSpriteAsset spriteAsset)
		{
			_spriteAsset = spriteAsset;
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}

		public void UpdateView(NoteSimulateJudgement judgement, int percent)
		{
			_currentJudgement = judgement;
			UpdateView(percent);
		}

		protected override void OnUpdateView()
		{
			NoteSimulateJudgement currentJudgement = _currentJudgement;
			_percentImage.sprite = GetPercentSprite(currentJudgement);
		}

		public override Sprite GetSprite(int num)
		{
			if (!(_spriteAsset == null))
			{
				NoteSimulateJudgement currentJudgement = _currentJudgement;
				if (currentJudgement <= NoteSimulateJudgement.Good)
				{
					switch (currentJudgement)
					{
					default:
						return base.GetSprite(num);
					case NoteSimulateJudgement.Good:
					{
						Sprite[] badDigitSprites = _spriteAsset.GoodDigitSprites;
						if (badDigitSprites == null)
						{
							break;
						}
						return badDigitSprites[num];
					}
					case NoteSimulateJudgement.Bad:
					{
						Sprite[] badDigitSprites = _spriteAsset.BadDigitSprites;
						if (badDigitSprites == null)
						{
							break;
						}
						return badDigitSprites[num];
					}
					}
				}
				else
				{
					if (currentJudgement == NoteSimulateJudgement.Great)
					{
						return _spriteAsset.GreatDigitSprites[num];
					}
					if (currentJudgement != NoteSimulateJudgement.Perfect)
					{
						return base.GetSprite(num);
					}
					Sprite[] badDigitSprites = _spriteAsset.PerfectDigitSprites;
					if (badDigitSprites != null)
					{
						return badDigitSprites[num];
					}
				}
				throw new NullReferenceException();
			}
			return base.GetSprite(num);
		}

		private Sprite GetPercentSprite(NoteSimulateJudgement judgement)
		{
			if (_spriteAsset == null)
			{
				return null;
			}
			if (judgement <= NoteSimulateJudgement.Good)
			{
				return judgement switch
				{
					NoteSimulateJudgement.Good => _spriteAsset.GoodPercentSprite, 
					NoteSimulateJudgement.Bad => _spriteAsset.BadPercentSprite, 
					_ => null, 
				};
			}
			return judgement switch
			{
				NoteSimulateJudgement.Perfect => _spriteAsset.PerfectPercentSprite, 
				NoteSimulateJudgement.Great => _spriteAsset.GreatPercentSprite, 
				_ => null, 
			};
		}
	}
}
