using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public abstract class RendererResource : IDisposable
	{
		private bool disposed;

		protected Shader shader;

		protected Material currentMaterial;

		protected bool hasAlpha;

		protected bool additive;

		protected bool applyTargetAlpha;

		protected bool ui;

		~RendererResource()
		{
			if (!disposed)
			{
				try
				{
					OnDisposeUnmanaged();
					disposed = true;
					return;
				}
				finally
				{
				}
			}
		}

		public void Dispose()
		{
			if (!disposed)
			{
				OnDisposeManaged();
				OnDisposeUnmanaged();
				disposed = true;
			}
			GC.SuppressFinalize(this);
		}

		protected void SetupStaticMaterialProperties()
		{
			if (!(currentMaterial == null))
			{
				bool flag = additive;
				int value = (flag ? ((!hasAlpha) ? 1 : 10) : 10);
				if (currentMaterial.shader != shader)
				{
					currentMaterial.shader = shader;
				}
				currentMaterial.SetInt("_SrcBlendMode", flag ? 1 : 5);
				currentMaterial.SetInt("_DstBlendMode", value);
				currentMaterial.SetInt("_CullMode", (((!ui) ? 1 : 0) & 1) << 1);
				currentMaterial.SetInt("_ZWriteMode", (ui ? 1 : 0) ^ 1);
				SetKeyword(currentMaterial, "CRI_ALPHA_MOVIE", hasAlpha);
				SetKeyword(currentMaterial, "CRI_APPLY_TARGET_ALPHA", applyTargetAlpha);
				SetKeyword(currentMaterial, "CRI_LINEAR_COLORSPACE", QualitySettings.activeColorSpace == ColorSpace.Linear);
			}
		}

		public virtual void SetApplyTargetAlpha(bool flag)
		{
			applyTargetAlpha = flag;
			SetupStaticMaterialProperties();
		}

		public virtual void SetUiRenderMode(bool flag)
		{
			ui = flag;
			SetupStaticMaterialProperties();
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract bool IsPrepared();

		public abstract void AttachToPlayer(int playerId);

		public abstract bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop);

		public abstract bool UpdateMaterial(Material material);

		public abstract void UpdateTextures();

		public abstract bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader);

		public virtual void OnPlayerPause(bool pauseStatus, bool triggredFromApplciationPause)
		{
		}

		public virtual void OnPlayerStop()
		{
		}

		public virtual bool OnPlayerStopForSeek()
		{
			return false;
		}

		public virtual void OnPlayerStart()
		{
		}

		public virtual bool ShouldSkipDestroyOnStopForSeek()
		{
			return false;
		}

		public static int CeilingWith(int x, int ceilingValue)
		{
			return (x + ceilingValue + -1) & (0 - ceilingValue);
		}

		public static int Ceiling16(int x)
		{
			return (int)((uint)(x + 15) >> 4 << 4);
		}

		protected static void DisposeTextures(Texture[] textures)
		{
			if (textures == null || textures.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if (textures[(nint)num] != null)
				{
					UnityEngine.Object.Destroy(textures[(nint)num]);
					textures[(nint)num] = null;
				}
				if (num + 1L >= textures.Length)
				{
					break;
				}
				num++;
			}
		}

		protected static void SetKeyword(Material material, string keyword, bool flag)
		{
			if (flag)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE0A96F90F)]
		protected static extern bool CRIWARE0A96F90F(int player_id, int num_textures, IntPtr[] tex_ptrs, [In][Out] FrameInfo frame_info, ref bool frame_drop);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREAE14C878)]
		protected static extern bool CRIWAREAE14C878(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE4CB46946)]
		protected static extern bool CRIWARE4CB46946(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE62AED8DD)]
		protected static extern bool CRIWARE62AED8DD(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWAREDF4D0B06)]
		internal static extern sbyte CRIWAREDF4D0B06(int player_id);
	}
}
