using System;
using UnityEngine;

namespace App.BlurGenerator
{
	public static class RuntimeBlurGenerator
	{
		private static Material _sharedMaterial;

		private static Shader _sharedMaterialShader;

		public static RenderTexture CreateBlurredRenderTexture(Texture source, Shader blurShader, int iterations = 2, float blurSize = 2f, float scale = 1f, RenderTextureFormat renderTextureFormat = RenderTextureFormat.RGB565)
		{
			RenderTexture renderTexture;
			if (!(source == null))
			{
				if (blurShader == null)
				{
					Debug.LogWarning("Source texture or shader missing");
					renderTexture = null;
				}
				else
				{
					float num = (float)source.width * scale;
					double num5;
					if (!(num >= 0f))
					{
						double num2 = Math.Truncate(num);
						if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num3 = num2 + -1.0;
							double num4 = num2;
							num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
						}
						else
						{
							num5 = Math.Ceiling((double)num + -0.5);
						}
					}
					else
					{
						double num6 = Math.Truncate(num);
						if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num7 = num6 + 1.0;
							double num8 = num6;
							num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
						}
						else
						{
							num5 = Math.Floor((double)num + 0.5);
						}
					}
					float num9 = (float)source.height * scale;
					double num13;
					if (!(num9 >= 0f))
					{
						double num10 = Math.Truncate(num9);
						if ((((double)num9 != num10) ? ((double)num9 - num10) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num11 = num10 + -1.0;
							double num12 = num10;
							num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? num11 : num10);
						}
						else
						{
							num13 = Math.Ceiling((double)num9 + -0.5);
						}
					}
					else
					{
						double num14 = Math.Truncate(num9);
						if ((((double)num9 != num14) ? ((double)num9 - num14) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num15 = num14 + 1.0;
							double num16 = num14;
							num13 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? num15 : num14);
						}
						else
						{
							num13 = Math.Floor((double)num9 + 0.5);
						}
					}
					int width;
					if (num5 != double.PositiveInfinity)
					{
						double num17 = num5;
						if (((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0) > 1)
						{
							double num18 = num5;
							width = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
						}
						else
						{
							width = 1;
						}
					}
					else
					{
						width = 1;
					}
					int height;
					if (num13 != double.PositiveInfinity)
					{
						double num19 = num13;
						if (((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0) > 1)
						{
							double num20 = num13;
							height = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
						}
						else
						{
							height = 1;
						}
					}
					else
					{
						height = 1;
					}
					renderTexture = new RenderTexture(width, height, 0, renderTextureFormat);
					renderTexture.name = "blur_result";
					renderTexture.filterMode = FilterMode.Bilinear;
					renderTexture.wrapMode = TextureWrapMode.Clamp;
					renderTexture.useMipMap = false;
					renderTexture.autoGenerateMips = false;
					renderTexture.antiAliasing = 1;
					bool flag = renderTexture.Create();
					int width2;
					if (num5 != double.PositiveInfinity)
					{
						double num21 = num5;
						if (((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0) > 1)
						{
							double num22 = num5;
							width2 = ((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
						}
						else
						{
							width2 = 1;
						}
					}
					else
					{
						width2 = 1;
					}
					int height2;
					if (num13 != double.PositiveInfinity)
					{
						double num23 = num13;
						if (((num23 == num23) ? ((!(num23 < 2147483648.0)) ? int.MaxValue : ((num23 > -2147483648.0) ? ((int)num23) : int.MinValue)) : 0) > 1)
						{
							double num24 = num13;
							height2 = ((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0);
						}
						else
						{
							height2 = 1;
						}
					}
					else
					{
						height2 = 1;
					}
					RenderTexture temporary = RenderTexture.GetTemporary(width2, height2, 0, renderTextureFormat);
					temporary.filterMode = FilterMode.Bilinear;
					Material sharedMaterial = GetSharedMaterial(blurShader);
					Graphics.Blit(source, renderTexture);
					sharedMaterial.SetFloat("_BlurSize", blurSize);
					if (iterations >= 1)
					{
						int num25 = iterations;
						while (true)
						{
							Graphics.Blit(renderTexture, temporary, sharedMaterial, 0);
							Graphics.Blit(temporary, renderTexture, sharedMaterial, 1);
							if (num25 == 1)
							{
								break;
							}
							num25 += -1;
						}
						RenderTexture.ReleaseTemporary(temporary);
					}
					else
					{
						RenderTexture.ReleaseTemporary(temporary);
					}
				}
			}
			else
			{
				Debug.LogWarning("Source texture or shader missing");
				renderTexture = null;
			}
			return renderTexture;
		}

		private static Material GetSharedMaterial(Shader blurShader)
		{
			if (_sharedMaterial == null || _sharedMaterialShader != blurShader)
			{
				if (_sharedMaterial != null)
				{
					UnityEngine.Object.DestroyImmediate(_sharedMaterial);
				}
				Material material = new Material(blurShader);
				material.hideFlags = HideFlags.HideAndDontSave;
				_sharedMaterial = material;
				_sharedMaterialShader = blurShader;
			}
			return _sharedMaterial;
		}

		public static Texture2D CreateBlurredTexture(Texture source, Shader blurShader, int iterations = 2, float blurSize = 2f, float scale = 1f, TextureFormat textureFormat = TextureFormat.RGBA32)
		{
			Texture2D texture2D;
			if (!(source == null))
			{
				if (blurShader == null)
				{
					Debug.LogWarning("Source texture or shader missing");
					texture2D = null;
				}
				else
				{
					float num = (float)source.width * scale;
					double num5;
					if (!(num >= 0f))
					{
						double num2 = Math.Truncate(num);
						if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num3 = num2 + -1.0;
							double num4 = num2;
							num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
						}
						else
						{
							num5 = Math.Ceiling((double)num + -0.5);
						}
					}
					else
					{
						double num6 = Math.Truncate(num);
						if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num7 = num6 + 1.0;
							double num8 = num6;
							num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
						}
						else
						{
							num5 = Math.Floor((double)num + 0.5);
						}
					}
					float num9 = (float)source.height * scale;
					double num13;
					if (!(num9 >= 0f))
					{
						double num10 = Math.Truncate(num9);
						if ((((double)num9 != num10) ? ((double)num9 - num10) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num11 = num10 + -1.0;
							double num12 = num10;
							num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? num11 : num10);
						}
						else
						{
							num13 = Math.Ceiling((double)num9 + -0.5);
						}
					}
					else
					{
						double num14 = Math.Truncate(num9);
						if ((((double)num9 != num14) ? ((double)num9 - num14) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num15 = num14 + 1.0;
							double num16 = num14;
							num13 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? num15 : num14);
						}
						else
						{
							num13 = Math.Floor((double)num9 + 0.5);
						}
					}
					int width;
					if (num5 != double.PositiveInfinity)
					{
						double num17 = num5;
						if (((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0) > 1)
						{
							double num18 = num5;
							width = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
						}
						else
						{
							width = 1;
						}
					}
					else
					{
						width = 1;
					}
					int height;
					if (num13 != double.PositiveInfinity)
					{
						double num19 = num13;
						if (((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0) > 1)
						{
							double num20 = num13;
							height = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
						}
						else
						{
							height = 1;
						}
					}
					else
					{
						height = 1;
					}
					RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
					int width2;
					if (num5 != double.PositiveInfinity)
					{
						double num21 = num5;
						if (((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0) > 1)
						{
							double num22 = num5;
							width2 = ((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
						}
						else
						{
							width2 = 1;
						}
					}
					else
					{
						width2 = 1;
					}
					int height2;
					if (num13 != double.PositiveInfinity)
					{
						double num23 = num13;
						if (((num23 == num23) ? ((!(num23 < 2147483648.0)) ? int.MaxValue : ((num23 > -2147483648.0) ? ((int)num23) : int.MinValue)) : 0) > 1)
						{
							double num24 = num13;
							height2 = ((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0);
						}
						else
						{
							height2 = 1;
						}
					}
					else
					{
						height2 = 1;
					}
					RenderTexture temporary2 = RenderTexture.GetTemporary(width2, height2, 0, RenderTextureFormat.ARGB32);
					temporary.name = "blur_1";
					temporary2.name = "blur_2";
					temporary.filterMode = FilterMode.Bilinear;
					temporary2.filterMode = FilterMode.Bilinear;
					Material material = new Material(blurShader);
					material.hideFlags = HideFlags.HideAndDontSave;
					Graphics.Blit(source, temporary);
					if (iterations >= 1)
					{
						int num25 = iterations;
						while (true)
						{
							material.SetFloat("_BlurSize", blurSize);
							Graphics.Blit(temporary, temporary2, material, 0);
							Graphics.Blit(temporary2, temporary, material, 1);
							if (num25 == 1)
							{
								break;
							}
							num25 += -1;
						}
					}
					RenderTexture active = RenderTexture.active;
					RenderTexture.active = temporary;
					int width3;
					if (num5 != double.PositiveInfinity)
					{
						double num26 = num5;
						if (((num26 == num26) ? ((!(num26 < 2147483648.0)) ? int.MaxValue : ((num26 > -2147483648.0) ? ((int)num26) : int.MinValue)) : 0) > 1)
						{
							double num27 = num5;
							width3 = ((num27 == num27) ? ((!(num27 < 2147483648.0)) ? int.MaxValue : ((num27 > -2147483648.0) ? ((int)num27) : int.MinValue)) : 0);
						}
						else
						{
							width3 = 1;
						}
					}
					else
					{
						width3 = 1;
					}
					int height3;
					if (num13 != double.PositiveInfinity)
					{
						double num28 = num13;
						if (((num28 == num28) ? ((!(num28 < 2147483648.0)) ? int.MaxValue : ((num28 > -2147483648.0) ? ((int)num28) : int.MinValue)) : 0) > 1)
						{
							double num29 = num13;
							height3 = ((num29 == num29) ? ((!(num29 < 2147483648.0)) ? int.MaxValue : ((num29 > -2147483648.0) ? ((int)num29) : int.MinValue)) : 0);
						}
						else
						{
							height3 = 1;
						}
					}
					else
					{
						height3 = 1;
					}
					texture2D = new Texture2D(width3, height3, textureFormat, mipChain: false, linear: false);
					Texture2D texture2D2 = texture2D;
					int num32;
					if (num5 != double.PositiveInfinity)
					{
						double num30 = num5;
						if (((num30 == num30) ? ((!(num30 < 2147483648.0)) ? int.MaxValue : ((num30 > -2147483648.0) ? ((int)num30) : int.MinValue)) : 0) > 1)
						{
							double num31 = num5;
							num32 = ((num31 == num31) ? ((!(num31 < 2147483648.0)) ? int.MaxValue : ((num31 > -2147483648.0) ? ((int)num31) : int.MinValue)) : 0);
						}
						else
						{
							num32 = 1;
						}
					}
					else
					{
						num32 = 1;
					}
					float width4 = num32;
					int num35;
					if (num13 != double.PositiveInfinity)
					{
						double num33 = num13;
						if (((num33 == num33) ? ((!(num33 < 2147483648.0)) ? int.MaxValue : ((num33 > -2147483648.0) ? ((int)num33) : int.MinValue)) : 0) > 1)
						{
							double num34 = num13;
							num35 = ((num34 == num34) ? ((!(num34 < 2147483648.0)) ? int.MaxValue : ((num34 > -2147483648.0) ? ((int)num34) : int.MinValue)) : 0);
						}
						else
						{
							num35 = 1;
						}
					}
					else
					{
						num35 = 1;
					}
					texture2D2.ReadPixels(new Rect(0f, 0f, width4, num35), 0, 0);
					texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
					RenderTexture.active = active;
					RenderTexture.ReleaseTemporary(temporary);
					RenderTexture.ReleaseTemporary(temporary2);
					UnityEngine.Object.DestroyImmediate(material);
				}
			}
			else
			{
				Debug.LogWarning("Source texture or shader missing");
				texture2D = null;
			}
			return texture2D;
		}
	}
}
