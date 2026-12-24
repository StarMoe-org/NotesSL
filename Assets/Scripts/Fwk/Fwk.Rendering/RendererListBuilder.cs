using System;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Fwk.Rendering
{
	public static class RendererListBuilder
	{
		public static RendererListHandle Create(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, List<ShaderTagId> shaderTagIds, FilteringSettings filteringSettings, SortingCriteria sortingCriteria)
		{
			DrawingSettings drawSettings = RenderingUtils.CreateDrawingSettings(shaderTagIds, renderingData, cameraData, lightData, sortingCriteria);
			CullingResults cullResults = renderingData.cullResults;
			RendererListParams rendererListParams = default;
			rendererListParams = new RendererListParams(cullResults, drawSettings, filteringSettings);
			if (renderGraph == null)
			{
				throw new NullReferenceException();
			}
			return renderGraph.CreateRendererList(in rendererListParams);
		}
	}
}
