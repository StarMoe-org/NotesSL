using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

namespace Fwk.UI
{
	public static class InputFieldHelper
	{
		private static readonly HashSet<Object> s_selectedFields = new HashSet<Object>();

		private static int s_lastDeselectFrame = -1;

		private static bool s_resetPending;

		private static readonly Dictionary<int, double> s_revivableTouches = new Dictionary<int, double>();

		private static int s_revivableFrame = -1;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			s_selectedFields.Clear();
			Dictionary<int, double> dictionary = s_revivableTouches;
			s_lastDeselectFrame = -1;
			s_resetPending = false;
			dictionary.Clear();
			s_revivableFrame = -1;
		}

		public static bool IsTouchRevival(int touchId)
		{
			if (touchId != 0)
			{
				if ((uint)s_revivableFrame >> 31 << 31 != 0)
				{
					return false;
				}
				if (Time.frameCount - s_revivableFrame > 20)
				{
					return false;
				}
				if (!s_revivableTouches.TryGetValue(touchId, out var value))
				{
					return false;
				}
				if (!TryGetTouchStartTime(touchId, out var startTime))
				{
					return false;
				}
				return startTime == value;
			}
			return false;
		}

		private static bool TryGetTouchStartTime(int touchId, out double startTime)
		{
			startTime = 0.0;
			ReadOnlyArray<TouchControl>.Enumerator enumerator = default;
			Touchscreen current = Touchscreen.current;
			bool flag;
			if (current != null)
			{
				using ReadOnlyArray<TouchControl>.Enumerator enumerator2 = current.touches.GetEnumerator();
				while (true)
				{
					flag = enumerator2.MoveNext();
					if (!flag)
					{
						break;
					}
					TouchControl current2 = enumerator2.Current;
					if (current2.touchId.ReadValue() != touchId)
					{
						continue;
					}
					startTime = current2.startTime.ReadValue();
					break;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public static void NotifyTouchRevivalConsumed(int touchId)
		{
			s_revivableTouches.Remove(touchId);
		}

		public static bool IsInputFieldSelected()
		{
			int num = s_selectedFields.RemoveWhere((Object f) => f == null);
			if (s_selectedFields.Count <= 0)
			{
				if (s_lastDeselectFrame == Time.frameCount)
				{
					return true;
				}
				EventSystem current = EventSystem.current;
				if (current != null)
				{
					GameObject currentSelectedGameObject = current.currentSelectedGameObject;
					if (!(currentSelectedGameObject != null))
					{
						return false;
					}
					if (!(currentSelectedGameObject.GetComponent<TMP_InputField>() != null))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public static bool IsInputFieldSelectedOrKeyboardClosing()
		{
			if (!IsInputFieldSelected())
			{
				if (TouchScreenKeyboard.visible)
				{
					return true;
				}
				if ((uint)s_lastDeselectFrame >> 31 << 31 == 0)
				{
					if (Time.frameCount - s_lastDeselectFrame >= 4)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}
}
