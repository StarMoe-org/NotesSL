using System;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceSofdecPrimeYuvRawData : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private CodecType codecType;

		private Vector4 movieTextureST = Vector4.zero;

		private Vector4 movieChromaTextureST = Vector4.zero;

		private Vector4 movieAlphaTextureST = Vector4.zero;

		private Texture2D[][] textures = new Texture2D[1][];

		private int currentTextureSet;

		private int drawTextureSet;

		private IntPtr[] nativePixels;

		private int playerID;

		private bool hasTextureUpdated;

		private bool hasRenderedNewFrame;

		private bool isStoppingForSeek;

		public RendererResourceSofdecPrimeYuvRawData(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			CalculateTextureSize(type: movieInfo.codecType, videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, w: ref width, h: ref height, isChroma: false);
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.codecType, w: ref chromaWidth, h: ref chromaHeight, isChroma: true);
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, w: ref alphaWidth, h: ref alphaHeight, type: CodecType.SofdecPrime, isChroma: false);
			base.additive = additive;
			hasAlpha = movieInfo.hasAlpha;
			bool flag = userShader != null;
			CodecType codecType = movieInfo.codecType;
			useUserShader = flag;
			this.codecType = codecType;
			if (flag)
			{
				shader = userShader;
			}
			else
			{
				shader = Shader.Find("CriMana/SofdecPrimeYuv");
			}
			UpdateMovieTextureST(movieInfo.dispWidth, movieInfo.dispHeight);
			bool flag2 = hasAlpha;
			textures[0] = new Texture2D[flag2 ? 4 : 3];
			textures[0][0] = new Texture2D(width, height, TextureFormat.Alpha8, mipChain: false);
			textures[0][0].wrapMode = TextureWrapMode.Clamp;
			Texture2D[][] array = textures;
			int num = chromaWidth;
			int num2 = chromaHeight;
			Texture2D[] array2 = array[0];
			Texture2D texture2D = new Texture2D(num, num2, TextureFormat.Alpha8, mipChain: false);
			if ((uint)array2.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[1] = texture2D;
			Texture2D[] array3 = textures[0];
			if ((uint)array3.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array3[1].wrapMode = TextureWrapMode.Clamp;
			Texture2D[][] array4 = textures;
			int num3 = chromaWidth;
			int num4 = chromaHeight;
			array4[0][2] = new Texture2D(num3, num4, TextureFormat.Alpha8, mipChain: false);
			textures[0][2].wrapMode = TextureWrapMode.Clamp;
			int num7;
			if (hasAlpha)
			{
				Texture2D[][] array5 = textures;
				int num5 = alphaWidth;
				int num6 = alphaHeight;
				Texture2D[] array6 = array5[0];
				Texture2D texture2D2 = new Texture2D(num5, num6, TextureFormat.Alpha8, mipChain: false);
				if ((uint)array6.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array6[3] = texture2D2;
				Texture2D[] array7 = textures[0];
				if ((uint)array7.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array7[3].wrapMode = TextureWrapMode.Clamp;
				num7 = (hasAlpha ? 4 : 3);
			}
			else
			{
				num7 = 3;
			}
			nativePixels = new IntPtr[num7];
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			bool flag = RendererResource.CRIWARE62AED8DD(playerID, 0, null);
			RendererResource.DisposeTextures(textures[0]);
			textures = null;
		}

		public override bool IsPrepared()
		{
			return hasTextureUpdated;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			uint videoWidth = movieInfo.width;
			uint videoHeight = movieInfo.height;
			CodecType type = movieInfo.codecType;
			int w = 0;
			int h = 0;
			CalculateTextureSize(ref w, ref h, (int)videoWidth, (int)videoHeight, type, isChroma: false);
			int num = ((width == w) ? (((height >= h) ? 1 : 0) & 1) : 0);
			CodecType codecType = movieInfo.codecType;
			CodecType codecType2 = this.codecType;
			bool flag = hasAlpha;
			bool flag2 = movieInfo.hasAlpha;
			bool flag3 = useUserShader;
			bool flag4 = base.additive;
			return (byte)(sbyte)(((!flag3 || userShader == shader) ? 1u : 0u) & (uint)(byte)(((codecType == codecType2 && flag == flag2 && flag4 == additive) ? num : 0) & 0xFF)) != 0;
		}

		public override bool OnPlayerStopForSeek()
		{
			bool flag = hasTextureUpdated;
			hasTextureUpdated = false;
			hasRenderedNewFrame = false;
			isStoppingForSeek = flag;
			return true;
		}

		public override void AttachToPlayer(int playerId)
		{
			bool flag = RendererResource.CRIWARE4CB46946(playerID, 0, new IntPtr[1]);
			hasTextureUpdated = false;
			hasRenderedNewFrame = false;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE0A96F90F(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (frameDrop)
				{
					return flag;
				}
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				int num = currentTextureSet;
				currentTextureSet = 0;
				drawTextureSet = num;
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (currentMaterial != material)
			{
				currentMaterial = material;
				SetupStaticMaterialProperties();
			}
			if (material == null)
			{
				return false;
			}
			material.SetTexture("_TextureY", textures[drawTextureSet][0]);
			Texture2D[] array = textures[drawTextureSet];
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			material.SetTexture("_TextureU", array[1]);
			material.SetTexture("_TextureV", textures[drawTextureSet][2]);
			material.SetVector("_MovieTexture_ST", movieTextureST);
			material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
			if (hasAlpha)
			{
				Texture2D[] array2 = textures[drawTextureSet];
				if ((uint)array2.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				material.SetTexture("_TextureA", array2[3]);
				material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
			}
			if (hasRenderedNewFrame = hasTextureUpdated)
			{
				return true;
			}
			return isStoppingForSeek;
		}

		private void UpdateMovieTextureST(uint dispWidth, uint dispHeight)
		{
			int num = width;
			float x = ((dispWidth != num) ? ((float)(dispWidth + uint.MaxValue) / (float)num) : 1f);
			int num2 = height;
			float num3 = ((dispHeight != num2) ? ((float)(dispHeight + uint.MaxValue) / (float)num2) : 1f);
			int num4 = chromaWidth;
			movieTextureST = new Vector4
			{
				x = x,
				y = -num3,
				w = num3
			};
			float x2;
			if (dispWidth == (((long)((ulong)(uint)(num4 & 0x7FFFFFFF) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1)
			{
				x2 = 1f;
			}
			else
			{
				float num5 = (float)((dispWidth >> 1) + uint.MaxValue) / (float)((num4 & 0x7FFFFFFF) << 1);
				x2 = num5 + num5;
			}
			int num6 = chromaHeight;
			float num7;
			if (dispHeight == (((long)((ulong)(uint)(num6 & 0x7FFFFFFF) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1)
			{
				num7 = 1f;
			}
			else
			{
				float num8 = (float)((dispHeight >> 1) + uint.MaxValue) / (float)((num6 & 0x7FFFFFFF) << 1);
				num7 = num8 + num8;
			}
			bool flag = hasAlpha;
			movieChromaTextureST = new Vector4
			{
				x = x2,
				y = -num7,
				w = num7
			};
			if (flag)
			{
				int num9 = alphaWidth;
				float x3 = ((dispWidth != num9) ? ((float)(dispWidth + uint.MaxValue) / (float)num9) : 1f);
				int num10 = alphaHeight;
				float num11 = ((dispHeight != num10) ? ((float)(dispHeight + uint.MaxValue) / (float)num10) : 1f);
				movieAlphaTextureST = new Vector4
				{
					x = x3,
					y = -num11,
					w = num11
				};
			}
		}

		public override void UpdateTextures()
		{
			bool flag = hasAlpha;
			IntPtr[] array = nativePixels;
			bool flag2 = hasTextureUpdated;
			int player_id = playerID;
			array[0] = (nint)0;
			bool flag3 = RendererResource.CRIWAREAE14C878(player_id, flag ? 4 : 3, array);
			hasTextureUpdated = flag2 | flag3;
			if (!(flag2 | flag3))
			{
				return;
			}
			IntPtr intPtr = nativePixels[0];
			if ((ulong)(nuint)(nint)intPtr == 0u)
			{
				return;
			}
			textures[currentTextureSet][0].LoadRawTextureData(intPtr, width * height);
			Texture2D[] array2 = textures[currentTextureSet];
			if ((uint)array2.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			IntPtr[] array3 = nativePixels;
			if ((uint)array3.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			Texture2D texture2D = array2[1];
			if (texture2D is null)
			{
				throw new NullReferenceException();
			}
			texture2D.LoadRawTextureData(array3[1], chromaWidth * chromaHeight);
			Texture2D[] array4 = textures[currentTextureSet];
			if (2u >= (uint)array4.Length)
			{
				throw new IndexOutOfRangeException();
			}
			IntPtr[] array5 = nativePixels;
			if (2u >= (uint)array5.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Texture2D texture2D2 = array4[2];
			if (texture2D2 is null)
			{
				throw new NullReferenceException();
			}
			texture2D2.LoadRawTextureData(array5[2], chromaWidth * chromaHeight);
			textures[currentTextureSet][0].Apply();
			Texture2D[] array6 = textures[currentTextureSet];
			if ((uint)array6.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array6[1].Apply();
			textures[currentTextureSet][2].Apply();
			if (hasAlpha)
			{
				Texture2D[] array7 = textures[currentTextureSet];
				if ((uint)array7.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				IntPtr[] array8 = nativePixels;
				if ((uint)array8.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				Texture2D texture2D3 = array7[3];
				if (texture2D3 is null)
				{
					throw new NullReferenceException();
				}
				texture2D3.LoadRawTextureData(array8[3], alphaWidth * alphaHeight);
				Texture2D[] array9 = textures[currentTextureSet];
				if ((uint)array9.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array9[3].Apply();
			}
			isStoppingForSeek = false;
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, CodecType type, bool isChroma)
		{
			int num2;
			if (type <= (CodecType)8)
			{
				int ceilingValue;
				switch (type)
				{
				default:
					return;
				case CodecType.H264:
					if (!isChroma)
					{
						w = videoWidth;
						h = videoHeight;
						return;
					}
					w = RendererResource.CeilingWith((int)(((ulong)(uint)((videoWidth < 0) ? (videoWidth + 1) : videoWidth) >> 1) & 0x7FFFFFFFL) << 1 >> 1, 8);
					ceilingValue = 2;
					break;
				case CodecType.SofdecPrime:
				{
					uint primeBufferAlignmentSize = CriManaPlugin.GetPrimeBufferAlignmentSize();
					int num = RendererResource.Ceiling16(videoWidth);
					if (isChroma)
					{
						w = RendererResource.CeilingWith((int)((uint)((num < 0) ? (num + 1) : num) >> 1 << 1) >> 1, (int)primeBufferAlignmentSize);
						ceilingValue = 8;
						break;
					}
					w = RendererResource.CeilingWith(num, (int)primeBufferAlignmentSize);
					h = RendererResource.CeilingWith(videoHeight, 8);
					return;
				}
				}
				num2 = RendererResource.CeilingWith(videoHeight, ceilingValue);
				h = (int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1;
				return;
			}
			if (type != CodecType.VP9)
			{
				if (type != CodecType.AV1)
				{
					return;
				}
				int num3 = RendererResource.CeilingWith(videoWidth, 128);
				if (isChroma)
				{
					int num4 = (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1);
					int num5 = num4 << 1 >> 1;
					w = (((num4 & 0x3FF) != 0) ? num5 : (num5 | 0x40));
					goto IL_0434;
				}
				w = (((num3 & 0x3FF) != 0) ? num3 : (num3 | 0x40));
			}
			else
			{
				int num6 = RendererResource.CeilingWith(videoWidth, 2);
				if (isChroma)
				{
					w = RendererResource.CeilingWith((int)(((ulong)(uint)((num6 < 0) ? (num6 + 1) : num6) >> 1) & 0x7FFFFFFFL) << 1 >> 1, 8);
					goto IL_0434;
				}
				w = RendererResource.CeilingWith(num6, 8);
			}
			h = RendererResource.CeilingWith(videoHeight, 2);
			return;
			IL_0434:
			num2 = RendererResource.CeilingWith(videoHeight, 2);
			h = (int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1;
		}
	}
}
