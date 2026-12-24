using System.Collections.Generic;
using UnityEngine;

public static class GameObjectExtension
{
	public static T[] GetComponentsInChildrenWithoutSelf<T>(this GameObject self, bool includeInactive = false) where T : notnull, Component
	{
		T[] componentsInChildren = self.GetComponentsInChildren<T>(includeInactive);
		List<T> list = new List<T>();
		if (componentsInChildren.Length >= 1)
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				T item = componentsInChildren[(nint)num];
				if (item.gameObject != self)
				{
					list.Add(item);
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			return list.ToArray();
		}
		return list.ToArray();
	}

	public static void SetActiveFast(this GameObject? self, bool active)
	{
		if (!(self == null) && self.activeSelf != active)
		{
			self.gameObject.SetActive(active);
		}
	}

	public static void SetLayerRecursively(this GameObject obj, string layerName)
	{
		int num = LayerMask.NameToLayer(layerName);
		if (num != -1)
		{
			SetLayerRecursivelyHelper(obj, num);
		}
	}

	public static void SetLayerRecursively(this GameObject obj, int layer)
	{
		if (layer != -1)
		{
			SetLayerRecursivelyHelper(obj, layer);
		}
	}

	private static void SetLayerRecursivelyHelper(GameObject obj, int layer)
	{
		obj.layer = layer;
		foreach (Transform item in obj.transform)
		{
			SetLayerRecursivelyHelper(item.gameObject, layer);
		}
	}
}
