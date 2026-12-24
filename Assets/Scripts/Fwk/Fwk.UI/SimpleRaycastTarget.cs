using UnityEngine;
using UnityEngine.UI;

namespace Fwk.UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class SimpleRaycastTarget : Graphic
	{
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
