using UnityEngine;

namespace Live2D.Cubism.Framework
{
	internal static class ObjectExtensionMethods
	{
		public static T GetInterface<T>(this Object self) where T : class
		{
			T val = self as T;
			if (val == null)
			{
				GameObject gameObject = ((self is null) ? null : (self as GameObject));
				val = ((gameObject != null) ? gameObject.GetComponent<T>() : null);
				bool flag = self != null;
				if (val != null)
				{
					return val;
				}
				if (!flag)
				{
					return null;
				}
				Debug.LogWarning(self?.ToString() + " doesn't expose requested interface of type \"" + typeof(T)?.ToString() + "\".");
				val = null;
			}
			return val;
		}

		public static Object ToNullUnlessImplementsInterface<T>(this Object self) where T : class
		{
			bool flag = self.ImplementsInterface<T>();
			bool flag2 = self != null;
			if (!flag && flag2)
			{
				Debug.LogWarning(self?.ToString() + " doesn't expose requested interface of type \"" + typeof(T)?.ToString() + "\".");
			}
			return (!flag) ? null : self;
		}

		public static bool ImplementsInterface<T>(this Object self)
		{
			if ((T)(object)((self is T) ? self : null) != null)
			{
				return true;
			}
			GameObject gameObject = ((self is not null) ? (self as GameObject) : null);
			if (gameObject != null)
			{
				return gameObject.GetComponents<T>().Length != 0;
			}
			return false;
		}
	}
}
