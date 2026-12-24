using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;

namespace Fwk.Resource
{
	public static class CatalogLocatorUtility
	{
		public static int RemoveAll(string catalogPath)
		{
			List<IResourceLocator> list = new List<IResourceLocator>();
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (IsSame(resourceLocator, catalogPath))
				{
					list.Add(resourceLocator);
				}
			}
			foreach (IResourceLocator item in list)
			{
				Addressables.RemoveResourceLocator(item);
			}
			return list.Count;
		}

		private static bool IsSame(IResourceLocator locator, string catalogPath)
		{
			return locator.LocatorId.Equals(catalogPath, StringComparison.OrdinalIgnoreCase);
		}
	}
}
