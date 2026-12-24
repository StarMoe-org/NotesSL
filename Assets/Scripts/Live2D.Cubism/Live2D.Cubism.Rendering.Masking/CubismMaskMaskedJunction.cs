using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	internal sealed class CubismMaskMaskedJunction
	{
		private static CubismMaskProperties SharedMaskProperties { get; set; }

		private CubismMaskRenderer[] Masks { get; set; }

		private CubismRenderer[] Maskeds { get; set; }

		private CubismMaskTexture MaskTexture { get; set; }

		private CubismMaskTile MaskTile { get; set; }

		private CubismMaskTransform MaskTransform { get; set; }

		public CubismMaskMaskedJunction()
		{
			if (SharedMaskProperties == null)
			{
				SharedMaskProperties = new CubismMaskProperties();
			}
		}

		public CubismMaskMaskedJunction SetMasks(CubismMaskRenderer[] value)
		{
			Masks = value;
			return this;
		}

		public CubismMaskMaskedJunction SetMaskeds(CubismRenderer[] value)
		{
			Maskeds = value;
			return this;
		}

		public CubismMaskMaskedJunction SetMaskTexture(CubismMaskTexture value)
		{
			MaskTexture = value;
			return this;
		}

		public CubismMaskMaskedJunction SetMaskTile(CubismMaskTile value)
		{
			MaskTile = value;
			return this;
		}

		public void AddToCommandBuffer(CommandBuffer buffer, bool isUsingMultipleBuffer, int renderTextureIndex)
		{
			RecalculateMaskTransform();
			CubismMaskRenderer[] array = Masks;
			for (long num = 0L; num < array.Length; num++)
			{
				if (isUsingMultipleBuffer)
				{
					if (MaskTile.RenderTextureIndex == renderTextureIndex)
					{
						array[(nint)num].SetMaskTile(MaskTile).SetMaskTransform(MaskTransform).AddToCommandBuffer(buffer);
					}
				}
				else
				{
					array[(nint)num].SetMaskTile(MaskTile).SetMaskTransform(MaskTransform).AddToCommandBuffer(buffer);
				}
				array = Masks;
			}
		}

		internal void Update()
		{
			RecalculateMaskTransform();
			CubismMaskRenderer[] array = Masks;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				CubismMaskRenderer cubismMaskRenderer = array[(nint)num2].SetMaskTransform(MaskTransform);
				array = Masks;
				num++;
				num2++;
			}
			CubismMaskProperties cubismMaskProperties = SharedMaskProperties;
			cubismMaskProperties.Texture = MaskTexture;
			cubismMaskProperties.Tile = MaskTile;
			cubismMaskProperties.Transform = MaskTransform;
			CubismRenderer[] array2 = Maskeds;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				array2[(nint)num4].OnMaskPropertiesDidChange(cubismMaskProperties);
				array2 = Maskeds;
				num3++;
				num4++;
			}
		}

		private void RecalculateMaskTransform()
		{
			Bounds bounds = Masks.GetBounds();
			MaskTransform = new CubismMaskTransform
			{
				Offset = 
				{
					x = bounds.center.x,
					y = bounds.center.y
				},
				Scale = 1f / ((!(bounds.extents.x + bounds.extents.x > bounds.extents.y + bounds.extents.y)) ? (bounds.extents.y + bounds.extents.y) : (bounds.extents.x + bounds.extents.x))
			};
		}
	}
}
