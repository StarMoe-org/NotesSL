using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Universal;

namespace Fwk.Rendering
{
	public static class TransientTextureDescriptor
	{
		public static RenderTextureDescriptor Make(UniversalCameraData cameraData)
		{
			return Make(cameraData.cameraTargetDescriptor);
		}

		public static RenderTextureDescriptor Make(RenderTextureDescriptor cameraTargetDescriptor)
		{
			RenderTextureDescriptor source = cameraTargetDescriptor;
			source.depthBufferBits = 0;
			RenderTextureDescriptor source2 = default;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._width_k__BackingField = source.width;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._height_k__BackingField = source.height;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._msaaSamples_k__BackingField = 1;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._volumeDepth_k__BackingField = source.volumeDepth;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._mipCount_k__BackingField = source.mipCount;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._graphicsFormat = source.graphicsFormat;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._stencilFormat_k__BackingField = Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source)._stencilFormat_k__BackingField;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._dimension_k__BackingField = source.dimension;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._shadowSamplingMode_k__BackingField = source.shadowSamplingMode;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._vrUsage_k__BackingField = source.vrUsage;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._flags = Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source)._flags;
			Unsafe.As<RenderTextureDescriptor, UnityEngine_RenderTextureDescriptor>(ref source2)._memoryless_k__BackingField = source.memoryless;
			RenderTextureDescriptor result = source2;
			result.useMipMap = false;
			result.autoGenerateMips = false;
			return result;
		}

		public static RenderTextureDescriptor MakeSized(RenderTextureDescriptor template, int width, int height)
		{
			RenderTextureDescriptor result = template;
			result.width = ((width <= 1) ? 1 : width);
			result.height = ((height <= 1) ? 1 : height);
			return result;
		}
	}
}
