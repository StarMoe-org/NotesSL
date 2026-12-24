using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Fwk.Utility
{
	public static class DelegateSubscriptionUtility
	{
		private static readonly ConditionalWeakTable<object, HashSet<MethodInfo>> InstanceFaults = new ConditionalWeakTable<object, HashSet<MethodInfo>>();

		private static readonly HashSet<MethodInfo> StaticFaults = new HashSet<MethodInfo>();

		public static bool IsDeadSubscription(Delegate subscription)
		{
			object target = subscription.Target;
			if (target != null)
			{
				if (!(target is UnityEngine.Object))
				{
					return false;
				}
				return target as UnityEngine.Object == null;
			}
			return false;
		}

		public static void Broadcast<T>(ref T? broadcaster, Action<T> invoke, string label) where T : notnull, Delegate
		{
			T val = broadcaster;
			if (val is null)
			{
				return;
			}
			Delegate[] invocationList = val.GetInvocationList();
			if (invocationList == null || invocationList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				Delegate obj = invocationList[(nint)num];
				T val2;
				if (obj is not null)
				{
					val2 = obj as T;
					if (val2 is null)
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				if (!TryRemoveDeadSubscription(ref broadcaster, val2, label))
				{
					InvokeGuarded(val2, invoke, label);
				}
				if (num + 1L >= invocationList.Length)
				{
					break;
				}
				num++;
			}
		}

		public static bool BroadcastToLatest<T>(ref T? broadcaster, Action<T> invoke, string label) where T : notnull, Delegate
		{
			T val = broadcaster;
			if (val is null)
			{
				return false;
			}
			Delegate[] invocationList = val.GetInvocationList();
			if (invocationList == null)
			{
				return false;
			}
			int num = invocationList.Length;
			while ((uint)(num + -1) >> 31 << 31 == 0)
			{
				Delegate obj = invocationList[num + -1];
				T val2;
				if (obj is not null)
				{
					val2 = obj as T;
					if (val2 is null)
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				if (TryRemoveDeadSubscription(ref broadcaster, val2, label))
				{
					num += -1;
					continue;
				}
				InvokeGuarded(val2, invoke, label);
				return true;
			}
			return false;
		}

		private static bool TryRemoveDeadSubscription<T>(ref T? broadcaster, T callback, string label) where T : notnull, Delegate
		{
			bool flag = IsDeadSubscription(callback);
			if (flag)
			{
				Delegate obj = Delegate.Remove(broadcaster, callback);
				T val;
				if (obj is not null)
				{
					val = obj as T;
					if (val is null)
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					val = null;
				}
				broadcaster = val;
				if (obj is not null && !(obj is T))
				{
					throw new InvalidCastException();
				}
				ClearFaultRecord(callback);
				Debug.LogError(label + ": dead subscription removed: " + Describe(callback));
			}
			return flag;
		}

		private static void InvokeGuarded<T>(T callback, Action<T> invoke, string label) where T : notnull, Delegate
		{
			try
			{
				invoke(callback);
				ClearFaultRecord(callback);
			}
			catch (Exception exception)
			{
				Debug.LogError(label + ": callback failed: " + Describe(callback));
				if (TryRecordFault(callback))
				{
					Debug.LogException(exception);
				}
			}
		}

		private static bool TryRecordFault(Delegate callback)
		{
			object target = callback.Target;
			return ((target == null) ? StaticFaults : InstanceFaults.GetOrCreateValue(target)).Add(callback.Method);
		}

		private static void ClearFaultRecord(Delegate callback)
		{
			object target = callback.Target;
			if (target != null)
			{
				if (InstanceFaults.TryGetValue(target, out HashSet<MethodInfo> value))
				{
					MethodInfo method = callback.Method;
					if (value.Remove(method) && value.Count == 0)
					{
						bool flag = InstanceFaults.Remove(target);
					}
				}
			}
			else
			{
				StaticFaults.Remove(callback.Method);
			}
		}

		private static string Describe(Delegate callback)
		{
			return callback.Method.DeclaringType?.Name + "." + callback.Method.Name;
		}
	}
}
