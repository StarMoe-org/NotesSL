using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIButton))]
	public abstract class ButtonState : MonoBehaviour
	{
		public enum ViewState
		{
			Normal = 0,
			Highlight = 1,
			Pressed = 2,
			Selected = 3,
			Disabled = 4,
			Init = -1
		}

		[Header("ボタンタップ時にタップステートの効果を無視する")]
		[SerializeField]
		internal bool _ignoreTapStateEffect = true;

		internal ViewState _prevState = ViewState.Init;

		internal ViewState _currentState = ViewState.Init;

		private bool _isInitialized;

		public bool IsPressedState => _currentState == ViewState.Pressed;

		public bool IsDisabledState => _currentState == ViewState.Disabled;

		public void SoftReset()
		{
			if (_isInitialized)
			{
				OnSoftReset();
			}
		}

		public void Init(ViewState initialState)
		{
			if (!_isInitialized)
			{
				ChangeInitialState(initialState);
				OnInit();
				_isInitialized = true;
			}
		}

		public void ChangeInitialState(ViewState initialState)
		{
			_prevState = initialState;
			switch (initialState)
			{
			case ViewState.Disabled:
			{
				ViewState currentState4 = _currentState;
				if (currentState4 != ViewState.Disabled)
				{
					_prevState = currentState4;
					_currentState = ViewState.Disabled;
					OnChangeDisabledState();
				}
				break;
			}
			case ViewState.Selected:
			{
				ViewState currentState2 = _currentState;
				if (currentState2 != ViewState.Selected)
				{
					_prevState = currentState2;
					_currentState = ViewState.Selected;
					OnChangeSelectedState();
				}
				break;
			}
			case ViewState.Pressed:
			{
				ViewState currentState5 = _currentState;
				if (currentState5 != ViewState.Pressed)
				{
					bool ignoreTapStateEffect = _ignoreTapStateEffect;
					_prevState = currentState5;
					_currentState = ViewState.Pressed;
					if (!ignoreTapStateEffect)
					{
						OnChangePressedState();
					}
				}
				break;
			}
			case ViewState.Highlight:
			{
				ViewState currentState3 = _currentState;
				if (currentState3 != ViewState.Highlight)
				{
					_prevState = currentState3;
					_currentState = ViewState.Highlight;
					OnChangeHighlightState();
				}
				break;
			}
			case ViewState.Normal:
			{
				ViewState currentState = _currentState;
				if (currentState != ViewState.Normal)
				{
					_prevState = currentState;
					_currentState = ViewState.Normal;
					OnChangeNormalState();
				}
				break;
			}
			}
		}

		public void ChangeHighlightState()
		{
			ViewState currentState = _currentState;
			if (currentState != ViewState.Highlight)
			{
				_prevState = currentState;
				_currentState = ViewState.Highlight;
				OnChangeHighlightState();
			}
		}

		public void ChangeDisabledState()
		{
			ViewState currentState = _currentState;
			if (currentState != ViewState.Disabled)
			{
				_prevState = currentState;
				_currentState = ViewState.Disabled;
				OnChangeDisabledState();
			}
		}

		public void BackToPrevState()
		{
			switch (_prevState)
			{
			case ViewState.Disabled:
			{
				ViewState currentState4 = _currentState;
				if (currentState4 != ViewState.Disabled)
				{
					_prevState = currentState4;
					_currentState = ViewState.Disabled;
					OnChangeDisabledState();
				}
				break;
			}
			case ViewState.Selected:
			{
				ViewState currentState2 = _currentState;
				if (currentState2 != ViewState.Selected)
				{
					_prevState = currentState2;
					_currentState = ViewState.Selected;
					OnChangeSelectedState();
				}
				break;
			}
			case ViewState.Pressed:
			{
				ViewState currentState5 = _currentState;
				if (currentState5 != ViewState.Pressed)
				{
					bool ignoreTapStateEffect = _ignoreTapStateEffect;
					_prevState = currentState5;
					_currentState = ViewState.Pressed;
					if (!ignoreTapStateEffect)
					{
						OnChangePressedState();
					}
				}
				break;
			}
			case ViewState.Highlight:
			{
				ViewState currentState3 = _currentState;
				if (currentState3 != ViewState.Highlight)
				{
					_prevState = currentState3;
					_currentState = ViewState.Highlight;
					OnChangeHighlightState();
				}
				break;
			}
			case ViewState.Normal:
			{
				ViewState currentState = _currentState;
				if (currentState != ViewState.Normal)
				{
					_prevState = currentState;
					_currentState = ViewState.Normal;
					OnChangeNormalState();
				}
				break;
			}
			}
		}

		protected abstract void OnSoftReset();

		protected abstract void OnInit();

		protected abstract void OnChangeNormalState();

		protected abstract void OnChangeHighlightState();

		public abstract void OnChangePressedState();

		protected abstract void OnChangeSelectedState();

		protected abstract void OnChangeDisabledState();
	}
}
