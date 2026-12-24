using System;
using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App
{
	public class UISpriteNumberUnit : UIPart
	{
		private static readonly Vector2 _anchorCenter = new Vector2
		{
			x = 0.5f,
			y = 0.5f
		};

		[SerializeField]
		private Image _image;

		private bool _spriteApplied;

		private float _sizeScale = 1f;

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void SetSizeScale(float sizeScale)
		{
			_sizeScale = sizeScale;
			ApplySize();
		}

		public void SetSprite(Sprite sprite)
		{
			if (!_spriteApplied || !(_image.sprite == sprite))
			{
				_image.sprite = sprite;
				ApplySize();
				_image.rectTransform.anchorMin = _anchorCenter;
				_image.rectTransform.anchorMax = _anchorCenter;
				_spriteApplied = true;
			}
		}

		private void ApplySize()
		{
			if (!(_image.sprite == null))
			{
				_image.SetNativeSize();
				float sizeScale = _sizeScale;
				float epsilon = Mathf.Epsilon;
				float num = Math.Abs(1f - sizeScale);
				float num2 = Math.Abs(sizeScale);
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = Math.Abs(sizeScale);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (!(num < num12))
				{
					RectTransform rectTransform = _image.rectTransform;
					Vector2 sizeDelta = rectTransform.sizeDelta;
					float sizeScale2 = _sizeScale;
					rectTransform.sizeDelta = new Vector2
					{
						x = sizeDelta.x * sizeScale2,
						y = sizeDelta.y * sizeScale2
					};
				}
			}
		}
	}
}
