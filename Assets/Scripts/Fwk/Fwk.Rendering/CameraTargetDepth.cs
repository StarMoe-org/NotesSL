using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Fwk.Rendering
{
	public static class CameraTargetDepth
	{
		public static GraphicsFormat Format => SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil);
	}
}
