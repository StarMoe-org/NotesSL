using System;
using System.Collections.Generic;
using Fwk.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Fwk.UI.Rendering
{
	public class UIRenderPass : ScriptableRenderPass
	{
		public struct BlurSettings
		{
			public float Weight;

			public int Iterations;

			public float Offset;

			public int Downsample;

			public float BlendRateMax;
		}

		private static class ShaderID
		{
			public static readonly int BlurCaptureTex = Shader.PropertyToID("_BlurCaptureTex");

			public static readonly string BlurCaptureRTName = "BlurCaptureRT";

			public static readonly string BlurResultRTName = "UIBlurResultRT";
		}

		internal sealed class DrawPassData
		{
			public RendererListHandle list;

			public bool clearStencil;
		}

		private readonly ProfilingSampler _uiBlurBelowSampler = new ProfilingSampler("UIBlurBelow");

		private readonly ProfilingSampler _uiDefaultSampler = new ProfilingSampler("Default");

		private readonly ProfilingSampler _uiBlurAboveSampler = new ProfilingSampler("UIBlurAbove");

		private readonly ProfilingSampler _captureAndBlurSampler = new ProfilingSampler("CaptureAndBlur");

		private readonly ProfilingSampler _blurSampler = new ProfilingSampler("Blur");

		private readonly Material _dualKawaseBlurMaterial;

		private readonly TextureHandle[] _downTextures = new TextureHandle[8];

		private FilteringSettings _belowFilteringSettings;

		private FilteringSettings _defaultFilteringSettings;

		private FilteringSettings _aboveFilteringSettings;

		private readonly List<ShaderTagId> _shaderTagIds;

		private bool _isExecBlur;

		private bool _isExecGlassMorphism;

		private BlurSettings _settings;

		public UIRenderPass(Material dualKawaseBlurMaterial, LayerMask layerMask)
		{
			_dualKawaseBlurMaterial = dualKawaseBlurMaterial;
			renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
			RenderQueueRange transparent = RenderQueueRange.transparent;
			RenderQueueRange? renderQueueRange = null;
			renderQueueRange = transparent;
			int layerMask2 = layerMask;
			FilteringSettings filteringSettings = default;
			_belowFilteringSettings = new FilteringSettings(renderQueueRange, layerMask2);
			int layerValueFromName = SortingLayer.GetLayerValueFromName("UIBlurBelow");
			SortingLayerRange sortingLayerRange = default;
			sortingLayerRange = new SortingLayerRange((short)(ushort)(layerValueFromName & 0xFFFF), (short)(ushort)(layerValueFromName & 0xFFFF));
			_belowFilteringSettings.sortingLayerRange = sortingLayerRange;
			RenderQueueRange transparent2 = RenderQueueRange.transparent;
			RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = transparent2;
			int layerMask3 = layerMask;
			FilteringSettings filteringSettings2 = default;
			_defaultFilteringSettings = new FilteringSettings(renderQueueRange2, layerMask3);
			int layerValueFromName2 = SortingLayer.GetLayerValueFromName("Default");
			SortingLayerRange sortingLayerRange2 = default;
			sortingLayerRange2 = new SortingLayerRange((short)(ushort)(layerValueFromName2 & 0xFFFF), (short)(ushort)(layerValueFromName2 & 0xFFFF));
			_defaultFilteringSettings.sortingLayerRange = sortingLayerRange2;
			RenderQueueRange transparent3 = RenderQueueRange.transparent;
			RenderQueueRange? renderQueueRange3 = null;
			renderQueueRange3 = transparent3;
			int layerMask4 = layerMask;
			FilteringSettings filteringSettings3 = default;
			_aboveFilteringSettings = new FilteringSettings(renderQueueRange3, layerMask4);
			int layerValueFromName3 = SortingLayer.GetLayerValueFromName("UIBlurAbove");
			SortingLayerRange sortingLayerRange3 = default;
			sortingLayerRange3 = new SortingLayerRange((short)(ushort)(layerValueFromName3 & 0xFFFF), (short)(ushort)(layerValueFromName3 & 0xFFFF));
			_aboveFilteringSettings.sortingLayerRange = sortingLayerRange3;
			List<ShaderTagId> list = new List<ShaderTagId>();
			ShaderTagId shaderTagId = default;
			list.Add(new ShaderTagId("UniversalForward"));
			ShaderTagId shaderTagId2 = default;
			list.Add(new ShaderTagId("SRPDefaultUnlit"));
			_shaderTagIds = list;
		}

		public void Setup(bool isExecBlur, bool isExecGlassMorphism, in BlurSettings settings)
		{
			_isExecBlur = isExecBlur;
			_isExecGlassMorphism = isExecGlassMorphism;
			requiresIntermediateTexture = isExecBlur | isExecGlassMorphism;
			_settings = settings;
			float weight = settings.Weight;
			int iterations = settings.Iterations;
			float blendRateMax = settings.BlendRateMax;
			float offset = settings.Offset;
			_settings.Iterations = ((((iterations >= 8) ? 8 : iterations) <= 1) ? 1 : ((iterations >= 8) ? 8 : iterations));
			_settings.Weight = ((weight < 0f) ? 0f : ((!(weight > 1f)) ? weight : 1f));
			int downsample = settings.Downsample;
			_settings.Offset = ((!(offset < 0f)) ? offset : 0f);
			_settings.Downsample = downsample & ~((int)((uint)downsample >> 31 << 31) >> 31);
			_settings.BlendRateMax = ((blendRateMax < 0.01f) ? 0.01f : ((!(blendRateMax > 1f)) ? blendRateMax : 1f));
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			UniversalResourceData universalResourceData = frameData.Get<UniversalResourceData>();
			bool isActiveTargetBackBuffer = universalResourceData.isActiveTargetBackBuffer;
			TextureHandle activeColorTexture = universalResourceData.activeColorTexture;
			if (activeColorTexture.IsValid())
			{
				TextureHandle activeDepthTexture = universalResourceData.activeDepthTexture;
				UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
				UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
				UniversalLightData lightData = frameData.Get<UniversalLightData>();
				AddDrawPass(list: RendererListBuilder.Create(renderGraph, renderingData, cameraData, lightData, _shaderTagIds, _belowFilteringSettings, SortingCriteria.CommonTransparent), renderGraph: renderGraph, passName: "UIBlurBelow", sampler: _uiBlurBelowSampler, color: activeColorTexture, depth: activeDepthTexture, extraRead: default);
				AddDrawPass(extraRead: (!(_isExecGlassMorphism & !isActiveTargetBackBuffer)) ? default(TextureHandle) : AddCapturePass(renderGraph, activeColorTexture, cameraData), list: RendererListBuilder.Create(renderGraph, renderingData, cameraData, lightData, _shaderTagIds, _defaultFilteringSettings, SortingCriteria.CommonTransparent), renderGraph: renderGraph, passName: "Default", sampler: _uiDefaultSampler, color: activeColorTexture, depth: activeDepthTexture);
				if (_isExecBlur & !isActiveTargetBackBuffer)
				{
					AddFullScreenBlurPass(renderGraph, activeColorTexture, cameraData);
				}
				AddDrawPass(list: RendererListBuilder.Create(renderGraph, renderingData, cameraData, lightData, _shaderTagIds, _aboveFilteringSettings, SortingCriteria.CommonTransparent), renderGraph: renderGraph, passName: "UIBlurAbove", sampler: _uiBlurAboveSampler, color: activeColorTexture, depth: activeDepthTexture, extraRead: default, clearStencil: true);
			}
		}

		private void AddDrawPass(RenderGraph renderGraph, string passName, ProfilingSampler sampler, TextureHandle color, TextureHandle depth, RendererListHandle list, TextureHandle extraRead, bool clearStencil = false)
		{
			DrawPassData passData;
			using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<DrawPassData>(passName, out passData, sampler, "./Packages/com.fromtokyo.ft-framework/Runtime/UI/Rendering/UIRenderPass.cs", 0);
			passData.list = list;
			bool clearStencil2 = clearStencil && depth.IsValid();
			passData.clearStencil = clearStencil2;
			rasterRenderGraphBuilder.SetRenderAttachment(color, 0);
			if (depth.IsValid())
			{
				rasterRenderGraphBuilder.SetRenderAttachmentDepth(depth, AccessFlags.ReadWrite);
			}
			rasterRenderGraphBuilder.UseRendererList((RendererListHandle)list);
			rasterRenderGraphBuilder.UseAllGlobalTextures(enable: true);
			if (extraRead.IsValid())
			{
				rasterRenderGraphBuilder.UseTexture((TextureHandle)extraRead);
			}
			rasterRenderGraphBuilder.SetRenderFunc((DrawPassData data, RasterGraphContext context) =>
			{
				if (data.clearStencil)
				{
					context.cmd.ClearRenderTarget(RTClearFlags.Stencil, default(Color), 1f, 0u);
				}
				RendererList rendererList = data.list;
				if (context.cmd == null)
				{
					throw new NullReferenceException();
				}
				context.cmd.DrawRendererList(rendererList);
			});
		}

		private TextureHandle AddCapturePass(RenderGraph renderGraph, TextureHandle source, UniversalCameraData cameraData)
		{
			RenderTextureDescriptor renderTextureDescriptor = TransientTextureDescriptor.Make(cameraData);
			int downsample = _settings.Downsample;
			TextureHandle textureHandle = UniversalRenderer.CreateRenderGraphTexture(renderGraph, TransientTextureDescriptor.MakeSized(renderTextureDescriptor, renderTextureDescriptor.width >> downsample, renderTextureDescriptor.height >> downsample), ShaderID.BlurCaptureRTName, clear: false, FilterMode.Bilinear);
			AddBlur(renderGraph, source, textureHandle, renderTextureDescriptor, _captureAndBlurSampler, "UICapture", true);
			return textureHandle;
		}

		private void AddFullScreenBlurPass(RenderGraph renderGraph, TextureHandle activeColor, UniversalCameraData cameraData)
		{
			if (_dualKawaseBlurMaterial == null)
			{
				return;
			}
			float weight = _settings.Weight;
			if (!(weight <= 0f))
			{
				float blendRateMax = _settings.BlendRateMax;
				if (!(((weight / blendRateMax < 0f) ? 0f : ((!(weight / blendRateMax > 1f)) ? (weight / blendRateMax) : 1f)) <= 0f))
				{
					RenderTextureDescriptor renderTextureDescriptor = TransientTextureDescriptor.Make(cameraData);
					TextureHandle textureHandle = UniversalRenderer.CreateRenderGraphTexture(renderGraph, renderTextureDescriptor, ShaderID.BlurResultRTName, clear: false, FilterMode.Bilinear);
					AddBlur(renderGraph, activeColor, textureHandle, renderTextureDescriptor, _blurSampler, "UIBlur", setBlurCaptureGlobal: false);
					RasterCopyPass.Add(renderGraph, textureHandle, activeColor, _blurSampler, "UIBlur WriteBack");
				}
			}
		}

		private void AddBlur(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, RenderTextureDescriptor cameraDescriptor, ProfilingSampler sampler, string passPrefix, bool setBlurCaptureGlobal)
		{
			float weight = _settings.Weight;
			float blendRateMax = _settings.BlendRateMax;
			int globalTextureId = (setBlurCaptureGlobal ? ShaderID.BlurCaptureTex : 0);
			bool flag = _dualKawaseBlurMaterial == null;
			if (!(weight <= 0f) && !flag)
			{
				float num = weight / blendRateMax;
				float num2 = ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
				if (!(num2 <= 0f))
				{
					float offset = _settings.Offset;
					DualKawaseBlurChain.Record(renderGraph, source, destination, cameraDescriptor, _dualKawaseBlurMaterial, _downTextures, _settings.Iterations, weight * offset, num2, _settings.Downsample, sampler, passPrefix, globalTextureId);
					return;
				}
			}
			RasterCopyPass.Add(renderGraph, source, destination, sampler, passPrefix + " Copy", bilinear: true, globalTextureId);
		}
	}
}
