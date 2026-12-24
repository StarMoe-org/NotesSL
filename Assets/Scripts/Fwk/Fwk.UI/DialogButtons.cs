using System;
using System.Collections.Generic;
using Fwk.Localization;
using UnityEngine;

namespace Fwk.UI
{
	public class DialogButtons : UIPart, IDialogButtons
	{
		[SerializeField]
		private UIButton _oneButton;

		[SerializeField]
		private UIButton _twoButton;

		[SerializeField]
		private UIButton _threeButton;

		[SerializeField]
		private UIButton _closeButton;

		private readonly Dictionary<DialogButtonType, string> _originButtonTextIdsByButtonType = new Dictionary<DialogButtonType, string>();

		public UIButton OneButton => _oneButton;

		public UIButton TwoButton => _twoButton;

		public int OneButtonIndex
		{
			get
			{
				if (_oneButton != null)
				{
					return _oneButton.Index;
				}
				return -1;
			}
		}

		public int TwoButtonIndex
		{
			get
			{
				if (_twoButton != null)
				{
					return _twoButton.Index;
				}
				return -1;
			}
		}

		public int ThreeButtonIndex
		{
			get
			{
				if (_threeButton != null)
				{
					return _threeButton.Index;
				}
				return -1;
			}
		}

		public int CloseButtonIndex
		{
			get
			{
				if (_closeButton != null)
				{
					return _closeButton.Index;
				}
				return -1;
			}
		}

		public void SoftReset()
		{
			if (_oneButton != null)
			{
				_oneButton.SoftReset();
				_oneButton.Unlock();
				_oneButton.Hide();
			}
			if (_twoButton != null)
			{
				_twoButton.SoftReset();
				_twoButton.Unlock();
				_twoButton.Hide();
			}
			if (_threeButton != null)
			{
				_threeButton.SoftReset();
				_threeButton.Unlock();
				_threeButton.Hide();
			}
			if (_closeButton != null)
			{
				_closeButton.SoftReset();
				_closeButton.Unlock();
				_closeButton.Hide();
			}
		}

		private void Awake()
		{
			if (_oneButton != null)
			{
				_oneButton.Index = 0;
			}
			if (_twoButton != null)
			{
				_twoButton.Index = 1;
			}
			if (_threeButton != null)
			{
				_threeButton.Index = 2;
			}
			if (_closeButton != null)
			{
				_closeButton.Index = 99;
				_closeButton.IgnoreTapWhileInputFieldSelected = true;
			}
		}

		protected override void OnHidden()
		{
			if (_oneButton != null)
			{
				_oneButton.Hide();
			}
			if (_twoButton != null)
			{
				_twoButton.Hide();
			}
			if (_threeButton != null)
			{
				_threeButton.Hide();
			}
			if (_closeButton != null)
			{
				_closeButton.Hide();
			}
		}

		public void RegisterTappedFunction(Action<TapEventData> func)
		{
			if (_oneButton != null)
			{
				_oneButton.Event.RegisterTappedFunction(func);
			}
			if (_twoButton != null)
			{
				_twoButton.Event.RegisterTappedFunction(func);
			}
			if (_threeButton != null)
			{
				_threeButton.Event.RegisterTappedFunction(func);
			}
			if (_closeButton != null)
			{
				_closeButton.Event.RegisterTappedFunction(func);
			}
		}

		public void UnregisterTappedFunction()
		{
			if (_oneButton != null)
			{
				_oneButton.Event.RegisterTappedFunction(null);
			}
			if (_twoButton != null)
			{
				_twoButton.Event.RegisterTappedFunction(null);
			}
			if (_threeButton != null)
			{
				_threeButton.Event.RegisterTappedFunction(null);
			}
			if (_closeButton != null)
			{
				_closeButton.Event.RegisterTappedFunction(null);
			}
		}

		public void RestoreButtonText(DialogButtonType dialogButtonType)
		{
			if (_originButtonTextIdsByButtonType.TryGetValue(dialogButtonType, out var value))
			{
				switch (dialogButtonType)
				{
				case DialogButtonType.OneButton:
					_oneButton.Text.Localize.SetMasterTextId(value);
					break;
				case DialogButtonType.CloseButton:
					_closeButton.Text.Localize.SetMasterTextId(value);
					break;
				case DialogButtonType.ThreeButton:
					_threeButton.Text.Localize.SetMasterTextId(value);
					break;
				case DialogButtonType.TwoButton:
					_twoButton.Text.Localize.SetMasterTextId(value);
					break;
				}
			}
		}

