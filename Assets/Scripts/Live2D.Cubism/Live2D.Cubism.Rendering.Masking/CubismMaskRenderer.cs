using Live2D.Cubism.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	internal sealed class CubismMaskRenderer
	{
		private MaterialPropertyBlock MaskProperties { get; set; }

		private CubismRenderer MainRenderer { get; set; }

		private Material MaskMaterial { get; set; }

		private Material MaskCullingMaterial { get; set; }

		private bool IsCulling { get; set; }

		internal Bounds MeshBounds => MainRenderer.Mesh.bounds;

		public CubismMaskRenderer()
		{
			MaskProperties = new MaterialPropertyBlock();
			MaskMaterial = CubismBuiltinMaterials.Mask;
			MaskCullingMaterial = CubismBuiltinMaterials.MaskCulling;
		}

		internal CubismMaskRenderer SetMainRenderer(CubismRenderer value)
		{
			MainRenderer = value;
			IsCulling = !MainRenderer.gameObject.GetComponent<CubismDrawable>().IsDoubleSided;
			return this;
		}

		internal CubismMaskRenderer SetMaskTile(CubismMaskTile value)
		{
			MaskProperties.SetVector(CubismShaderVariables.MaskTile, new Vector4
			{
				x = value.Channel,
				y = value.Column,
				z = value.Row,
				w = value.Size
			});
			return this;
		}

		internal CubismMaskRenderer SetMaskTransform(CubismMaskTransform value)
		{
			MaterialPropertyBlock materialPropertyBlock = MaskProperties;
			int maskTransform = CubismShaderVariables.MaskTransform;
			int uniqueId = CubismMaskTransform.UniqueId;
			materialPropertyBlock.SetVector(maskTransform, new Vector4
			{
				x = value.Offset.x,
				y = value.Offset.y,
				z = value.Scale,
				w = uniqueId
			});
			return this;
		}

		internal void AddToCommandBuffer(CommandBuffer buffer)
		{
			CubismRenderer cubismRenderer = MainRenderer;
			Texture2D mainTexture = cubismRenderer.MainTexture;
			Mesh mesh = cubismRenderer.Mesh;
			MaskProperties.SetTexture(CubismShaderVariables.MainTexture, mainTexture);
			buffer.DrawMesh(material: IsCulling ? MaskCullingMaterial : MaskMaterial, mesh: mesh, matrix: Matrix4x4.identity, submeshIndex: 0, shaderPass: 0, properties: MaskProperties);
		}
	}
}
