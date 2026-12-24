using System;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidSofdecPrimeYuvLegacyGles2 : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private CodecType codecType;

		private int movieWidth;

		private int movieHeight;

		private Vector4 movieTextureST = Vector4.zero;

		private Vector4 movieChromaTextureST = Vector4.zero;

		private Vector4 movieAlphaTextureST;

		private Texture2D[][] textures;

		private IntPtr[][] nativeTextures;

		private int numImages;

		private int numImagesForYUV;

		private int numTextureSets;

		private int currentTextureSet;

		private int drawTextureSet;

		private int playerID;

		private bool isStoppingForSeek;

		public RendererResourceAndroidSofdecPrimeYuvLegacyGles2(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			Vector4 zero = Vector4.zero;
			numImages = -1;
			numImagesForYUV = -1;
			numTextureSets = 1;
			movieAlphaTextureST = zero;
			drawTextureSet = -1;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			base.additive = additive;
			hasAlpha = numAlphaStreams != 0;
			bool flag = userShader != null;
			uint num = movieInfo.width;
			uint num2 = movieInfo.height;
			useUserShader = flag;
			movieWidth = (int)num;
			movieHeight = (int)num2;
			if (userShader != null)
			{
				shader = userShader;
			}
			else
			{
				shader = Shader.Find("CriMana/AndroidSofdecPrimeYuvLegacy");
			}
			textures = new Texture2D[numTextureSets][];
			int num3 = numTextureSets;
			if (num3 >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					textures[(nint)num4] = new Texture2D[4];
					long num6 = 0L;
					while (true)
					{
						textures[(nint)num4][(nint)num6] = null;
						if (num6 + 1L == 4L)
						{
							break;
						}
						num6++;
					}
					num3 = numTextureSets;
					if (num5 + 1 >= num3)
					{
						break;
					}
					num4++;
					num5++;
				}
			}
			nativeTextures = new IntPtr[num3][];
			if (numTextureSets >= 1)
			{
				IntPtr[][] array = nativeTextures;
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					array[(nint)num7] = new IntPtr[4];
					array = nativeTextures;
					long num9 = 0L;
					while (true)
					{
						array[(nint)num7][(nint)num9] = (nint)0;
						if (num9 + 1L == 4L)
						{
							break;
						}
						num9++;
					}
					if (num8 + 1 >= numTextureSets)
					{
						break;
					}
					num7++;
					num8++;
				}
				CodecType codecType = movieInfo.codecType;
				playerID = playerId;
				this.codecType = codecType;
			}
			else
			{
				CodecType codecType = movieInfo.codecType;
				playerID = playerId;
				this.codecType = codecType;
			}
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			bool flag = RendererResource.CRIWARE62AED8DD(playerID, 0, null);
			if (numTextureSets >= 1)
			{
				long num = 0L;
				while (true)
				{
					RendererResource.DisposeTextures(textures[(nint)num]);
					if (num + 1L >= numTextureSets)
					{
						break;
					}
					num++;
				}
				textures = null;
				nativeTextures = null;
			}
			else
			{
				textures = null;
				nativeTextures = null;
			}
		}

		public override bool IsPrepared()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			int num = ((movieWidth == (int)movieInfo.width) ? (((movieHeight == (int)movieInfo.height) ? 1 : 0) & 1) : 0);
			CodecType codecType = movieInfo.codecType;
			CodecType codecType2 = this.codecType;
			bool flag = useUserShader;
			bool flag2 = hasAlpha;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			bool flag3 = base.additive;
			return (byte)(sbyte)(((!flag || userShader == shader) ? 1u : 0u) & (uint)(byte)(((codecType == codecType2 && flag2 == (numAlphaStreams != 0) && flag3 == additive) ? num : 0) & 0xFF)) != 0;
		}

		public override bool OnPlayerStopForSeek()
		{
			isStoppingForSeek = (uint)drawTextureSet >> 31 == 0;
			return true;
		}

		public override void AttachToPlayer(int playerId)
		{
			bool flag = RendererResource.CRIWARE4CB46946(playerID, 0, new IntPtr[1]);
			drawTextureSet = -1;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE0A96F90F(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (!frameDrop)
				{
					int num = numTextureSets;
					int num2 = currentTextureSet;
					isStoppingForSeek = false;
					int num3 = num2 + 1;
					int num4 = num2 + 1;
					int num5 = num;
					int num6 = num4;
					currentTextureSet = num3 - num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					} * num;
					drawTextureSet = num2;
				}
				if (!(textures[0][0] == null))
				{
					return flag;
				}
				uint num7 = frameInfo.numImages;
				bool flag2 = hasAlpha;
				uint videoWidth = frameInfo.width;
				uint videoHeight = frameInfo.height;
				CodecType type = codecType;
				numImages = (int)num7;
				numImagesForYUV = (int)num7 - (int)(flag2 ? ((sbyte)1) : ((sbyte)0));
				CalculateTextureSize(ref width, ref height, (int)videoWidth, (int)videoHeight, type, isChroma: false);
				CalculateTextureSize(videoWidth: (int)frameInfo.width, videoHeight: (int)frameInfo.height, type: codecType, w: ref chromaWidth, h: ref chromaHeight, isChroma: true);
				if (hasAlpha)
				{
					uint num8 = frameInfo.width;
					uint num9 = frameInfo.height;
					alphaWidth = (int)(((num8 + 7 >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
					alphaHeight = (int)(num9 + 7 >> 3 << 3);
				}
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				if (numTextureSets < 1)
				{
					return flag;
				}
				long num10 = 0L;
				int num11 = 0;
				while (true)
				{
					Texture2D[][] array = textures;
					int num12 = width;
					int num13 = height;
					array[(nint)num10][0] = new Texture2D(num12, num13, TextureFormat.R8, mipChain: false, linear: true);
					textures[(nint)num10][0].wrapMode = TextureWrapMode.Clamp;
					int num14 = numImagesForYUV;
					Texture2D[][] array2 = textures;
					Texture2D texture2D2;
					if (num14 == 3)
					{
						int num15 = chromaWidth;
						int num16 = chromaHeight;
						Texture2D[] array3 = array2[(nint)num10];
						Texture2D texture2D = new Texture2D(num15, num16, TextureFormat.R8, mipChain: false, linear: true);
						if ((uint)array3.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array3[1] = texture2D;
						Texture2D[] array4 = textures[(nint)num10];
						if ((uint)array4.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array4[1].wrapMode = TextureWrapMode.Clamp;
						Texture2D[][] array5 = textures;
						int num17 = chromaWidth;
						int num18 = chromaHeight;
						array5[(nint)num10][2] = new Texture2D(num17, num18, TextureFormat.R8, mipChain: false, linear: true);
						texture2D2 = textures[(nint)num10][2];
					}
					else
					{
						int num19 = chromaWidth;
						int num20 = chromaHeight;
						Texture2D[] array6 = array2[(nint)num10];
						Texture2D texture2D3 = new Texture2D(num19, num20, TextureFormat.RG16, mipChain: false, linear: true);
						if ((uint)array6.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array6[1] = texture2D3;
						Texture2D[] array7 = textures[(nint)num10];
						if ((uint)array7.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						texture2D2 = array7[1];
					}
					texture2D2.wrapMode = TextureWrapMode.Clamp;
					if (numImagesForYUV >= 1)
					{
						int num21 = 4;
						long num22 = 4L;
						while (true)
						{
							IntPtr[][] array8 = nativeTextures;
							if ((uint)num10 >= (uint)array8.Length)
							{
								throw new IndexOutOfRangeException();
							}
							Texture2D[] array9 = textures[(nint)num10];
							if ((uint)(num21 + -4) >= (uint)array9.Length)
							{
								throw new IndexOutOfRangeException();
							}
							Texture2D texture2D4 = array9[(nint)(num22 + -4L)];
							if (texture2D4 is null)
							{
								throw new NullReferenceException();
							}
							IntPtr[] array10 = array8[(nint)num10];
							IntPtr nativeTexturePtr = texture2D4.GetNativeTexturePtr();
							if ((uint)(num21 + -4) >= (uint)array10.Length)
							{
								throw new IndexOutOfRangeException();
							}
							array10[(nint)(num22 + -4L)] = nativeTexturePtr;
							if (num21 + -3 >= numImagesForYUV)
							{
								break;
							}
							num21++;
							num22++;
						}
					}
					if (hasAlpha)
					{
						Texture2D[][] array11 = textures;
						int num23 = numImages;
						int num24 = alphaWidth;
						int num25 = alphaHeight;
						array11[(nint)num10][num23 + -1] = new Texture2D(num24, num25, TextureFormat.R8, mipChain: false, linear: true);
						textures[(nint)num10][numImages + -1].wrapMode = TextureWrapMode.Clamp;
						IntPtr[][] array12 = nativeTextures;
						if ((uint)num10 >= (uint)array12.Length)
						{
							throw new IndexOutOfRangeException();
						}
						Texture2D[] array13 = textures[(nint)num10];
						int num26 = numImages;
						Texture2D texture2D5 = array13[num26 + -1];
						if (texture2D5 is null)
						{
							throw new NullReferenceException();
						}
						array12[(nint)num10][num26 + -1] = texture2D5.GetNativeTexturePtr();
					}
					if (num11 + 1 >= numTextureSets)
					{
						break;
					}
					num10++;
					num11++;
				}
				return flag;
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (!isStoppingForSeek)
			{
				if ((uint)drawTextureSet >> 31 << 31 == 0)
				{
					if (currentMaterial != material)
					{
						currentMaterial = material;
						SetupStaticMaterialProperties();
						if (material == null)
						{
							return false;
						}
						if (numImagesForYUV == 3)
						{
							material.DisableKeyword("CRI_UV_FORMAT");
						}
						else
						{
							material.EnableKeyword("CRI_UV_FORMAT");
						}
					}
					material.SetVector("_MovieTexture_ST", movieTextureST);
					material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
					material.SetTexture("_TextureY", textures[drawTextureSet][0]);
					int num = numImagesForYUV;
					Texture2D[][] array = textures;
					Texture2D value;
					string name;
					if (num == 3)
					{
						Texture2D[] array2 = array[drawTextureSet];
						if ((uint)array2.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						material.SetTexture("_TextureU", array2[1]);
						value = textures[drawTextureSet][2];
						name = "_TextureV";
					}
					else
					{
						Texture2D[] array3 = array[drawTextureSet];
						if ((uint)array3.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						value = array3[1];
						name = "_TextureUV";
					}
					material.SetTexture(name, value);
					if (!hasAlpha)
					{
						return true;
					}
					material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
					material.SetTexture("_TextureA", textures[drawTextureSet][numImages + -1]);
					return true;
				}
				return false;
			}
			return true;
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
			int num = drawTextureSet;
			if ((uint)num >> 31 << 31 == 0)
			{
				RendererResource.CRIWAREAE14C878(playerID, numImages, nativeTextures[num]);
			}
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, CodecType type, bool isChroma)
		{
			if (type <= (CodecType)8)
			{
				long num2;
				int num;
				switch (type)
				{
				default:
					return;
				case CodecType.H264:
				{
					if (isChroma)
					{
						int num3 = (int)((uint)(videoHeight + 1) >> 1 << 1) >> 1;
						num = (int)((uint)(((int)((uint)(videoWidth + 1) >> 1 << 1) >> 1) + 7) >> 3 << 3);
						num2 = (uint)(num3 + 7);
						break;
					}
					num = (int)((uint)(videoWidth + 7) >> 3 << 3);
					int num4 = (int)(((ulong)(uint)(videoHeight + 7) >> 3) & 0x1FFFFFFFL) << 3;
					w = num;
					h = num4;
					return;
				}
				case CodecType.SofdecPrime:
					if (isChroma)
					{
						w = (int)(((uint)((int)(((((uint)(videoWidth + 7) >> 3 << 2) + 7) & 0x7FFFFFFF) << 1) >> 1) >> 3 << 3) + 31 >> 5 << 5);
						h = (int)((uint)((int)((uint)(videoHeight + 7) >> 1 << 1) >> 1) >> 2 << 2);
						return;
					}
					num = (int)((((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
					num2 = (uint)(videoHeight + 7);
					break;
				}
				int num5 = (int)(((ulong)num2 >> 3) & 0x1FFFFFFFL) << 3;
				w = num;
				h = num5;
				return;
			}
			switch (type)
			{
			case CodecType.AV1:
			{
				int num11;
				int num12;
				if (isChroma)
				{
					int num10 = (int)((uint)(videoHeight + 1) >> 1 << 1) >> 1;
					num11 = (int)((uint)(videoWidth + 1) >> 1 << 1) >> 1;
					num12 = num10;
				}
				else
				{
					int num13 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					num11 = (int)((uint)(videoWidth + 1) >> 1 << 1);
					num12 = num13;
				}
				int num14 = (int)((uint)(num11 + 127) >> 7);
				int num15 = num14 << 7;
				w = (((num14 & 7) << 7 != 0) ? num15 : (0x40 | num15));
				h = num12;
				break;
			}
			case CodecType.VP9:
			{
				int num7;
				int num8;
				if (isChroma)
				{
					int num6 = (int)((uint)(videoHeight + 1) >> 1 << 1) >> 1;
					num7 = (int)((uint)(videoWidth + 1) >> 1 << 1) >> 1;
					num8 = num6;
				}
				else
				{
					int num9 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					num7 = (int)((uint)(videoWidth + 1) >> 1 << 1);
					num8 = num9;
				}
				w = (int)((uint)(num7 + 7) >> 3 << 3);
				h = (int)((uint)(num8 + 7) >> 3 << 3);
				break;
			}
			}
		}
	}
}
