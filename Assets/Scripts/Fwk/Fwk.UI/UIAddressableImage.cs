using UnityEngine;
using UnityEngine.UI;

namespace Fwk.UI
{
	public class UIAddressableImage : UIPart
	{
		[SerializeField]
		private AspectRatioFitter _aspectRatioFitter;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private Sprite _emptySprite;

		[SerializeField]
		private GameObject? _loadingGameObject;

		private AspectRatioFitter.AspectMode? _aspectMode;

		private void Awake()
		{
			if (_aspectRatioFitter != null)
			{
				bool hasValue = ((AspectRatioFitter.AspectMode?)_aspectMode).HasValue;
				AspectRatioFitter aspectRatioFitter = _aspectRatioFitter;
				if (hasValue)
				{
					aspectRatioFitter.aspectMode = _aspectMode.Value;
					return;
				}
				AspectRatioFitter.AspectMode aspectMode = aspectRatioFitter.aspectMode;
				AspectRatioFitter.AspectMode? aspectMode2 = null;
				_aspectMode = aspectMode;
			}
		}
	}
}
