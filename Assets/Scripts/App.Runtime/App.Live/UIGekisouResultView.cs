using System;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIGekisouResultView : GekisouResultViewBase
	{
		[SerializeField]
		private Image _missionTitleImage;

		[SerializeField]
		private Image _rankImage;

		[SerializeField]
		private Image _rankImageGlow;

		[SerializeField]
		private UISpriteNumberView[] _scoreBonusViews;

		[SerializeField]
		private UISpriteNumberView _totalLuckPoint;

		[Header("ランク別の乗算記号・パーセント（index 0..2 = 1〜3 位、index 3 = 4 位以下）")]
		[SerializeField]
		private Image[] _scoreBonusCrossImages;

		[SerializeField]
		private Image[] _scoreBonusPercentImages;

		[SerializeField]
		[Header("Luck ポイントの Pt 表記")]
		private Image _luckPointUnitImage;

		protected override int ScoreBonusViewCount => _scoreBonusViews.Length;

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset)
		{
			if (numberSpriteAsset != null)
			{
				_totalLuckPoint.SetSprites(numberSpriteAsset.DigitSprites);
				if (_luckPointUnitImage != null)
				{
					_luckPointUnitImage.sprite = numberSpriteAsset.PointUnitSprite;
				}
			}
			if (!(rankNumberSpriteAsset != null))
			{
				return;
			}
			UISpriteNumberView[] scoreBonusViews = _scoreBonusViews;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = scoreBonusViews.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				if (rankNumberSpriteAsset is null)
				{
					throw new NullReferenceException();
				}
				scoreBonusViews[(nint)num2].SetSprites(rankNumberSpriteAsset.GetGroup(num + 1).DigitSprites);
				scoreBonusViews = _scoreBonusViews;
				num++;
				num2++;
			}
			Image[] scoreBonusCrossImages = _scoreBonusCrossImages;
			long num4 = 0L;
			int num5 = 0;
			while (num4 < scoreBonusCrossImages.Length)
			{
				if (scoreBonusCrossImages[(nint)num4] != null)
				{
					Image[] scoreBonusCrossImages2 = _scoreBonusCrossImages;
					if ((uint)num4 >= (uint)scoreBonusCrossImages2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (rankNumberSpriteAsset is null)
					{
						throw new NullReferenceException();
					}
					scoreBonusCrossImages2[(nint)num4].sprite = rankNumberSpriteAsset.GetGroup(num5 + 1).CrossSprite;
				}
				scoreBonusCrossImages = _scoreBonusCrossImages;
				num4++;
				num5++;
			}
			Image[] scoreBonusPercentImages = _scoreBonusPercentImages;
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				if (num6 >= scoreBonusPercentImages.Length)
				{
					return;
				}
				if (scoreBonusPercentImages[(nint)num6] != null)
				{
					Image[] scoreBonusPercentImages2 = _scoreBonusPercentImages;
					if ((uint)num6 >= (uint)scoreBonusPercentImages2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (rankNumberSpriteAsset is null)
					{
						break;
					}
					scoreBonusPercentImages2[(nint)num6].sprite = rankNumberSpriteAsset.GetGroup(num7 + 1).PercentSprite;
				}
				scoreBonusPercentImages = _scoreBonusPercentImages;
				num6++;
				num7++;
			}
			throw new NullReferenceException();
		}

		protected override void SetMissionTitleSprite(Sprite sprite)
		{
			_missionTitleImage.sprite = sprite;
		}

		protected override void SetRankSprite(Sprite sprite)
		{
			_rankImage.sprite = sprite;
		}

		protected override void SetRankGlowColor(Color color)
		{
			_rankImageGlow.color = color;
		}

		protected override void SetRankImageActive(bool isActive)
		{
			_rankImage.gameObject.SetActiveFast(isActive);
		}

		protected override void SetRankGlowActive(bool isActive)
		{
			_rankImageGlow.gameObject.SetActiveFast(isActive);
		}

		protected override void SetMissionTitleActive(bool isActive)
		{
			_missionTitleImage.gameObject.SetActiveFast(isActive);
		}

		protected override void UpdateLuckPoint(int point)
		{
			_totalLuckPoint.UpdateView(point);
		}

		protected override void InitializeScoreBonusViews()
		{
			UISpriteNumberView[] scoreBonusViews = _scoreBonusViews;
			if (scoreBonusViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				scoreBonusViews[(nint)num].Initialize();
				if (num2 + 1 >= scoreBonusViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public override void UpdateScoreBonusView(int index, bool isActive, int scoreFactor)
		{
			_scoreBonusViews[index].gameObject.SetActiveFast(isActive);
			if (isActive)
			{
				_scoreBonusViews[index].UpdateView(scoreFactor);
			}
		}
	}
}
