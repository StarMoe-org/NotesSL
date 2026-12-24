using System;
using Cpp2CS;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Fwk.Rendering
{
	public static class DualKawaseBlurChain
	{
		internal sealed class LevelBlitPassData
		{
			public Material material;

			public TextureHandle source;

			public float offset;

			public int pass;
		}

		internal sealed class CompositePassData
		{
			public Material material;

			public TextureHandle original;

			public TextureHandle blur;

			public float blurBlendRate;
		}

		private static readonly int s_offsetId = Shader.PropertyToID("_Offset");

		private static readonly int s_blurBlendRateId = Shader.PropertyToID("_BlurBlendRate");

		private static readonly int s_sourceTexId = Shader.PropertyToID("_SourceTex");

		private static RTHandle s_warmupRt1;

		private static RTHandle s_warmupRt2;

		public static void Record(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, RenderTextureDescriptor descriptor, Material material, TextureHandle[] downTextures, int iterations, float offset, float blendRate, int downsample, ProfilingSampler sampler, string namePrefix, int globalTextureId = 0)
		{
			TextureHandle textureHandle;
			if (iterations < 1)
			{
				textureHandle = source;
			}
			else
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					string name = $"{namePrefix}Down{num}";
					RenderTextureDescriptor desc = descriptor;
					desc.width = (((((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)0) ? ((int)(((sbyte)(-(byte)(num2 & 0x1FL)) > (sbyte)(-32)) ? ((uint)(((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) >> -(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)32) ? ((((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) << (int)(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)0) ? ((int)(((sbyte)(-(byte)(num2 & 0x1FL)) > (sbyte)(-32)) ? ((uint)(((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) >> -(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)32) ? ((((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.width >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.width << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) << (int)(sbyte)(-(byte)(num2 & 0x1FL))) : 0)));
					desc.height = (((((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)0) ? ((int)(((sbyte)(-(byte)(num2 & 0x1FL)) > (sbyte)(-32)) ? ((uint)(((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) >> -(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)32) ? ((((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) << (int)(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)0) ? ((int)(((sbyte)(-(byte)(num2 & 0x1FL)) > (sbyte)(-32)) ? ((uint)(((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) >> -(sbyte)(-(byte)(num2 & 0x1FL))) : 0)) : (((sbyte)(-(byte)(num2 & 0x1FL)) < (sbyte)32) ? ((((((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0)) <= 1) ? 1 : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)0) ? (descriptor.height >> (((sbyte)(-(byte)(downsample & 0x1F)) <= (sbyte)(-32)) ? 31 : (-(sbyte)(-(byte)(downsample & 0x1F))))) : (((sbyte)(-(byte)(downsample & 0x1F)) < (sbyte)32) ? (descriptor.height << (int)(sbyte)(-(byte)(downsample & 0x1F))) : 0))) << (int)(sbyte)(-(byte)(num2 & 0x1FL))) : 0)));
					TextureHandle textureHandle2 = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, name, clear: false, FilterMode.Bilinear);
					if ((uint)num2 >= (uint)downTextures.Length)
					{
						throw new IndexOutOfRangeException();
					}
					downTextures[(nint)num2] = textureHandle2;
					if ((uint)iterations == num2 + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
				textureHandle = source;
				for (int i = 0; i < iterations; i++)
				{
					AddLevelBlitPass(renderGraph, material, textureHandle, downTextures[i], 0, offset, sampler, $"{namePrefix} Down{i}");
					textureHandle = downTextures[i];
				}
			}
			for (int j = iterations - 2; j >= 0; j--)
			{
				AddLevelBlitPass(renderGraph, material, textureHandle, downTextures[j], 1, offset, sampler, $"{namePrefix} Up{j}");
				textureHandle = downTextures[j];
			}
			if (!(blendRate >= 1f))
			{
				AddCompositePass(renderGraph, material, source, textureHandle, destination, blendRate, sampler, namePrefix + " Composite", globalTextureId);
			}
			else
			{
				RasterCopyPass.Add(renderGraph, textureHandle, destination, sampler, namePrefix + " Copy", bilinear: true, globalTextureId);
			}
		}

		public static void WarmupImmediate(RenderTextureDescriptor descriptor, Material material)
		{
			if (!(material == null))
			{
				RenderTextureDescriptor renderTextureDescriptor = TransientTextureDescriptor.Make(descriptor);
				RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.width = 4;
				renderTextureDescriptor2.height = 4;
				bool flag = RenderingUtils.ReAllocateHandleIfNeeded(ref s_warmupRt1, (RenderTextureDescriptor)renderTextureDescriptor2, FilterMode.Bilinear, TextureWrapMode.Clamp, 1, 0f, "DualKawaseWarmup1");
				RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor;
				renderTextureDescriptor3.width = 4;
				renderTextureDescriptor3.height = 4;
				bool flag2 = RenderingUtils.ReAllocateHandleIfNeeded(ref s_warmupRt2, (RenderTextureDescriptor)renderTextureDescriptor3, FilterMode.Bilinear, TextureWrapMode.Clamp, 1, 0f, "DualKawaseWarmup2");
				CommandBuffer commandBuffer = CommandBufferPool.Get("DualKawaseWarmup");
				material.SetFloat(s_offsetId, 0f);
				material.SetFloat(s_blurBlendRateId, 0f);
				material.SetTexture(s_sourceTexId, s_warmupRt1);
				Blitter.BlitCameraTexture(commandBuffer, s_warmupRt1, s_warmupRt2, material, 0);
				Blitter.BlitCameraTexture(commandBuffer, s_warmupRt2, s_warmupRt1, material, 1);
				Blitter.BlitCameraTexture(commandBuffer, s_warmupRt1, s_warmupRt2, material, 2);
				Graphics.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}

		private static void AddLevelBlitPass(RenderGraph renderGraph, Material material, TextureHandle source, TextureHandle destination, int pass, float offset, ProfilingSampler sampler, string passName, bool allowPassCulling = true)
		{
			LevelBlitPassData passData;
			using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<LevelBlitPassData>(passName, out passData, sampler, "./Packages/com.fromtokyo.ft-framework/Runtime/Rendering/DualKawaseBlurChain.cs", 0);
			passData.material = material;
			passData.offset = offset;
			passData.pass = pass;
			passData.source = source;
			rasterRenderGraphBuilder.UseTexture((TextureHandle)source);
			rasterRenderGraphBuilder.SetRenderAttachment(destination, 0, AccessFlags.WriteAll);
			if (!allowPassCulling)
			{
				rasterRenderGraphBuilder.AllowPassCulling(value: false);
			}
			rasterRenderGraphBuilder.SetRenderFunc((LevelBlitPassData data, RasterGraphContext context) =>
			{
				data.material.SetFloat(s_offsetId, data.offset);
				RasterMaterialBlit.Blit(context, data.source, data.material, data.pass);
			});
		}

		private static void AddCompositePass(RenderGraph renderGraph, Material material, TextureHandle original, TextureHandle blur, TextureHandle destination, float blendRate, ProfilingSampler sampler, string passName, int globalTextureId, bool allowPassCulling = true)
		{
			CompositePassData passData;
			using IRasterRenderGraphBuilder rasterRenderGraphBuilder = renderGraph.AddRasterRenderPass<CompositePassData>(passName, out passData, sampler, "./Packages/com.fromtokyo.ft-framework/Runtime/Rendering/DualKawaseBlurChain.cs", 0);
			passData.material = material;
			passData.blurBlendRate = blendRate;
			passData.original = original;
			passData.blur = blur;
			rasterRenderGraphBuilder.UseTexture((TextureHandle)original);
			rasterRenderGraphBuilder.UseTexture((TextureHandle)blur);
			rasterRenderGraphBuilder.SetRenderAttachment(destination, 0, AccessFlags.WriteAll);
			if (globalTextureId != 0)
			{
				rasterRenderGraphBuilder.SetGlobalTextureAfterPass((TextureHandle)destination, globalTextureId);
			}
			if (!allowPassCulling)
			{
				rasterRenderGraphBuilder.AllowPassCulling(value: false);
			}
			rasterRenderGraphBuilder.SetRenderFunc((CompositePassData data, RasterGraphContext context) =>
			{
				RTHandle rTHandle = data.blur;
				data.material.SetFloat(s_blurBlendRateId, data.blurBlendRate);
				data.material.SetTexture(s_sourceTexId, rTHandle);
				RasterMaterialBlit.Blit(context, data.original, data.material, 2);
			});
		}
	}
}
