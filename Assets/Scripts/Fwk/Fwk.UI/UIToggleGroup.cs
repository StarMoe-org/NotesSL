using System;
using System.Collections.Generic;
using UnityEngine;
using ZLinq;

namespace Fwk.UI
{
	public class UIToggleGroup : UIPart
	{
		[SerializeField]
		private bool _enableAllOff;

		[SerializeField]
		private bool _multiSelect;

		[SerializeField]
		private UIToggleBase _initialOnToggle;

		[SerializeField]
		private List<UIToggleBase> _toggles;

		private Action<int> _onTappedFunction;

		private Action<int, bool> _onToggleFunction;

		public void Start()
		{
			Setup();
		}

		private void Setup()
		{
			List<UIToggleBase> toggles = _toggles;
			for (int num = 0; num < toggles.Count; num++)
			{
				UIToggleBase uIToggleBase = _toggles[num];
				int i1 = num;
				uIToggleBase.RegisterOnTapped(() =>
				{
					_onTappedFunction?.Invoke(i1);
				});
				uIToggleBase.RegisterOnToggleChangedByTap((bool isOn) =>
				{
					OnToggle(i1, isOn);
				});
				int num2 = ((_enableAllOff || _multiSelect) ? 1 : 0);
				UIToggleBase initialOnToggle = _initialOnToggle;
				uIToggleBase.SetEnableTapOff(num2 != 0);
				if (initialOnToggle != null && _initialOnToggle == uIToggleBase)
				{
					_initialOnToggle.SetToggle(isOn: true);
				}
				toggles = _toggles;
			}
		}

		public void SetToggle(int index, bool isOn)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				List<UIToggleBase> toggles = _toggles;
				if (toggles.Count > index)
				{
					toggles[index].SetToggle(isOn);
					return;
				}
			}
			Debug.LogError($"[UIToggleGroup] SetToggle index out of range: {index} (count={_toggles.Count})");
		}

		public void RegisterToggleFunction(Action<int, bool> callback)
		{
			_onToggleFunction = callback;
		}

		public void UnregisterToggleFunction()
		{
			_onToggleFunction = null;
		}

		private void OnToggle(int index, bool isOn)
		{
			_onToggleFunction?.Invoke(index, isOn);
			if (isOn)
			{
				NotifyToggleOn(_toggles[index]);
			}
			if (!_multiSelect || _enableAllOff)
			{
				return;
			}
			foreach (UIToggleBase toggle in _toggles)
			{
				toggle.SetEnableTapOff(_toggles.AsValueEnumerable().Count((UIToggleBase toggle) => toggle.IsOn) > 1);
			}
		}

		private void NotifyToggleOn(UIToggleBase toggle)
		{
			foreach (UIToggleBase toggle2 in _toggles)
			{
				if (!(toggle2 == toggle) && !_multiSelect)
				{
					toggle2.SetToggle(isOn: false);
				}
			}
		}
	}
}
