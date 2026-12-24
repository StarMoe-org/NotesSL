using UnityEngine;
using UnityEngine.UI;

namespace Fwk.UI
{
	[RequireComponent(typeof(Graphic))]
	public class GraphicColorSynchronizer : ColorSynchronizer<Graphic>
	{
		public override bool SyncColor()
		{
			bool flag = TryGetValue(out var value);
			if (flag)
			{
				Component.color = value;
			}
			return flag;
		}
	}
}
