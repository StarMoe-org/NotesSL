using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace Fwk.Rendering
{
	public static class RasterCopyPass
	{
		internal sealed class PassData
		{
			public TextureHandle source;

			public bool bilinear;
		}

		public static void Add(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, ProfilingSampler sampler, string passName, bool bilinear = true, int globalTextureId = 0, bool allowPassCulling = true)
		{
			PassData passData;
			using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<PassData>(passName, out passData, sampler, "./Packages/com.fromtokyo.ft-framework/Runtime/Rendering/RasterCopyPass.cs", 0);
			passData.bilinear = bilinear;
			passData.source = source;
			rasterRenderGraphBuilder.UseTexture((TextureHandle)source);
			rasterRenderGraphBuilder.SetRenderAttachment(destination, 0, AccessFlags.WriteAll);
			if (globalTextureId != 0)
			{
				rasterRenderGraphBuilder.SetGlobalTextureAfterPass((TextureHandle)destination, globalTextureId);
			}
			if (!allowPassCulling)
			{
				rasterRenderGraphBuilder.AllowPassCulling(value: false);
			}
			rasterRenderGraphBuilder.SetRenderFunc((PassData data, RasterGraphContext context) =>
			{
				RasterMaterialBlit.Blit(context, data.source, data.bilinear);
			});
		}
	}
}
