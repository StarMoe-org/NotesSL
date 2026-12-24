using UnityEngine;

namespace App.BlurGenerator
{
	public static class RuntimeCompositeBackgroundGenerator
	{
		public struct Layer
		{
			public Texture Texture;

			public Color Tint;

			public Rect NormalizedRect;
		}

		public static RenderTexture CreateCompositeBlurredBackgroundRenderTexture(int width, int height, Color clearColor, Layer[] layersBackToFront, Shader compositeShader, Shader blurShader, int blurIterations = 2, float blurSize = 1f, float blurScale = 1f, RenderTextureFormat renderTextureFormat = RenderTextureFormat.RGB565)
		{
			RenderTexture result;
			if (!(compositeShader == null))
			{
				if (blurShader == null)
				{
					Debug.LogWarning("[RuntimeCompositeBackgroundGenerator] shader missing");
					result = null;
				}
				else if (width >= 1 && height >= 1 && layersBackToFront != null)
				{
					RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
					temporary.name = "composite_bg";
					temporary.filterMode = FilterMode.Bilinear;
					RenderTexture active = RenderTexture.active;
					RenderTexture.active = temporary;
					GL.Clear(clearDepth: false, clearColor: true, clearColor);
					RenderTexture.active = active;
					Material material = new Material(compositeShader);
					material.hideFlags = HideFlags.HideAndDontSave;
					int num = layersBackToFront.Length;
					if (num >= 1)
					{
						long num2 = 0L;
						uint num3 = (uint)num;
						while (true)
						{
							float a = layersBackToFront[(nint)num2].Tint.a;
							if (!(a <= 0f))
							{
								float r = layersBackToFront[(nint)num2].Tint.r;
								float g = layersBackToFront[(nint)num2].Tint.g;
								float x = ((Rect)layersBackToFront[(nint)num2].NormalizedRect).x;
								float y = ((Rect)layersBackToFront[(nint)num2].NormalizedRect).y;
								Texture texture = layersBackToFront[(nint)num2].Texture;
								float b = layersBackToFront[(nint)num2].Tint.b;
								float width2 = ((Rect)layersBackToFront[(nint)num2].NormalizedRect).width;
								float height2 = ((Rect)layersBackToFront[(nint)num2].NormalizedRect).height;
								if (!(texture != null))
								{
									texture = Texture2D.whiteTexture;
								}
								material.SetColor("_Tint", new Color
								{
									r = r,
									g = g,
									b = b,
									a = a
								});
								material.SetVector("_RectMin", new Vector4
								{
									x = x,
									y = y
								});
								material.SetVector("_RectMax", new Vector4
								{
									x = x + width2,
									y = y + height2
								});
								Graphics.Blit(texture, temporary, material, 0);
								num3 = (uint)layersBackToFront.Length;
							}
							if (num2 + 1L >= (int)num3)
							{
								break;
							}
							num2++;
						}
						Object.DestroyImmediate(material);
						result = RuntimeBlurGenerator.CreateBlurredRenderTexture(temporary, blurShader, blurIterations, blurSize, blurScale, renderTextureFormat);
						RenderTexture.ReleaseTemporary(temporary);
					}
					else
					{
						Object.DestroyImmediate(material);
						result = RuntimeBlurGenerator.CreateBlurredRenderTexture(temporary, blurShader, blurIterations, blurSize, blurScale, renderTextureFormat);
						RenderTexture.ReleaseTemporary(temporary);
					}
				}
				else
				{
					Debug.LogWarning("[RuntimeCompositeBackgroundGenerator] invalid params");
					result = null;
				}
			}
			else
			{
				Debug.LogWarning("[RuntimeCompositeBackgroundGenerator] shader missing");
				result = null;
			}
			return result;
		}
	}
}
