using System;
using App.UI.Common;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class UIConfirmDialogWidget : UIDialogWidget
	{
		[SerializeField]
		private DialogSizeFitter? _dialogSizeFitter;

		[SerializeField]
		private UIToggleItem _toggle;

		[SerializeField]
		private DialogDecoratedButton _dialogDecoratedButton;

		[SerializeField]
		[Header("画像表示(オプション)")]
		private GameObject _optionalImageRoot;

		[SerializeField]
		private UIUrlImage _urlImage;

		private Action<(UIConfirmDialogConfirmed confirmed, bool isChecked)>? _onConfirm;

		private RenderMode _originalRenderMode;

		protected override void Awake()
		{
			base.Awake();
			RegisterButtonTappedFunction(OnButtonTapped);
		}

		public void Init(Action<(UIConfirmDialogConfirmed confirmed, bool isChecked)> onConfirm, DialogSize size = DialogSize.Modal_S)
		{
			Init();
			_onConfirm = onConfirm;
			SetDialogSize(size);
		}

		public void SetOnConfirm(Action<(UIConfirmDialogConfirmed confirmed, bool isChecked)> onConfirm)
		{
			_onConfirm = onConfirm;
		}

		public void SetDialogSize(DialogSize size)
		{
			_dialogSizeFitter?.SetSize(size);
		}

		public void DisableBlur()
		{
			SetUseBlur(useBlur: false);
		}

		public void SetOverlay()
		{
			_originalRenderMode = GetRenderMode();
			SetRenderMode(RenderMode.ScreenSpaceOverlay);
		}

		public void RestoreRenderMode()
		{
			SetRenderMode(_originalRenderMode);
		}

		public void SetupView(string title, string message, string? toggleMessage, string? okTextId, string? cancelTextId, bool hideTitleArea = false, string? extraTextId = null, bool isCloseButtonActive = true, bool isOkButtonHighlight = true, bool isCancelButtonHighlight = false, bool isExtraButtonHighlight = false, bool hideCancelButton = false)
		{
			if (hideTitleArea)
			{
				HideTitle();
			}
			else
			{
				ShowTitle();
			}
			TitleText.SetText(title);
			MessageText.SetText(message);
			_toggle.gameObject.SetActiveFast(!string.IsNullOrEmpty(toggleMessage));
			_toggle.SetIsOn(isOn: false);
			_toggle.SetText(toggleMessage);
			ChangeButtonActive(DialogButtonType.CloseButton, isCloseButtonActive);
			_dialogDecoratedButton.ChangeOneButtonAppearance(isOkButtonHighlight ? UIDecoratedNormalButton.AppearanceType.Positive : UIDecoratedNormalButton.AppearanceType.Normal);
			_dialogDecoratedButton.ChangeTwoButtonAppearance(isCancelButtonHighlight ? UIDecoratedNormalButton.AppearanceType.Positive : UIDecoratedNormalButton.AppearanceType.Normal);
			_dialogDecoratedButton.ChangeThreeButtonAppearance(isExtraButtonHighlight ? UIDecoratedNormalButton.AppearanceType.Positive : UIDecoratedNormalButton.AppearanceType.Normal);
			if (string.IsNullOrEmpty(okTextId))
			{
				RestoreButtonText(DialogButtonType.OneButton);
			}
			else
			{
				SetDialogButton(DialogButtonType.OneButton, okTextId);
			}
			if (string.IsNullOrEmpty(cancelTextId))
			{
				RestoreButtonText(DialogButtonType.TwoButton);
			}
			else
			{
				SetDialogButton(DialogButtonType.TwoButton, cancelTextId);
			}
			if (string.IsNullOrEmpty(extraTextId))
			{
				ChangeButtonActive(DialogButtonType.ThreeButton, isActive: false);
			}
			else
			{
				SetDialogButton(DialogButtonType.ThreeButton, extraTextId);
			}
			ChangeButtonActive(DialogButtonType.TwoButton, !hideCancelButton);
		}

		private void OnButtonTapped(DialogButtonType type)
		{
			switch (type)
			{
			case DialogButtonType.OneButton:
			{
				Action<(UIConfirmDialogConfirmed, bool)> onConfirm = _onConfirm;
				if (onConfirm != null)
				{
					bool isOn = _toggle.IsOn;
					UIConfirmDialogConfirmed item = UIConfirmDialogConfirmed.Ok;
					(UIConfirmDialogConfirmed, bool) tuple = default;
					onConfirm((item, isOn));
				}
				break;
			}
			case DialogButtonType.CloseButton:
			{
				Action<(UIConfirmDialogConfirmed, bool)> onConfirm = _onConfirm;
				if (onConfirm != null)
				{
					bool isOn = _toggle.IsOn;
					UIConfirmDialogConfirmed item = UIConfirmDialogConfirmed.Close;
					(UIConfirmDialogConfirmed, bool) tuple = default;
					onConfirm((item, isOn));
				}
				break;
			}
			case DialogButtonType.ThreeButton:
			{
				Action<(UIConfirmDialogConfirmed, bool)> onConfirm = _onConfirm;
				if (onConfirm != null)
				{
					bool isOn = _toggle.IsOn;
					UIConfirmDialogConfirmed item = UIConfirmDialogConfirmed.Extra;
					(UIConfirmDialogConfirmed, bool) tuple = default;
					onConfirm((item, isOn));
				}
				break;
			}
			case DialogButtonType.TwoButton:
			{
				Action<(UIConfirmDialogConfirmed, bool)> onConfirm = _onConfirm;
				if (onConfirm != null)
				{
					bool isOn = _toggle.IsOn;
					UIConfirmDialogConfirmed item = UIConfirmDialogConfirmed.Cancel;
					(UIConfirmDialogConfirmed, bool) tuple = default;
					onConfirm((item, isOn));
				}
				break;
			}
			}
		}
	}
}
