using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
	public class UIUrlImage : UIPart
	{
		[SerializeField]
		private AspectRatioFitter _aspectRatioFitter;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private RawImage _image;

		[SerializeField]
		private Texture _emptyTexture;

		[SerializeField]
		private GameObject? _loadingGameObject;

		[SerializeField]
		[Header("Optional")]
		private Texture? _loadFailedTexture;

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
