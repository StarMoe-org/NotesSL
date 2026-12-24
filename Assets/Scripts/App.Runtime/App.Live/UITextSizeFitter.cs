using NaughtyAttributes;
using TMPro;
using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(TMP_Text))]
	public class UITextSizeFitter : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private TMP_Text _text;

		[SerializeField]
		private int _widthMax;

		[Button(null, EButtonEnableMode.Always)]
		public void FitSize()
		{
			int widthMax = _widthMax;
			if (widthMax >= 1)
			{
				RectTransform rectTransform = _rectTransform;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new Vector2
				{
					x = widthMax,
					y = sizeDelta.y
				};
			}
			TMP_Text text = _text;
			int widthMax2;
			float textWidth;
			float textHeight;
			RectTransform rectTransform2;
			if (text.enableAutoSizing)
			{
				text.enableWordWrapping = false;
				_text.ForceMeshUpdate();
				widthMax2 = _widthMax;
				textWidth = GetTextWidth();
				textHeight = GetTextHeight();
				rectTransform2 = _rectTransform;
			}
			else
			{
				text.ForceMeshUpdate();
				widthMax2 = _widthMax;
				textWidth = GetTextWidth();
				textHeight = GetTextHeight();
				rectTransform2 = _rectTransform;
			}
			rectTransform2.sizeDelta = new Vector2
			{
				x = ((!(textWidth > (float)widthMax2) || widthMax2 <= 0) ? textWidth : ((float)widthMax2)),
				y = textHeight
			};
		}

		public float GetTextWidth()
		{
			return _text.preferredWidth;
		}

		public float GetTextHeight()
		{
			return _text.preferredHeight;
		}

		private void Reset()
		{
			bool flag = TryGetComponent<RectTransform>(out _rectTransform);
			TryGetComponent<TMP_Text>(out _text);
		}
	}
}
