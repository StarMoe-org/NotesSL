using Fwk.UI;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIComboCounterView : UIPart
	{
		internal enum Tier
		{
			Normal,
			FullCombo,
			AllPerfect
		}

		private static readonly int ADD_ANIMATOR_HASH = Animator.StringToHash("Add");

		private static readonly int INIT_ANIMATOR_HASH = Animator.StringToHash("Init");

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private CanvasGroup _titleCanvasGroup;

		[SerializeField]
		private HorizontalOrVerticalLayoutGroup _layoutGroup;

		[SerializeField]
		private Image _titleImage;

		[SerializeField]
		private Image _glowImage;

		[SerializeField]
		private GameObject _oneDigitFrame;

		[SerializeField]
		private Image _oneDigitBaseImage;

		[SerializeField]
		private Image _oneDigitFillImage;

		[SerializeField]
		private GameObject _twoDigitFrame;

		[SerializeField]
		private Image _twoDigitBaseImage;

		[SerializeField]
		private Image _twoDigitFillImage;

		[SerializeField]
		private GameObject _threeDigitFrame;

		[SerializeField]
		private Image _threeDigitBaseImage;

		[SerializeField]
		private Image _threeDigitFillImage;

		[SerializeField]
		private GameObject _fourDigitFrame;

		[SerializeField]
		private Image _fourDigitBaseImage;

		[SerializeField]
		private Image _fourDigitFillImage;

		[SerializeField]
		[Tooltip("桁1つ分の幅。全桁同一サイズ前提でグロー背景の幅算出に使う")]
		private float _digitWidth = 120f;

		[Tooltip("グロー背景を数字ブロックより左右に広げる量")]
		[SerializeField]
		private float _glowWidthMargin = 140f;

		private int _currentCombo = -1;

		private Tier _currentTier;

		private int _appliedGlowDigitCount = -1;

		private bool _isAllPerfect;

		private bool _isFullCombo;

		private bool _isContinuationEffectDisplay = true;

		private LiveComboSpriteAsset _spriteAsset;

		public bool Pause
		{
			get
			{
				return _animator.speed == 0f;
			}
			set
			{
				_animator.speed = ((!value) ? 1f : 0f);
			}
		}

		private void Awake()
		{
			UpdateView(0, isAllPerfect: true, isFullCombo: true);
		}

		public void Initialize(IReadOnlyLiveViewSettings viewSettings, LiveComboSpriteAsset spriteAsset)
		{
			Pause = false;
			bool isShowContinuationEffect = viewSettings.IsShowContinuationEffect;
			_spriteAsset = spriteAsset;
			_isContinuationEffectDisplay = isShowContinuationEffect;
			UpdateView(0, isAllPerfect: false, isFullCombo: false);
		}

		public void UpdateView(int combo, bool isAllPerfect, bool isFullCombo)
		{
			_isAllPerfect = isAllPerfect;
			_isFullCombo = isFullCombo;
			Tier tier = ResolveTier(isAllPerfect, isFullCombo);
			int currentCombo = _currentCombo;
			if (currentCombo == combo && _currentTier == tier)
			{
				return;
			}
			_currentCombo = combo;
			_currentTier = tier;
			Animator animator;
			int trigger;
			if (combo > 0)
			{
				ApplyComboCount(combo, tier);
				if (currentCombo == combo)
				{
					return;
				}
				animator = _animator;
				trigger = ADD_ANIMATOR_HASH;
			}
			else
			{
				animator = _animator;
				trigger = INIT_ANIMATOR_HASH;
			}
			animator.SetTrigger(trigger);
		}

		private Tier ResolveTier(bool isAllPerfect, bool isFullCombo)
		{
			return _isContinuationEffectDisplay ? ((!isAllPerfect) ? (isFullCombo ? Tier.FullCombo : Tier.Normal) : Tier.AllPerfect) : Tier.Normal;
		}

		private LiveComboSpriteAsset.TierSprites GetTierSprites(Tier tier)
		{
			LiveComboSpriteAsset spriteAsset = _spriteAsset;
			return tier switch
			{
				Tier.AllPerfect => spriteAsset.AllPerfectSprites, 
				Tier.FullCombo => spriteAsset.FullComboSprites, 
				_ => spriteAsset.NormalSprites, 
			};
		}

		private void ApplyComboCount(int combo, Tier tier)
		{
			if (!(_spriteAsset == null))
			{
				LiveComboSpriteAsset.TierSprites tierSprites = GetTierSprites(tier);
				if (tierSprites != null)
				{
					long num = combo * 1717986919L;
					long num2 = ((long)((ulong)num >> 34 << 34) >> 34) & 0xFFFFFFFFL;
					num = (long)((ulong)num >> 63);
					long num3 = ((int)num2 + (int)num) * 1717986919L;
					int num4 = (int)num2 + (int)num;
					int digitsSize = combo.GetDigitsSize();
					_titleImage.sprite = tierSprites.TitleSprite;
					SetDigit(_oneDigitFrame, _oneDigitBaseImage, _oneDigitFillImage, digitsSize < 1, combo - num4 * 10, tierSprites);
					SetDigit(_twoDigitFrame, _twoDigitBaseImage, _twoDigitFillImage, digitsSize < 2, num4 - ((int)(((long)((ulong)num3 >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)num3 >> 63)) * 10, tierSprites);
					GameObject threeDigitFrame = _threeDigitFrame;
					Image threeDigitBaseImage = _threeDigitBaseImage;
					Image threeDigitFillImage = _threeDigitFillImage;
					long num5 = ((long)((ulong)(combo * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL;
					long num6 = ((int)num5 + (int)((ulong)(combo * 1374389535L) >> 63)) * 1717986919L;
					SetDigit(threeDigitFrame, threeDigitBaseImage, threeDigitFillImage, digitsSize < 3, (int)num5 + (int)((ulong)(combo * 1374389535L) >> 63) - ((int)(((long)((ulong)num6 >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)num6 >> 63)) * 10, tierSprites);
					GameObject fourDigitFrame = _fourDigitFrame;
					Image fourDigitBaseImage = _fourDigitBaseImage;
					Image fourDigitFillImage = _fourDigitFillImage;
					long num7 = ((long)((ulong)(combo * 274877907L) >> 38 << 38) >> 38) & 0xFFFFFFFFL;
					long num8 = ((int)num7 + (int)((ulong)(combo * 274877907L) >> 63)) * 1717986919L;
					SetDigit(fourDigitFrame, fourDigitBaseImage, fourDigitFillImage, digitsSize < 4, (int)num7 + (int)((ulong)(combo * 274877907L) >> 63) - ((int)(((long)((ulong)num8 >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)num8 >> 63)) * 10, tierSprites);
					ApplyGlow(digitsSize, tierSprites);
				}
			}
		}

		private void SetDigit(GameObject frame, Image baseImage, Image fillImage, bool disabledDigit, int number, LiveComboSpriteAsset.TierSprites tierSprites)
		{
			if (disabledDigit)
			{
				frame.SetActiveFast(active: false);
				return;
			}
			frame.SetActiveFast(active: true);
			baseImage.sprite = GetDigitSprite(tierSprites.BaseDigitSprites, number);
			fillImage.sprite = GetDigitSprite(tierSprites.FillDigitSprites, number);
		}

		private static Sprite GetDigitSprite(Sprite[] sprites, int number)
		{
			if (sprites == null)
			{
				return null;
			}
			if ((uint)number >> 31 << 31 != 0)
			{
				return null;
			}
			if (sprites.Length > number)
			{
				return sprites[number];
			}
			return null;
		}

		private void ApplyGlow(int digitCount, LiveComboSpriteAsset.TierSprites tierSprites)
		{
			Sprite glowSprite = tierSprites.GlowSprite;
			bool flag = glowSprite == null;
			Image glowImage = _glowImage;
			if (flag)
			{
				glowImage.gameObject.SetActiveFast(active: false);
				_appliedGlowDigitCount = -1;
				return;
			}
			glowImage.gameObject.SetActiveFast(active: true);
			_glowImage.sprite = glowSprite;
			if (_appliedGlowDigitCount != digitCount)
			{
				Image glowImage2 = _glowImage;
				_appliedGlowDigitCount = digitCount;
				Vector2 sizeDelta = glowImage2.rectTransform.sizeDelta;
				float x = CalculateGlowWidth(digitCount);
				_glowImage.rectTransform.sizeDelta = new Vector2
				{
					x = x,
					y = sizeDelta.y
				};
			}
		}

		private float CalculateGlowWidth(int digitCount)
		{
			HorizontalOrVerticalLayoutGroup layoutGroup = _layoutGroup;
			float digitWidth = _digitWidth;
			float glowWidthMargin = _glowWidthMargin;
			return digitWidth * (float)digitCount + layoutGroup.spacing * (float)(digitCount + -1) + glowWidthMargin * 2f;
		}
	}
}
