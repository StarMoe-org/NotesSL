using UnityEngine;

namespace Live2D.Cubism.Core
{
	public static class ComponentExtensionMethods
	{
		public static CubismModel FindCubismModel(this Component self, bool includeParents = false)
		{
			CubismModel cubismModel;
			if (self == null)
			{
				cubismModel = null;
			}
			else
			{
				CubismModel component = self.GetComponent<CubismModel>();
				bool flag = component != null;
				if (flag)
				{
					return (!flag) ? null : component;
				}
				if (!includeParents)
				{
					return (!flag) ? null : component;
				}
				Transform transform = self.transform;
				do
				{
					transform = transform.parent;
					if (transform != null)
					{
						cubismModel = transform.GetComponent<CubismModel>();
						continue;
					}
					cubismModel = null;
					break;
				}
				while (!cubismModel);
			}
			return cubismModel;
		}
	}
}
