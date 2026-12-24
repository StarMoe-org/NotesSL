using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Fwk.UI
{
	public class ButtonInput
	{
		private static class ConcurrentPressLock
		{
			private static readonly HashSet<ButtonInput> s_holders = new HashSet<ButtonInput>();

			[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
			private static void ReloadDomain()
			{
				s_holders.Clear();
			}

			public static bool IsHeldByOther(ButtonInput self)
			{
				int num = s_holders.RemoveWhere((ButtonInput h) => h == null || h._view == null || !h._view.gameObject.activeInHierarchy);
				if (Touch.activeTouches.Count <= 1 && s_holders.Count >= 1)
				{
					s_holders.Clear();
				}
				if (s_holders.Count >= 1)
				{
					return !s_holders.Contains(self);
				}
				return false;
			}

			public static void Acquire(ButtonInput self)
			{
				s_holders.Add(self);
			}

			public static void Release(ButtonInput self)
			{
				s_holders.Remove(self);
			}
		}

		private UIPart _view;

		private IButtonTapHandler _tapHandler;

		private bool _allowLongTap;

		private bool _allowMultipleTap;

		private bool _allowRepeatTap;

		private bool _isInitialized;

		private PointerEventData _beginEventData;

		private PointerEventData _currentEventData;

		private float _longTappingTime;

		private float _denyTime;

		private bool _isTapping;

		private bool _isTapCancelByDistance;

		private bool _isLongTapCancelByBeginDistance;

		private bool _isBeganLongTapping;

		private float _nextRepeatTapTime;

		private bool _isRepeatTapFired;

		private bool _isRepeatTapCancelByDistance;

		private bool _wasInputFieldSelectedOnDown;

		private bool _isTouchRevivalOnDown;

		private bool _isLocking;

		private ButtonInputPropagation _inputPropagation = new ButtonInputPropagation();

		private CancellationTokenSource? _longTapCts;

		private CancellationTokenSource? _repeatTapCts;

		public bool ContinuousInputIntervalDisenabled;

		public bool IgnoreTapWhileInputFieldSelected { get; set; }

		public float LongTapProgress
		{
			get
			{
				if (IsLocking())
				{
					return 0f;
				}
				if (!_allowLongTap)
				{
					return 0f;
				}
				if (!_isTapping)
				{
					return 0f;
				}
				if (_isTapCancelByDistance)
				{
					return 0f;
				}
				if (_isLongTapCancelByBeginDistance)
				{
					return 0f;
				}
				if (_isTouchRevivalOnDown)
				{
					return 0f;
				}
				float num = (_longTappingTime - Time.realtimeSinceStartup) / -0.4f + 1f;
				return (num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f);
			}
		}

		public void Kill()
		{
			ConcurrentPressLock.Release(this);
			CancellationTokenSource longTapCts = _longTapCts;
			if (longTapCts != null)
			{
				longTapCts.Cancel();
				_longTapCts?.Dispose();
			}
			_longTapCts = null;
			CancellationTokenSource repeatTapCts = _repeatTapCts;
			if (repeatTapCts != null)
			{
				repeatTapCts.Cancel();
				_repeatTapCts?.Dispose();
			}
			_repeatTapCts = null;
			_inputPropagation.SetParentScrollRect(null);
			_inputPropagation = null;
			_tapHandler = null;
			_view = null;
		}

		public void SoftReset()
		{
			_beginEventData = null;
			_currentEventData = null;
			_longTappingTime = 0f;
			_denyTime = 0f;
			_isTapping = false;
			_isTapCancelByDistance = false;
			_isLongTapCancelByBeginDistance = false;
			_isBeganLongTapping = false;
			_nextRepeatTapTime = 0f;
			_isRepeatTapFired = false;
			_isRepeatTapCancelByDistance = false;
			_wasInputFieldSelectedOnDown = false;
			_isTouchRevivalOnDown = false;
			ConcurrentPressLock.Release(this);
			_inputPropagation.SoftReset();
		}

		public void Init(UIPart view, IButtonTapHandler tapHandler, bool allowLongTap, bool allowMultipleTap)
		{
			if (!_isInitialized)
			{
				_inputPropagation.Init(view);
				_tapHandler = tapHandler;
				_view = view;
				_allowMultipleTap = allowMultipleTap;
				_isInitialized = true;
				SetLongTapEnable(allowLongTap);
			}
		}

		public void SetLongTapEnable(bool allowLongTap)
		{
			if (_allowRepeatTap && allowLongTap)
			{
				Debug.LogError(_view?.name + ": 長押しと連続タップは同時に有効化できません");
			}
			_allowLongTap = allowLongTap;
			if (allowLongTap)
			{
				ObserveLongTappingAsync().Forget();
				return;
			}
			CancellationTokenSource longTapCts = _longTapCts;
			if (longTapCts != null)
			{
				longTapCts.Cancel();
				CancellationTokenSource longTapCts2 = _longTapCts;
				if (longTapCts2 == null)
				{
					_longTapCts = null;
					return;
				}
				longTapCts2.Dispose();
			}
			_longTapCts = null;
		}

		private async UniTask ObserveLongTappingAsync()
		{
			CancellationTokenSource longTapCts = _longTapCts;
			if (longTapCts != null)
			{
				longTapCts.Cancel();
				_longTapCts?.Dispose();
			}
			_longTapCts = new CancellationTokenSource();
			try
			{
				while (true)
				{
					CancellationTokenSource longTapCts2 = _longTapCts;
					if (longTapCts2 == null || longTapCts2.IsCancellationRequested)
					{
						break;
					}
					if (IsLongTapActivate())
					{
						OnLongTapped();
					}
					if (IsLongTapping() && !_isBeganLongTapping)
					{
						OnLongTapping();
					}
					await UniTask.Yield(PlayerLoopTiming.Update, _longTapCts.Token);
				}
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		public void SetRepeatTapEnable(bool allowRepeatTap)
		{
			if (allowRepeatTap)
			{
				if (_allowLongTap)
				{
					Debug.LogError(_view?.name + ": 長押しと連続タップは同時に有効化できません");
				}
				_allowRepeatTap = allowRepeatTap;
				ObserveRepeatTappingAsync().Forget();
				return;
			}
			CancellationTokenSource repeatTapCts = _repeatTapCts;
			_allowRepeatTap = allowRepeatTap;
			if (repeatTapCts != null)
			{
				repeatTapCts.Cancel();
				CancellationTokenSource repeatTapCts2 = _repeatTapCts;
				if (repeatTapCts2 == null)
				{
					_repeatTapCts = null;
					return;
				}
				repeatTapCts2.Dispose();
			}
			_repeatTapCts = null;
		}

		private async UniTask ObserveRepeatTappingAsync()
		{
			CancellationTokenSource repeatTapCts = _repeatTapCts;
			if (repeatTapCts != null)
			{
				repeatTapCts.Cancel();
				_repeatTapCts?.Dispose();
			}
			_repeatTapCts = new CancellationTokenSource();
			CancellationToken token = _repeatTapCts.Token;
			bool isRepeatTapping = false;
			try
			{
				while (true)
				{
					CancellationTokenSource repeatTapCts2 = _repeatTapCts;
					if (repeatTapCts2 == null || repeatTapCts2.IsCancellationRequested)
					{
						break;
					}
					bool flag = IsRepeatTapping();
					if (isRepeatTapping && !flag && _isTapping && !_isRepeatTapCancelByDistance)
					{
						SoftReset();
						_tapHandler.OnRepeatTapCanceled();
					}
					else if (flag && _nextRepeatTapTime <= Time.realtimeSinceStartup)
					{
						OnRepeatTapped();
					}
					CancellationToken cancellationToken = token;
					isRepeatTapping = flag;
					await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
				}
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			_isTouchRevivalOnDown = false;
			_isRepeatTapFired = false;
			_isRepeatTapCancelByDistance = false;
			if (!IsLocking())
			{
				_inputPropagation.OnPointerDown(eventData);
				if ((ContinuousInputIntervalDisenabled || !(_denyTime > Time.realtimeSinceStartup)) && (_allowMultipleTap || !ConcurrentPressLock.IsHeldByOther(this)))
				{
					_beginEventData = eventData;
					_currentEventData = eventData;
					_tapHandler.OwnedEventData(owned: true);
					bool flag = IgnoreTapWhileInputFieldSelected;
					_isTapping = true;
					_isBeganLongTapping = false;
					_wasInputFieldSelectedOnDown = ((!flag) ? InputFieldHelper.IsInputFieldSelected() : InputFieldHelper.IsInputFieldSelectedOrKeyboardClosing());
					UpdateTouchRevivalOnDown(eventData);
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					_isTapCancelByDistance = false;
					_isLongTapCancelByBeginDistance = false;
					_longTappingTime = realtimeSinceStartup + 0.4f;
					float realtimeSinceStartup2 = Time.realtimeSinceStartup;
					_isRepeatTapFired = false;
					_isRepeatTapCancelByDistance = false;
					_nextRepeatTapTime = realtimeSinceStartup2 + 0.4f;
					ConcurrentPressLock.Acquire(this);
					OnTapping();
				}
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (!IsLocking() && !InputFieldHelper.IsInputFieldSelected() && (!IgnoreTapWhileInputFieldSelected || !_wasInputFieldSelectedOnDown) && !_isTouchRevivalOnDown)
			{
				if (_beginEventData == null)
				{
					return;
				}
				PointerEventData currentEventData = _currentEventData;
				if (currentEventData == null || currentEventData.pointerId != eventData.pointerId)
				{
					return;
				}
				if (!_isTapCancelByDistance)
				{
					_isTapCancelByDistance = Vector2.Distance(currentEventData.pressPosition, eventData.position) >= 20f;
				}
				if (!_isLongTapCancelByBeginDistance)
				{
					PointerEventData beginEventData = _beginEventData;
					if (beginEventData != null)
					{
						_isLongTapCancelByBeginDistance = Vector2.Distance(beginEventData.pressPosition, eventData.position) / Screen.dpi * 2.54f >= 0.15f;
					}
				}
				bool isTapped = eventData.pointerCurrentRaycast.gameObject != null && eventData.pointerCurrentRaycast.gameObject.activeInHierarchy && !_isTapCancelByDistance;
				if (!IsLongTapping() && !_isRepeatTapFired)
				{
					OnTapped(isTapped);
				}
				if (_inputPropagation == null)
				{
					throw new NullReferenceException();
				}
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				_longTappingTime = 0f;
				_beginEventData = null;
				_denyTime = realtimeSinceStartup + 0.1f;
				_currentEventData = null;
				_tapHandler.OwnedEventData(owned: false);
			}
			else
			{
				_longTappingTime = 0f;
				_beginEventData = null;
				_currentEventData = null;
				_tapHandler.OwnedEventData(owned: false);
			}
			_isTapping = false;
			_isTapCancelByDistance = false;
			_isLongTapCancelByBeginDistance = false;
			_isBeganLongTapping = false;
			_isRepeatTapFired = false;
			_isRepeatTapCancelByDistance = false;
			_wasInputFieldSelectedOnDown = false;
			_isTouchRevivalOnDown = false;
			ConcurrentPressLock.Release(this);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			PointerEventData currentEventData = _currentEventData;
			if (currentEventData != null && currentEventData.pointerId == eventData.pointerId)
			{
				_longTappingTime = 0f;
				_isTapping = false;
				_isBeganLongTapping = false;
				ConcurrentPressLock.Release(this);
			}
		}

		public void OnPointerMove(PointerEventData eventData)
		{
			if (!_isLongTapCancelByBeginDistance)
			{
				PointerEventData beginEventData = _beginEventData;
				if (beginEventData != null)
				{
					Vector2 pressPosition = beginEventData.pressPosition;
					Vector2 position = eventData.position;
					float dpi = Screen.dpi;
					_isLongTapCancelByBeginDistance = (float)Math.Sqrt((pressPosition.x - position.x) * (pressPosition.x - position.x) + (pressPosition.y - position.y) * (pressPosition.y - position.y)) / dpi * 2.54f >= 0.15f;
				}
			}
			if (_allowRepeatTap && !_isRepeatTapCancelByDistance)
			{
				PointerEventData beginEventData2 = _beginEventData;
				if (beginEventData2 != null)
				{
					Vector2 pressPosition2 = beginEventData2.pressPosition;
					Vector2 position2 = eventData.position;
					_isRepeatTapCancelByDistance = (float)Math.Sqrt((pressPosition2.x - position2.x) * (pressPosition2.x - position2.x) + (pressPosition2.y - position2.y) * (pressPosition2.y - position2.y)) >= 20f;
				}
			}
		}

		private void UpdateTouchRevivalOnDown(PointerEventData eventData)
		{
			if (eventData != null && eventData is ExtendedPointerEventData)
			{
				ExtendedPointerEventData extendedPointerEventData = eventData as ExtendedPointerEventData;
				int touchId = extendedPointerEventData.touchId;
				if (touchId != 0 && (_isTouchRevivalOnDown = InputFieldHelper.IsTouchRevival(touchId)))
				{
					InputFieldHelper.NotifyTouchRevivalConsumed(extendedPointerEventData.touchId);
				}
			}
		}

		public static bool IsTouchRevival(PointerEventData eventData)
		{
			if (eventData != null)
			{
				if (!(eventData is ExtendedPointerEventData))
				{
					return false;
				}
				int touchId = (eventData as ExtendedPointerEventData).touchId;
				if (touchId == 0)
				{
					return false;
				}
				return InputFieldHelper.IsTouchRevival(touchId);
			}
			return false;
		}

		private void OnTapping()
		{
			if (!IsLocking() && !_isTouchRevivalOnDown)
			{
				_tapHandler.Tapping();
			}
		}

		private void OnLongTapping()
		{
			if (!IsLocking())
			{
				IButtonTapHandler tapHandler = _tapHandler;
				_isBeganLongTapping = true;
				tapHandler.LongTapping();
			}
		}

		private void OnLongTapped()
		{
			if (!IsLocking())
			{
				_tapHandler.LongTapped();
			}
		}

		private void OnTapped(bool isTapped)
		{
			if (!IsLocking() && isTapped)
			{
				_tapHandler.Tapped();
			}
		}

		private void OnRepeatTapped()
		{
			if (!IsLocking())
			{
				_isRepeatTapFired = true;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				IButtonTapHandler tapHandler = _tapHandler;
				_nextRepeatTapTime = realtimeSinceStartup + 0.1f;
				tapHandler.Tapped();
			}
		}

		private bool IsLongTapping()
		{
			if (!IsLocking())
			{
				if (!_allowLongTap)
				{
					return false;
				}
				if (_isTapCancelByDistance)
				{
					return false;
				}
				if (_isLongTapCancelByBeginDistance)
				{
					return false;
				}
				if (_isTouchRevivalOnDown)
				{
					return false;
				}
				if (!_isTapping)
				{
					return false;
				}
				return _longTappingTime <= Time.realtimeSinceStartup;
			}
			return false;
		}

		private bool IsLongTapActivate()
		{
			if (!IsLocking() && _allowLongTap && !_isTapCancelByDistance && !_isLongTapCancelByBeginDistance && !_isTouchRevivalOnDown && _isTapping && _longTappingTime <= Time.realtimeSinceStartup)
			{
				SoftReset();
				return true;
			}
			return false;
		}

		private bool IsRepeatTapping()
		{
			if (!(_view == null) && _view.gameObject.activeInHierarchy && !IsLocking() && _allowRepeatTap && !_isTapCancelByDistance && !_isRepeatTapCancelByDistance && !_isTouchRevivalOnDown)
			{
				return _isTapping;
			}
			return false;
		}

		public bool IsLocking()
		{
			if (_isLocking)
			{
				return true;
			}
			if (SingletonBase<InputManager>.ExistsInstance())
			{
				return SingletonBase<InputManager>.Instance.IsLockingControl();
			}
			return false;
		}

		public void Lock()
		{
			_isLocking = true;
		}

		public void Unlock()
		{
			_isLocking = false;
		}
	}
}
