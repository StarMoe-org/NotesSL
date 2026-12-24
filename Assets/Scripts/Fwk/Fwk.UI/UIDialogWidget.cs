using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Display;
using Fwk.Generic;
using Fwk.Input;
using UnityEngine;

namespace Fwk.UI
{
	public class UIDialogWidget : UIWidget
	{
		[SerializeField]
		private GameObject _titleObject;

		[SerializeField]
		private UIText _titleText;

		[SerializeField]
		private DialogButtons _dialogButtons;

		[SerializeField]
		private DialogAnimation _dialogAnimation;

		[Header("Option")]
		[SerializeField]
		private UIText? _messageText;

		[SerializeField]
		private UIPart? _dialogDecoratedButtonPart;

		private Action<DialogButtonType> _onButtonTapped;

		public UIText TitleText => _titleText;

		public UIText? MessageText => _messageText;

		public IDialogButtons DialogButtons => _dialogButtons;

		protected override void OnKilled()
		{
			_onButtonTapped = null;
		}

		protected virtual void SoftReset()
		{
			_onButtonTapped = null;
			_dialogButtons.SoftReset();
			_titleText.SoftReset();
			if (_messageText != null)
			{
				_messageText.SoftReset();
			}
			_titleObject.gameObject.SetActiveFast(active: false);
			_dialogButtons.Hide();
			Hide();
		}

		public void Init()
		{
			Hide();
			OnInit();
		}

		public virtual void OnInit()
		{
		}

		protected override void OnShown()
		{
			_dialogButtons.RegisterTappedFunction(OnButtonTapped);
		}

		protected override void OnHidden()
		{
			_dialogButtons.UnregisterTappedFunction();
			transform.localScale = new Vector3
			{
				z = 1f
			};
		}

		protected void OnButtonTapped(TapEventData data)
		{
			DialogButtons dialogButtons = _dialogButtons;
			Action<DialogButtonType> onButtonTapped;
			DialogButtonType obj;
			if (data.Index == dialogButtons.OneButtonIndex)
			{
				onButtonTapped = _onButtonTapped;
				if (onButtonTapped == null)
				{
					return;
				}
				obj = DialogButtonType.OneButton;
			}
			else
			{
				DialogButtons dialogButtons2 = _dialogButtons;
				if (data.Index == dialogButtons2.TwoButtonIndex)
				{
					onButtonTapped = _onButtonTapped;
					if (onButtonTapped == null)
					{
						return;
					}
					obj = DialogButtonType.TwoButton;
				}
				else
				{
					DialogButtons dialogButtons3 = _dialogButtons;
					if (data.Index == dialogButtons3.ThreeButtonIndex)
					{
						onButtonTapped = _onButtonTapped;
						if (onButtonTapped == null)
						{
							return;
						}
						obj = DialogButtonType.ThreeButton;
					}
					else
					{
						DialogButtons dialogButtons4 = _dialogButtons;
						if (data.Index != dialogButtons4.CloseButtonIndex)
						{
							return;
						}
						onButtonTapped = _onButtonTapped;
						if (onButtonTapped == null)
						{
							return;
						}
						obj = DialogButtonType.CloseButton;
					}
				}
			}
			onButtonTapped(obj);
		}

		protected override async UniTask OnOpen(TransitionType transitionType, CancellationToken token)
		{
			using (SingletonBase<InputManager>.Instance.UseLock())
			{
				await _dialogAnimation.PlayInAnimation(token);
			}
		}

		protected override async UniTask OnClose(TransitionType transitionType, CancellationToken token)
		{
			using (SingletonBase<InputManager>.Instance.UseLock())
			{
				await _dialogAnimation.PlayOutAnimation(token);
			}
		}

		public void RestoreButtonText(DialogButtonType dialogButtonType)
		{
			_dialogButtons.RestoreButtonText(dialogButtonType);
		}

		public void SetDialogButton(DialogButtonType dialogButtonType, string textId = null, long buttonSoundId = -1L, bool isHighlight = false)
		{
			_dialogButtons.SetDialogButton(dialogButtonType, textId, buttonSoundId, isHighlight);
		}

		public void ChangeButtonActive(DialogButtonType dialogButtonType, bool isActive)
		{
			DialogButtons dialogButtons = _dialogButtons;
			if (isActive)
			{
				dialogButtons.ShowButton(dialogButtonType);
			}
			else
			{
				dialogButtons.HideButton(dialogButtonType);
			}
		}

		public void RegisterButtonTappedFunction(Action<DialogButtonType> func)
		{
			_onButtonTapped = func;
		}

		public void ShowTitle()
		{
			if (_titleObject != null)
			{
				_titleObject.SetActiveFast(active: true);
			}
			if (_titleText != null)
			{
				_titleText.Show();
			}
		}

		public void HideTitle()
		{
			if (_titleObject != null)
			{
				_titleObject.SetActiveFast(active: false);
			}
			if (_titleText != null)
			{
				_titleText.Hide();
			}
		}
	}
}
