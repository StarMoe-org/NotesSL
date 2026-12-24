using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace Fwk.Rendering
{
	public static class RasterMaterialBlit
	{
		public static Vector4 SourceScaleBias(RTHandle source)
		{
			float x;
			float y;
			if (source != null)
			{
				if (!source.useScaling)
				{
					x = 1f;
					y = 1f;
				}
				else
				{
					RTHandleProperties rtHandleProperties = source.rtHandleProperties;
					float x2 = rtHandleProperties.rtHandleScale.x;
					y = rtHandleProperties.rtHandleScale.y;
					x = x2;
				}
			}
			else
			{
				x = 1f;
				y = 1f;
			}
			return new Vector4
			{
				x = x,
				y = y
			};
		}

		public static void Blit(RasterGraphContext context, RTHandle source, Material material, int pass)
		{
			Blitter.BlitTexture(context.cmd, source, SourceScaleBias(source), material, pass);
		}

		public static void Blit(RasterGraphContext context, RTHandle source, bool bilinear = true)
		{
			Blitter.BlitTexture(context.cmd, source, SourceScaleBias(source), 0f, bilinear);
		}
	}
}
