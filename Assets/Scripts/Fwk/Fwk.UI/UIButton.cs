using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Fwk.UI
{
	[DisallowMultipleComponent]
	public class UIButton : UIPart, IButtonTapHandler, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IPointerMoveHandler, IPointerClickHandler
	{
		[Header("ボタンの初期状態")]
		[SerializeField]
		private ButtonState.ViewState _initialButtonState;

		[Header("ボタンテキスト")]
		[SerializeField]
		private UIText _buttonText;

		[Header("ボタンアニメーション")]
		[SerializeField]
		private ButtonAnimation _buttonAnimation;

		[Header("ボタンサウンド")]
		[SerializeField]
		private ButtonSound _buttonSound;

		[Header("ボタンの表示状態")]
		[SerializeField]
		private ButtonState[] _buttonStates;

		[Header("ロングタップを許可するか")]
		[SerializeField]
		private bool _allowLongTap;

		[Header("マルチタップを許可するか")]
		[SerializeField]
		private bool _allowMultipleTap;

		[Header("押しっぱなしでタップ完了イベントを連続発行するか")]
		[SerializeField]
		private bool _allowRepeatTap;

		[HideInInspector]
		[SerializeField]
		private bool _continuousInputIntervalDisenabled;

		public readonly ButtonEvent Event = new ButtonEvent();

		private readonly ButtonInput _buttonInput = new ButtonInput();

		private bool _isInitialized;

		public int Index
		{
			get
			{
				return Event.Index;
			}
			set
			{
				Event.Index = value;
			}
		}

		public UIText Text => _buttonText;

		public ButtonSound Sound => _buttonSound;

		public bool AllowLongTap
		{
			set
			{
				if (_allowLongTap != value)
				{
					ButtonInput buttonInput = _buttonInput;
					_allowLongTap = value;
					buttonInput.SetLongTapEnable(value);
				}
			}
		}

		public bool IgnoreTapWhileInputFieldSelected
		{
			get
			{
				return _buttonInput.IgnoreTapWhileInputFieldSelected;
			}
			set
			{
				_buttonInput.IgnoreTapWhileInputFieldSelected = value;
			}
		}

		public bool ContinuousInputIntervalDisenabled
		{
			get
			{
				return _buttonInput.ContinuousInputIntervalDisenabled;
			}
			set
			{
				_buttonInput.ContinuousInputIntervalDisenabled = value;
			}
		}

		public float LongTapProgress => _buttonInput.LongTapProgress;

		protected override void OnKilled()
		{
			_buttonInput.Kill();
			Event.Kill();
		}

		public void SoftReset()
		{
			if (_buttonText != null)
			{
				_buttonText.SoftReset();
			}
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					buttonStates[(nint)num].SoftReset();
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			SoftResetAnimation();
			if (_buttonSound != null)
			{
				_buttonSound.SoftReset();
			}
			_buttonInput.SoftReset();
			Event.SoftReset();
		}

		public void SoftResetAnimation()
		{
			if (_buttonAnimation != null)
			{
				_buttonAnimation.SoftReset();
			}
		}

		private void Awake()
		{
			Init();
			_buttonInput.ContinuousInputIntervalDisenabled = _continuousInputIntervalDisenabled;
		}

		private void Init()
		{
			if (_isInitialized)
			{
				return;
			}
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					buttonStates[(nint)num].Init(_initialButtonState);
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (_buttonAnimation != null)
			{
				_buttonAnimation.Init();
			}
			if (_buttonSound != null)
			{
				_buttonSound.Init();
			}
			_buttonInput.Init(this, this, _allowLongTap, _allowMultipleTap);
			_buttonInput.SetRepeatTapEnable(_allowRepeatTap);
			_isInitialized = true;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (_buttonInput.IsLocking())
			{
				return;
			}
			if (!ButtonInput.IsTouchRevival(eventData))
			{
				ButtonState[] buttonStates = _buttonStates;
				if (buttonStates.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						ButtonState buttonState = buttonStates[(nint)num];
						ButtonState.ViewState currentState = buttonState._currentState;
						if (!buttonState.IsPressedState && !buttonState.IsDisabledState)
						{
							bool ignoreTapStateEffect = buttonState._ignoreTapStateEffect;
							buttonState._prevState = currentState;
							buttonState._currentState = ButtonState.ViewState.Pressed;
							if (!ignoreTapStateEffect)
							{
								buttonState.OnChangePressedState();
							}
						}
						if (num2 + 1 >= buttonStates.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (!(_buttonAnimation != null))
				{
					_buttonInput.OnPointerDown(eventData);
					return;
				}
				_buttonAnimation.PlayPressedAnimation();
			}
			_buttonInput.OnPointerDown(eventData);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ButtonState buttonState = buttonStates[(nint)num];
					ButtonState.ViewState currentState = buttonState._currentState;
					if (!buttonState.IsPressedState)
					{
						if (buttonState.IsDisabledState)
						{
							goto IL_0116;
						}
						bool ignoreTapStateEffect = buttonState._ignoreTapStateEffect;
						buttonState._prevState = currentState;
						buttonState._currentState = ButtonState.ViewState.Pressed;
						if (!ignoreTapStateEffect)
						{
							buttonState.OnChangePressedState();
						}
					}
					buttonState.BackToPrevState();
					IL_0116:
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_buttonAnimation?.PlayResetAnimation();
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ButtonState buttonState = buttonStates[(nint)num];
					ButtonState.ViewState currentState = buttonState._currentState;
					if (!buttonState.IsPressedState)
					{
						if (buttonState.IsDisabledState)
						{
							goto IL_0116;
						}
						bool ignoreTapStateEffect = buttonState._ignoreTapStateEffect;
						buttonState._prevState = currentState;
						buttonState._currentState = ButtonState.ViewState.Pressed;
						if (!ignoreTapStateEffect)
						{
							buttonState.OnChangePressedState();
						}
					}
					buttonState.BackToPrevState();
					IL_0116:
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_buttonAnimation?.PlayResetAnimation();
			_buttonInput.OnPointerClick(eventData);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			_buttonInput.OnPointerExit(eventData);
		}

		public void OnPointerMove(PointerEventData eventData)
		{
			_buttonInput.OnPointerMove(eventData);
		}

		public void LongTapping()
		{
			Event.LongTapping();
		}

		public void LongTapped()
		{
			if (_buttonSound != null)
			{
				_buttonSound.PlayLongTappingSound();
			}
			SoftResetAnimation();
			Event.LongTapped();
		}

		public void Tapping()
		{
			Event.Tapping();
		}

		public void Tapped()
		{
			if (_buttonSound != null)
			{
				_buttonSound.PlayTappedSound();
			}
			Event.Tapped();
		}

		public void OnRepeatTapCanceled()
		{
			SoftResetAnimation();
		}

		public void OwnedEventData(bool owned)
		{
			Event.OwnedEventData(owned);
		}

		public void Lock()
		{
			Init();
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					buttonStates[(nint)num].ChangeDisabledState();
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				_buttonInput.Lock();
			}
			else
			{
				_buttonInput.Lock();
			}
		}

		public void Unlock()
		{
			Init();
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ButtonState buttonState = buttonStates[(nint)num];
					if (buttonState.IsDisabledState)
					{
						buttonState.BackToPrevState();
					}
					if (num2 + 1 >= buttonStates.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				_buttonInput.Unlock();
			}
			else
			{
				_buttonInput.Unlock();
			}
		}

		public void ChangeHighlightState()
		{
			Init();
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				buttonStates[(nint)num].ChangeHighlightState();
				if (num2 + 1 >= buttonStates.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public bool IsDisabledState()
		{
			ButtonState[] buttonStates = _buttonStates;
			if (buttonStates.Length != 0)
			{
				return buttonStates[0].IsDisabledState;
			}
			return false;
		}
	}
}
