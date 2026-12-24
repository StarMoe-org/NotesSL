using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIGradientImage))]
	public class GradientImageSynchronizer : GradientSynchronizer<UIGradientImage>
	{
		public override bool SyncColor()
		{
			bool flag = TryGetValue(out var value);
			if (flag)
			{
				Component.SetGradient(value);
			}
			return flag;
		}
	}
}
