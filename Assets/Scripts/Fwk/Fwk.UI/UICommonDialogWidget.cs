using System;
using TMPro;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class UICommonDialogWidget : UIDialogWidget
	{
		[SerializeField]
		private UIToggle _toggle;

		[SerializeField]
		private GameObject _messageTitleLine;

		[SerializeField]
		private UIText _messageTitleText;

		private FontStyles? _messageTextDefaultFontStyle;

		protected override void SoftReset()
		{
			base.SoftReset();
			ClearContents();
		}

		private void ClearContents()
		{
			RestoreMessageTextFontStyle();
			_toggle.UnregisterOnToggleChangedByTap();
			_toggle.SetToggle(isOn: false);
			_toggle.Hide();
			_messageTitleLine.SetActiveFast(active: false);
			_messageTitleText.Hide();
		}

		private void RestoreMessageTextFontStyle()
		{
			if (!(MessageText == null) && !(MessageText.TargetText == null))
			{
				UIText messageText = MessageText;
				bool hasValue = ((FontStyles?)_messageTextDefaultFontStyle).HasValue;
				TMP_Text targetText = messageText.TargetText;
				if (!hasValue)
				{
					FontStyles fontStyle = targetText.fontStyle;
					FontStyles? fontStyles = null;
					_messageTextDefaultFontStyle = fontStyle;
				}
				if (targetText.fontStyle != _messageTextDefaultFontStyle.Value)
				{
					targetText.fontStyle = _messageTextDefaultFontStyle.Value;
				}
			}
		}

		public override void OnInit()
		{
			SoftReset();
		}

		protected override void OnHidden()
		{
			base.OnHidden();
			SoftReset();
		}

		public void SetBlurEnabled(bool enabled)
		{
			SetUseBlur(enabled);
		}
	}
}
