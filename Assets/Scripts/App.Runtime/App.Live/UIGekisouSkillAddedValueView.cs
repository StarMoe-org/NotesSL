using System;
using ManualLayout;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIGekisouSkillAddedValueView : GekisouSkillAddedValueViewBase
	{
		[SerializeField]
		private UISpriteNumberView _addedValueCount;

		[SerializeField]
		private Image _skillTextImage;

		[SerializeField]
		private Image _plusImage;

		[SerializeField]
		private ManualHorizontalLayoutGroup _layoutGroup;

		[SerializeField]
		private UISpriteSlideFadeAnimation _slideFadeAnimation;

		[SerializeField]
		[Header("各パーツの拡縮率（レイアウトは実寸で並べるため localScale ではなくサイズへ反映する）")]
		private float _skillTextScale = 0.75f;

		[SerializeField]
		private float _plusScale = 0.25f;

		[SerializeField]
		private float _digitScale = 0.3f;

		private RectTransform _rectTransformCache;

		private float _fixedCenterAnchoredX;

		private bool _isFixedCenterCaptured;

		private RectTransform RectTransform
		{
			get
			{
				RectTransform result;
				if (_rectTransformCache == null)
				{
					Transform transform = base.transform;
					if (transform is not null && !(transform is RectTransform))
					{
						throw new InvalidCastException();
					}
					result = (_rectTransformCache = transform as RectTransform);
				}
				else
				{
					result = _rectTransformCache;
				}
				return result;
			}
		}

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset)
		{
			if (!(numberSpriteAsset == null))
			{
				_addedValueCount.SetSprites(numberSpriteAsset.DigitSprites);
				_addedValueCount.SetUnitSizeScale(_digitScale);
				_skillTextImage.sprite = numberSpriteAsset.SkillTextSprite;
				_plusImage.sprite = numberSpriteAsset.PlusSprite;
				ApplyPartScales();
			}
		}

		private void ApplyPartScales()
		{
			ApplySpriteScale(_skillTextImage, _skillTextScale);
			ApplySpriteScale(_plusImage, _plusScale);
		}

		private static void ApplySpriteScale(Image image, float scale)
		{
			if (!(image.sprite == null))
			{
				image.SetNativeSize();
				RectTransform rectTransform = image.rectTransform;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new Vector2
				{
					x = sizeDelta.x * scale,
					y = sizeDelta.y * scale
				};
			}
		}

		protected override void OnInitialize()
		{
			if (!_isFixedCenterCaptured)
			{
				_fixedCenterAnchoredX = RectTransform.anchoredPosition.x;
				_isFixedCenterCaptured = true;
			}
			_addedValueCount.Initialize();
			ApplyPartScales();
			_layoutGroup.SetLayout();
			_slideFadeAnimation.Initialize();
		}

		protected override void PlayIn(int addedValue)
		{
			_addedValueCount.UpdateView(addedValue);
			_layoutGroup.SetLayout();
			gameObject.SetActiveFast(active: true);
			_slideFadeAnimation.PlayIn(_fixedCenterAnchoredX);
		}

		protected override void PlayOut(Action onComplete)
		{
			_slideFadeAnimation.PlayOut(onComplete);
		}

		protected override void SetVisible(bool isVisible)
		{
			gameObject.SetActiveFast(isVisible);
		}
	}
}
