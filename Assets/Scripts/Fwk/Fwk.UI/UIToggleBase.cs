using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fwk.UI
{
	public abstract class UIToggleBase : UIPart
	{
		[SerializeField]
		private UIButton _button;

		[ShowNonSerializedField]
		private bool _isOn;

		[ShowNonSerializedField]
		private bool _enableTapOff = true;

		private Action _onTapped;

		private Action<bool> _onToggleChangedByTap;

		private Action<bool> _onToggleChangedBySetToggle;

		public bool IsOn => _isOn;

		private void Awake()
		{
			_button?.Event.RegisterTappedFunction(OnTapped);
			SetToggle(_isOn);
		}

		public void SetToggle(bool isOn)
		{
			_isOn = isOn;
			SwitchObjects(isOn);
			_onToggleChangedBySetToggle?.Invoke(_isOn);
		}

		public void SetEnableTapOff(bool enable)
		{
			_enableTapOff = enable;
		}

		public void RegisterOnTapped(Action onTapped)
		{
			_onTapped = onTapped;
		}

		public void RegisterOnToggleChangedByTap(Action<bool> onTap)
		{
			_onToggleChangedByTap = onTap;
		}

		public void UnregisterOnToggleChangedByTap()
		{
			_onToggleChangedByTap = null;
		}

		protected abstract void SwitchObjects(bool isOn);

		private void OnTapped(TapEventData obj)
		{
			_onTapped?.Invoke();
			if (!_button.IsDisabledState())
			{
				bool enableTapOff = _enableTapOff;
				bool isOn = _isOn;
				if (enableTapOff || !isOn)
				{
					_isOn = (byte)(sbyte)((isOn ? 1u : 0u) ^ 1u) != 0;
					SwitchObjects(!isOn);
					_onToggleChangedByTap?.Invoke(_isOn);
				}
			}
		}
	}
}
