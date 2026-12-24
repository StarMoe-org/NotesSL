using Fwk.Generic;
using Fwk.Input;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class UIInputController : MonoBehaviour
	{
		[SerializeField]
		private GameObject _locker;

		public void SoftReset()
		{
			SingletonBase<InputManager>.Instance?.UnregisterLockControlFunction(OnLockControl);
			SingletonBase<InputManager>.Instance?.UnregisterUnlockControlFunction(OnUnlockControl);
		}

		public void Init()
		{
		}

		public void Setup()
		{
			_locker.SetActiveFast(active: false);
			SingletonBase<InputManager>.Instance.RegisterLockControlFunction(OnLockControl);
			SingletonBase<InputManager>.Instance.RegisterUnlockControlFunction(OnUnlockControl);
		}

		private void OnLockControl()
		{
			_locker.SetActiveFast(active: true);
		}

		private void OnUnlockControl()
		{
			_locker.SetActiveFast(active: false);
		}
	}
}
