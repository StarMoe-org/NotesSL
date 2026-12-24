using System;
using DG.Tweening;
using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIBattleLiveHeaderPlayerIcon : UIPart
	{
		[SerializeField]
		private float _baseSize = 80f;

		[SerializeField]
		private float _selfSize = 100f;

		[SerializeField]
		private Image _icconImage;

		[SerializeField]
		private Image _baseImage;

		[SerializeField]
		private RectTransform _iconRoot;

		[SerializeField]
		private GameObject _youObject;

		[SerializeField]
		private CanvasGroup _crownCanvasGroup;

		[SerializeField]
		private CanvasGroup _coverCanvasGroup;

		public float BaseSize => _baseSize;

		public float SelfSize => _selfSize;

		public void Initialize(Color color, Sprite iconSprite, bool self)
		{
			_baseImage.color = color;
			_youObject.SetActive(self);
			_crownCanvasGroup.alpha = 0f;
			_icconImage.sprite = iconSprite;
			RectTransform iconRoot = _iconRoot;
			float selfSize = _selfSize;
			float baseSize = _baseSize;
			iconRoot.sizeDelta = new Vector2
			{
				x = ((!self) ? baseSize : selfSize),
				y = ((!self) ? baseSize : selfSize)
			};
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
