using System;
using Fwk.UI;
using NaughtyAttributes;
using UnityEngine;

namespace App.UI
{
	public class UIToggleItem : MonoBehaviour
	{
		[SerializeField]
		[Header("見た目、レイアウト関連")]
		private UIToggleButtonFrame.ToggleVisualType _visualType;

		[SerializeField]
		private ToggleItemType _itemType;

		[SerializeField]
		private bool _isOn;

		[SerializeField]
		private Vector2 _paddingLeftRight;

		[SerializeField]
		private float _layoutSpacing;

		[Header("各表示のオフセット設定")]
		[SerializeField]
		private Vector2 _toggleOffset;

		[SerializeField]
		private Vector2 _imageOffset;

		[SerializeField]
		private Vector2 _textOffset;

		[Space(25f)]
		[SerializeField]
		private RectTransform _contents;

		[SerializeField]
		private UIToggle _toggle;

		[SerializeField]
		private UIAddressableImage _addressableImage;

		[SerializeField]
		private UIText _text;

		[SerializeField]
		private UIToggleButtonFrame _activeToggleFrame;

		[SerializeField]
		private UIToggleButtonFrame _inactiveToggleFrame;

		public bool IsOn => _toggle.IsOn;

		public void SetIsOn(bool isOn)
		{
			_toggle.SetToggle(isOn);
		}

		public void SetText(string text)
		{
			_text.SetText(text);
		}
	}
}
