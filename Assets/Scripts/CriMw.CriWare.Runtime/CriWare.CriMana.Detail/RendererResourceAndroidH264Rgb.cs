using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidH264Rgb : RendererResource
	{
		private struct NativeTexture
		{
			public uint nativePtrRGB;

			public uint nativePtrA;

			public float[] texCoords;
		}

		private int playerId;

		private int width;

		private int height;

		private int dispWidth;

		private int dispHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private Vector4 movieTextureST = new Vector4
		{
			x = 1f,
			y = -1f,
			w = 1f
		};

		private Vector4 alphaTextureST = Vector4.zero;

		private Texture2D[] textures;

		private IntPtr[] nativePtrs = new IntPtr[1];

		private bool needsUpdateTexture;

		private bool needsToDetachInitTexture;

		private bool areTexturesUpdated;

		private bool isStoppingForSeek;

		private bool isStartTriggered = true;

		private uint nativeTextureId;

		public RendererResourceAndroidH264Rgb(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			this.playerId = playerId;
			uint num = movieInfo.width;
			uint num2 = movieInfo.height;
			uint num3 = movieInfo.dispWidth;
			uint num4 = movieInfo.dispHeight;
			width = (int)num;
			height = (int)num2;
			dispWidth = (int)num3;
			dispHeight = (int)num4;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			hasAlpha = numAlphaStreams != 0;
			if (numAlphaStreams != 0)
			{
				alphaWidth = (int)(((num + 7 >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
				alphaHeight = (int)(num2 + 15 >> 4 << 4);
			}
			base.additive = additive;
			useUserShader = userShader != null;
			if (userShader != null)
			{
				shader = userShader;
			}
			else
			{
				shader = Shader.Find("CriMana/AndroidH264Rgb");
			}
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			RendererResource.DisposeTextures(textures);
			textures = null;
		}

		public override bool IsPrepared()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			int num = ((width == (int)movieInfo.width) ? (((height == (int)movieInfo.height) ? 1 : 0) & 1) : 0);
			int num2 = this.playerId;
			CodecType codecType = movieInfo.codecType;
			bool flag = useUserShader;
			bool flag2 = hasAlpha;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			bool flag3 = base.additive;
			return (byte)(sbyte)(((!flag || userShader == shader) ? 1u : 0u) & (uint)(byte)(((num2 == playerId && codecType == CodecType.H264 && flag2 == (numAlphaStreams != 0) && flag3 == additive) ? num : 0) & 0xFF)) != 0;
		}

		public override bool OnPlayerStopForSeek()
		{
			if (textures != null)
			{
				isStoppingForSeek = true;
				isStartTriggered = false;
			}
			return true;
		}

		public override void OnPlayerStart()
		{
			isStartTriggered = true;
		}

		public override bool ShouldSkipDestroyOnStopForSeek()
		{
			return true;
		}

		private void forceUpdateMaterialTextures(Texture[] newTextures)
		{
			if (!(currentMaterial != null))
			{
				return;
			}
			currentMaterial.mainTexture = newTextures[0];
			currentMaterial.SetTexture("_TextureRGB", newTextures[0]);
			if (hasAlpha)
			{
				if ((uint)newTextures.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				Material material = currentMaterial;
				if (material is null)
				{
					throw new NullReferenceException();
				}
				material.SetTexture("_TextureA", newTextures[1]);
			}
		}

		public override void AttachToPlayer(int playerId)
		{
			uint oes_texture;
			if (isStoppingForSeek)
			{
				oes_texture = nativeTextureId;
			}
			else
			{
				nativeTextureId = uint.MaxValue;
				oes_texture = uint.MaxValue;
			}
			bool flag = criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(playerId, oes_texture);
			needsToDetachInitTexture = true;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			if (needsToDetachInitTexture)
			{
				needsToDetachInitTexture = false;
				criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(playerId, uint.MaxValue);
			}
			bool flag = RendererResource.CRIWARE0A96F90F(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (frameDrop)
				{
					return flag;
				}
				needsUpdateTexture = true;
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (areTexturesUpdated)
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
				Texture2D[] array = textures;
				if (array != null)
				{
					material.mainTexture = array[0];
					material.SetTexture("_TextureRGB", textures[0]);
					if (hasAlpha)
					{
						Texture2D[] array2 = textures;
						if ((uint)array2.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						if (array2[1] != null)
						{
							Texture2D[] array3 = textures;
							if ((uint)array3.Length >> 1 << 1 == 0)
							{
								throw new IndexOutOfRangeException();
							}
							material.SetTexture("_TextureA", array3[1]);
						}
					}
				}
				material.SetVector("_MovieTexture_ST", movieTextureST);
				if (hasAlpha)
				{
					material.SetVector("_AlphaTexture_ST", alphaTextureST);
				}
				return true;
			}
			return false;
		}

		private void UpdateMovieTextureST(float[] texCoords, float dispWidth, float dispHeight)
		{
			int num = texCoords.Length;
			float x = texCoords[0];
			movieTextureST.x = x;
			if (num == 1)
			{
				throw new IndexOutOfRangeException();
			}
			float y = texCoords[1];
			movieTextureST.y = y;
			float z = texCoords[2];
			movieTextureST.z = z;
			if (num == 3)
			{
				throw new IndexOutOfRangeException();
			}
			int num2 = alphaWidth;
			float w = texCoords[3];
			movieTextureST.w = w;
			float x2 = (((float)num2 != dispWidth) ? ((dispWidth + -0.5f) / (float)num2) : 1f);
			int num3 = alphaHeight;
			float num4 = (((float)num3 != dispHeight) ? ((dispHeight + -0.5f) / (float)num3) : 1f);
			alphaTextureST = new Vector4
			{
				x = x2,
				y = -num4,
				w = num4
			};
		}

		public override void UpdateTextures()
		{
			if (!needsUpdateTexture)
			{
				return;
			}
			bool flag = hasAlpha;
			IntPtr[] array = nativePtrs;
			array[0] = (nint)0;
			bool flag2 = RendererResource.CRIWAREAE14C878(playerId, (!flag) ? 1 : 2, array);
			areTexturesUpdated = areTexturesUpdated | flag2;
			if (!flag2)
			{
				return;
			}
			IntPtr intPtr = nativePtrs[0];
			if ((ulong)(nuint)(nint)intPtr == 0u || !isStartTriggered)
			{
				return;
			}
			needsUpdateTexture = false;
			NativeTexture reference = (NativeTexture)Marshal.PtrToStructure(intPtr, typeof(NativeTexture));
			float[] texCoords = reference.texCoords;
			uint nativePtrRGB = reference.nativePtrRGB;
			uint nativePtrA = reference.nativePtrA;
			Texture2D[] array2 = textures;
			if (array2 != null)
			{
				Texture2D texture2D = array2[0];
				nint num = 0;
				texture2D.UpdateExternalTexture(new IntPtr(nativePtrRGB));
				if (hasAlpha)
				{
					Texture2D[] array3 = textures;
					if ((uint)array3.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					Texture2D texture2D2 = array3[1];
					nint num2 = 0;
					texture2D2.UpdateExternalTexture(new IntPtr(nativePtrA));
				}
			}
			else
			{
				textures = new Texture2D[2];
				int num3 = width;
				int num4 = height;
				Texture2D[] array4 = textures;
				nint num5 = 0;
				array4[0] = Texture2D.CreateExternalTexture(num3, num4, TextureFormat.ARGB32, mipChain: false, linear: false, new IntPtr(nativePtrRGB));
				textures[0].wrapMode = TextureWrapMode.Clamp;
				if (hasAlpha)
				{
					int num6 = alphaWidth;
					int num7 = alphaHeight;
					Texture2D[] array5 = textures;
					nint num8 = 0;
					array5[1] = Texture2D.CreateExternalTexture(num6, num7, TextureFormat.R8, mipChain: false, linear: false, new IntPtr(nativePtrA));
					Texture2D[] array6 = textures;
					if ((uint)array6.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array6[1].wrapMode = TextureWrapMode.Clamp;
				}
				if (currentMaterial != null)
				{
					forceUpdateMaterialTextures(textures);
				}
				nativeTextureId = nativePtrRGB;
			}
			UpdateMovieTextureST(texCoords, dispWidth, dispHeight);
			isStoppingForSeek = false;
		}

		[DllImport("cri_ware_unity")]
		private static extern bool criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(int player_id, uint oes_texture);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(int player_id, uint oes_texture);
	}
}
