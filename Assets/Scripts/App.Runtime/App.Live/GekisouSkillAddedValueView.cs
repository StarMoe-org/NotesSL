using System;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class GekisouSkillAddedValueView : GekisouSkillAddedValueViewBase
	{
		[SerializeField]
		private WorldSpriteNumberView _addedValueCount;

		[SerializeField]
		private SpriteRenderer _skillTextRenderer;

		[SerializeField]
		private SpriteRenderer _plusRenderer;

		[SerializeField]
		private WorldSpriteSlideFadeAnimation _slideFadeAnimation;

		[SerializeField]
		[Header("数字列の右端に追従させる場合のみ配線する（未配線なら配置位置に固定表示）")]
		private WorldLayoutSuffixElement _suffixElement;

		private float _fixedCenterLocalX;

		private bool _isFixedCenterCaptured;

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset)
		{
			if (!(numberSpriteAsset == null))
			{
				_addedValueCount.SetSprites(numberSpriteAsset.DigitSprites);
				_skillTextRenderer.sprite = numberSpriteAsset.SkillTextSprite;
				_plusRenderer.sprite = numberSpriteAsset.PlusSprite;
			}
		}

		protected override void OnInitialize()
		{
			if (!_isFixedCenterCaptured)
			{
				_fixedCenterLocalX = transform.localPosition.x;
				_isFixedCenterCaptured = true;
			}
			_addedValueCount.Initialize();
			_slideFadeAnimation.Initialize();
		}

		protected override void PlayIn(int addedValue)
		{
			_addedValueCount.UpdateView(addedValue);
			ApplySkillTextCenter();
			WorldSpriteSlideFadeAnimation slideFadeAnimation;
			float centerLocalX;
			if (_suffixElement != null)
			{
				_suffixElement.SetActive(isActive: true);
				WorldLayoutSuffixElement suffixElement = _suffixElement;
				slideFadeAnimation = _slideFadeAnimation;
				centerLocalX = suffixElement.LayoutedLocalX;
			}
			else
			{
				gameObject.SetActiveFast(active: true);
				slideFadeAnimation = _slideFadeAnimation;
				centerLocalX = _fixedCenterLocalX;
			}
			slideFadeAnimation.PlayIn(centerLocalX);
		}

		protected override void PlayOut(Action onComplete)
		{
			_slideFadeAnimation.PlayOut(onComplete);
		}

		private void ApplySkillTextCenter()
		{
			Transform transform = _skillTextRenderer.transform;
			Vector3 localPosition = transform.localPosition;
			float contentCenterLocalX = _addedValueCount.ContentCenterLocalX;
			transform.localPosition = new Vector3
			{
				x = contentCenterLocalX,
				y = localPosition.y,
				z = localPosition.z
			};
		}

		protected override void SetVisible(bool isVisible)
		{
			if (_suffixElement != null)
			{
				_suffixElement.SetActive(isVisible);
			}
			else
			{
				gameObject.SetActiveFast(isVisible);
			}
		}
	}
}
