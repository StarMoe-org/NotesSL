using System;
using System.Collections.Generic;
using UnityEngine;

namespace Live2D.Cubism.Framework
{
	public static class ComponentExtensionMethods
	{
		public static T[] GetComponentsMany<T>(this Component[] self) where T : Component
		{
			if (self != null)
			{
				List<T> list = new List<T>();
				if (self.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						T[] components = self[(nint)num].GetComponents<T>();
						if (components != null && components.Length != 0)
						{
							list.AddRange(components);
						}
						if (num2 + 1 >= self.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
			return null;
		}

		public static T[] AddComponentEach<T>(this Component[] self) where T : Component
		{
			T[] array;
			if (self != null)
			{
				array = new T[self.Length];
				int num = self.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)num)
						{
							throw new IndexOutOfRangeException();
						}
						T val = self[(nint)num3].gameObject.AddComponent<T>();
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num3] = val;
						num = self.Length;
						if (num2 + 1 >= num)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}
	}
}