		public void SetDialogButton(DialogButtonType dialogButtonType, string textId = null, long buttonSoundId = -1L, bool isHighlight = false)
		{
			UIButton uIButton;
			switch (dialogButtonType)
			{
			default:
				return;
			case DialogButtonType.OneButton:
				if (!_originButtonTextIdsByButtonType.ContainsKey(DialogButtonType.OneButton))
				{
					LocalizeText localize3 = _oneButton.Text.Localize;
					_originButtonTextIdsByButtonType.Add(DialogButtonType.OneButton, localize3.MasterTextID);
				}
				_oneButton.Text.Localize.SetMasterTextId(textId);
				uIButton = _oneButton;
				if (buttonSoundId >= 1L)
				{
					uIButton.Sound.SetMasterSoundIDForTappedSe(buttonSoundId);
				}
				if (isHighlight)
				{
					uIButton.ChangeHighlightState();
					uIButton = _oneButton;
				}
				break;
			case DialogButtonType.CloseButton:
				EnableCloseButton(textId, buttonSoundId, isHighlight);
				return;
			case DialogButtonType.ThreeButton:
				if (!_originButtonTextIdsByButtonType.ContainsKey(DialogButtonType.ThreeButton))
				{
					LocalizeText localize2 = _threeButton.Text.Localize;
					_originButtonTextIdsByButtonType.Add(DialogButtonType.ThreeButton, localize2.MasterTextID);
				}
				_threeButton.Text.Localize.SetMasterTextId(textId);
				uIButton = _threeButton;
				if (buttonSoundId >= 1L)
				{
					uIButton.Sound.SetMasterSoundIDForTappedSe(buttonSoundId);
				}
				if (isHighlight)
				{
					uIButton.ChangeHighlightState();
					uIButton = _threeButton;
				}
				break;
			case DialogButtonType.TwoButton:
				if (!_originButtonTextIdsByButtonType.ContainsKey(DialogButtonType.TwoButton))
				{
					LocalizeText localize = _twoButton.Text.Localize;
					_originButtonTextIdsByButtonType.Add(DialogButtonType.TwoButton, localize.MasterTextID);
				}
				_twoButton.Text.Localize.SetMasterTextId(textId);
				uIButton = _twoButton;
				if (buttonSoundId >= 1L)
				{
					uIButton.Sound.SetMasterSoundIDForTappedSe(buttonSoundId);
				}
				if (isHighlight)
				{
					uIButton.ChangeHighlightState();
					uIButton = _twoButton;
				}
				break;
			}
			uIButton.Show();
		}

		public void EnableCloseButton(string textId = null, long buttonSoundId = -1L, bool isHighlight = false)
		{
			if (_closeButton.Text != null && !string.IsNullOrEmpty(textId))
			{
				if (!_originButtonTextIdsByButtonType.ContainsKey(DialogButtonType.CloseButton))
				{
					LocalizeText localize = _closeButton.Text.Localize;
					_originButtonTextIdsByButtonType.Add(DialogButtonType.CloseButton, localize.MasterTextID);
				}
				_closeButton.Text.Localize.SetMasterTextId(textId);
			}
			UIButton closeButton = _closeButton;
			if (buttonSoundId >= 1L)
			{
				closeButton.Sound.SetMasterSoundIDForTappedSe(buttonSoundId);
			}
			if (isHighlight)
			{
				closeButton.ChangeHighlightState();
				closeButton = _closeButton;
			}
			closeButton.Show();
		}

		public void HideButton(DialogButtonType dialogButtonType)
		{
			switch (dialogButtonType)
			{
			case DialogButtonType.OneButton:
				_oneButton.Hide();
				break;
			case DialogButtonType.CloseButton:
				_closeButton.Hide();
				break;
			case DialogButtonType.ThreeButton:
				_threeButton.Hide();
				break;
			default:
				throw new ArgumentOutOfRangeException("dialogButtonType", dialogButtonType, null);
			case DialogButtonType.TwoButton:
				_twoButton.Hide();
				break;
			}
		}

		public void ShowButton(DialogButtonType dialogButtonType)
		{
			switch (dialogButtonType)
			{
			case DialogButtonType.OneButton:
				_oneButton.Show();
				break;
			case DialogButtonType.CloseButton:
				_closeButton.Show();
				break;
			case DialogButtonType.ThreeButton:
				_threeButton.Show();
				break;
			default:
				throw new ArgumentOutOfRangeException("dialogButtonType", dialogButtonType, null);
			case DialogButtonType.TwoButton:
				_twoButton.Show();
				break;
			}
		}
	}
}
