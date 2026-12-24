using System;
using UnityEngine;

namespace App.UI.Common
{
	[RequireComponent(typeof(RectTransform))]
	public class DialogSizeFitter : MonoBehaviour
	{
		[SerializeField]
		private DialogSizeSettings? _settings;

		[SerializeField]
		private DialogSize _size;

		private RectTransform? _rectTransform;

		private RectTransform RectTransform
		{
			get
			{
				RectTransform rectTransform = _rectTransform;
				if (rectTransform is null)
				{
					Transform transform = base.transform;
					if (transform is not null && !(transform is RectTransform))
					{
						throw new InvalidCastException();
					}
					rectTransform = (_rectTransform = transform as RectTransform);
				}
				return rectTransform;
			}
		}

		private void Awake()
		{
			ApplySize(_size);
		}

		public void SetSize(DialogSize size)
		{
			_size = size;
			ApplySize(size);
		}

		private void ApplySize(DialogSize size)
		{
			Vector2 dimension;
			if (_settings == null)
			{
				Debug.LogWarning("[DialogSizeFitter] DialogSizeSettings is not assigned.", this);
			}
			else if (_settings.TryGetSize(size, out dimension))
			{
				RectTransform.sizeDelta = dimension;
			}
			else
			{
				Debug.LogWarning(string.Format("[{0}] Size '{1}' not found in settings.", "DialogSizeFitter", size), this);
			}
		}
	}
}
