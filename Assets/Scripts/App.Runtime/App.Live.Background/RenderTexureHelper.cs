using UnityEngine;

namespace App.Live.Background
{
	public static class RenderTexureHelper
	{
		public enum Align
		{
			Center,
			Top,
			Bottom
		}

		private static readonly int _BaseMap_ST = Shader.PropertyToID("_BaseMap_ST");

		public static void SetRenderTextureToMaterial(Material material, float meshAspectRatio, float sourceAspectRatio, Align align)
		{
			float num = meshAspectRatio / sourceAspectRatio;
			float x;
			float y;
			float w;
			if (!(num > 1f))
			{
				x = num;
				y = 1f;
				w = 0f;
			}
			else
			{
				float num2 = 1f / num;
				switch (align)
				{
				case Align.Bottom:
					x = 1f;
					y = num2;
					w = 0f;
					break;
				case Align.Top:
				{
					float num4 = 1f - num2;
					x = 1f;
					y = num2;
					w = num4;
					break;
				}
				default:
				{
					float num3 = 1f - num2;
					x = 1f;
					y = num2;
					w = num3 * 0.5f;
					break;
				}
				}
			}
			material.SetVector(_BaseMap_ST, new Vector4
			{
				x = x,
				y = y,
				w = w
			});
		}
	}
}
