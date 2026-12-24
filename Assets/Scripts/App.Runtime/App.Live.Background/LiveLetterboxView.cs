using App.Utility;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live.Background
{
	public sealed class LiveLetterboxView : MonoBehaviour
	{
		[SerializeField]
		[Header("帯 Image 参照（不要な方向は未指定で OK）")]
		private Image? _leftBand;

		[SerializeField]
		private Image? _rightBand;

		[SerializeField]
		private Image? _topBand;

		[SerializeField]
		private Image? _bottomBand;

		[Header("上限アスペクト比（長辺/短辺）")]
		[SerializeField]
		[Tooltip("これを超える端末で帯を出す。iPhone 最大(19.5:9)を既定値とする")]
		private float _maxLongShortAspect = 2.1666667f;

		private ScreenManager? _screenManager;

		public void Setup()
		{
			if (_screenManager != null)
			{
				_screenManager.UnregisterResolutionChangedCallback(Apply);
			}
			if (SingletonBehaviour<ScreenManager>.ExistsInstance())
			{
				_screenManager = SingletonBehaviour<ScreenManager>.Instance;
				_screenManager.RegisterResolutionChangedCallback(Apply);
			}
			Apply();
		}

		private void OnDestroy()
		{
			if (_screenManager != null)
			{
				_screenManager.UnregisterResolutionChangedCallback(Apply);
			}
			_screenManager = null;
		}

		private void Apply()
		{
			int width;
			int height;
			if (_screenManager != null)
			{
				ScreenManager screenManager = _screenManager;
				width = screenManager.Width;
				height = screenManager.Height;
			}
			else
			{
				width = Screen.width;
				height = Screen.height;
			}
			LetterboxAspect letterboxAspect = LetterboxAspectCalculator.Calculate(width, height, _maxLongShortAspect);
			if (letterboxAspect.IsActive && !(letterboxAspect.BandRatio * (float)(letterboxAspect.IsPortrait ? height : width) <= 1f))
			{
				Image image;
				if (!letterboxAspect.IsPortrait)
				{
					ConfigureVerticalBand(_leftBand, isLeft: true, letterboxAspect.BandRatio);
					ConfigureVerticalBand(_rightBand, isLeft: false, letterboxAspect.BandRatio);
					SetActive(_topBand, active: false);
					image = _bottomBand;
				}
				else
				{
					ConfigureHorizontalBand(_topBand, isTop: true, letterboxAspect.BandRatio);
					ConfigureHorizontalBand(_bottomBand, isTop: false, letterboxAspect.BandRatio);
					SetActive(_leftBand, active: false);
					image = _rightBand;
				}
				SetActive(image, active: false);
			}
			else
			{
				SetActiveAll(active: false);
			}
		}

		private static void ConfigureHorizontalBand(Image? image, bool isTop, float bandRatio)
		{
			if (!(image == null))
			{
				image.gameObject.SetActive(value: true);
				RectTransform rectTransform = image.rectTransform;
				float y;
				if (isTop)
				{
					rectTransform.anchorMin = new Vector2
					{
						y = 1f - bandRatio
					};
					y = 1f;
				}
				else
				{
					rectTransform.anchorMin = default;
					y = bandRatio;
				}
				rectTransform.anchorMax = new Vector2
				{
					x = 1f,
					y = y
				};
				rectTransform.pivot = new Vector2
				{
					x = 0.5f,
					y = 0.5f
				};
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = Vector2.zero;
			}
		}

		private static void ConfigureVerticalBand(Image? image, bool isLeft, float bandRatio)
		{
			if (!(image == null))
			{
				image.gameObject.SetActive(value: true);
				RectTransform rectTransform = image.rectTransform;
				float x;
				if (isLeft)
				{
					rectTransform.anchorMin = default;
					x = bandRatio;
				}
				else
				{
					rectTransform.anchorMin = new Vector2
					{
						x = 1f - bandRatio
					};
					x = 1f;
				}
				rectTransform.anchorMax = new Vector2
				{
					x = x,
					y = 1f
				};
				rectTransform.pivot = new Vector2
				{
					x = 0.5f,
					y = 0.5f
				};
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = Vector2.zero;
			}
		}

		private void SetActiveAll(bool active)
		{
			SetActive(_leftBand, active);
			SetActive(_rightBand, active);
			SetActive(_topBand, active);
			SetActive(_bottomBand, active);
		}

		private static void SetActive(Image? image, bool active)
		{
			if (image != null)
			{
				image.gameObject.SetActive(active);
			}
		}
	}
}
