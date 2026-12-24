using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	[CreateAssetMenu(menuName = "Live2D Cubism/Mask Texture")]
	public sealed class CubismMaskTexture : ScriptableObject, ICubismMaskCommandSource
	{
		internal struct SourcesItem
		{
			public ICubismMaskTextureCommandSource Source;

			public CubismMaskTile[] Tiles;
		}

		[SerializeField]
		[HideInInspector]
		private int _size = 1024;

		[SerializeField]
		[HideInInspector]
		private int _subdivisions = 3;

		[SerializeField]
		[HideInInspector]
		private int _renderTextureCount = 1;

		private RenderTexture _renderTexture;

		private RenderTexture[] _renderTextures;

		private CubismMaskTile[] _tilesCache;

		public static CubismMaskTexture GlobalMaskTexture => Resources.Load<CubismMaskTexture>("Live2D/Cubism/GlobalMaskTexture");

		public bool ShouldUpdateThisFrame { get; set; }

		public int Size
		{
			get
			{
				return _size;
			}
			set
			{
				if (_size == value)
				{
					return;
				}
				int num = (int)(((((uint)(value + -1) >> 8) | ((uint)(short)(ushort)((uint)(value + -1) >> 16) >> 8)) & 0xFFFFFF) << 8) >> 8;
				int num2 = (int)(((((((uint)(value + -1) >> 4) | ((uint)(short)(ushort)((uint)(value + -1) >> 16) >> 4)) & 0xFFFFFFF) | ((uint)num >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num3 = (int)(((((((((uint)(value + -1) >> 2) | ((uint)(short)(ushort)((uint)(value + -1) >> 16) >> 2)) & 0x3FFFFFFF) | ((uint)num >> 2)) & 0x3FFFFFFF) | ((uint)num2 >> 2)) & 0x3FFFFFFF) << 2) >> 2;
				int num4 = ((value + -1) | (short)(ushort)((uint)(value + -1) >> 16) | num | num2 | num3 | ((int)(((((((((((uint)(value + -1) >> 1) | ((uint)(short)(ushort)((uint)(value + -1) >> 16) >> 1)) & 0x7FFFFFFF) | ((uint)num >> 1)) & 0x7FFFFFFF) | ((uint)num2 >> 1)) & 0x7FFFFFFF) | ((uint)num3 >> 1)) & 0x7FFFFFFF) << 1) >> 1)) + 1;
				int num5 = (int)((uint)num4 >> 1 << 1) >> 1;
				if (((value - num5 >= num4 - value) ? num4 : num5) == value)
				{
					int renderTextureCount = _renderTextureCount;
					_size = value;
					if (renderTextureCount > 0)
					{
						RefreshRenderTextures();
					}
					else
					{
						RefreshRenderTexture();
					}
				}
			}
		}

		public int RenderTextureCount
		{
			get
			{
				return _renderTextureCount;
			}
			set
			{
				if (_renderTextureCount != value)
				{
					_renderTextureCount = value & ~((int)((uint)value >> 31 << 31) >> 31);
					if (value > 0)
					{
						RefreshRenderTextures();
					}
					else
					{
						RefreshRenderTexture();
					}
				}
			}
		}

		private CubismMaskTilePool TilePool { get; set; }

		private RenderTexture RenderTexture
		{
			get
			{
				if (_renderTexture == null)
				{
					RefreshRenderTexture();
				}
				return _renderTexture;
			}
			set
			{
				_renderTexture = value;
			}
		}

		public RenderTexture[] RenderTextures
		{
			get
			{
				RenderTexture[] renderTextures = _renderTextures;
				if (renderTextures == null)
				{
					RefreshRenderTextures();
					renderTextures = _renderTextures;
				}
				return renderTextures;
			}
			private set
			{
				_renderTextures = value;
			}
		}

		private List<SourcesItem> Sources { get; set; }

		private List<ICubismMaskTextureCommandSource> CommandSources { get; set; }

		public int CountOfCommandBuffers => _renderTextureCount;

		public static implicit operator Texture(CubismMaskTexture value)
		{
			return value.RenderTexture;
		}

		public void AddSource(ICubismMaskTextureCommandSource source)
		{
			TryRevive();
			if (source != null)
			{
				List<ICubismMaskTextureCommandSource> list = CommandSources;
				if (list == null)
				{
					CommandSources = new List<ICubismMaskTextureCommandSource>();
					list = CommandSources;
				}
				if (list.FindIndex((ICubismMaskTextureCommandSource i) => source == i) == -1)
				{
					CommandSources.Add(source);
					ReinitializeSources();
				}
			}
		}

		public void RemoveSource(ICubismMaskTextureCommandSource source)
		{
			List<ICubismMaskTextureCommandSource> list = CommandSources;
			if (list != null && list.Count >= 1)
			{
				int num = Sources.FindIndex((SourcesItem i) => source == i.Source);
				if (num != -1)
				{
					CommandSources.RemoveAt(num);
					ReinitializeSources();
				}
			}
		}

		private void TryRevive()
		{
			if (_renderTextureCount >= 1)
			{
				RefreshRenderTextures();
			}
			else if (TilePool == null)
			{
				RefreshRenderTexture();
			}
		}

		private void ReinitializeSources()
		{
			List<ICubismMaskTextureCommandSource> list = CommandSources;
			if (list != null && list.Count >= 1)
			{
				TilePool.UsedMaskCount = 0;
				int num = 0;
				CubismMaskTilePool cubismMaskTilePool;
				while (true)
				{
					int count = list.Count;
					cubismMaskTilePool = TilePool;
					if (num >= count)
					{
						break;
					}
					int usedMaskCount = cubismMaskTilePool.UsedMaskCount;
					int necessaryTileCount = list[num].GetNecessaryTileCount();
					list = CommandSources;
					cubismMaskTilePool.UsedMaskCount = necessaryTileCount + usedMaskCount;
					num++;
				}
				cubismMaskTilePool.ResetTiles();
				Sources = new List<SourcesItem>();
				List<ICubismMaskTextureCommandSource> list2 = CommandSources;
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					ICubismMaskTextureCommandSource source = list2[num2];
					List<ICubismMaskTextureCommandSource> list3 = CommandSources;
					CubismMaskTile[] tiles = TilePool.AcquireTiles(list3[num2].GetNecessaryTileCount());
					Sources.Add(new SourcesItem
					{
						Source = source,
						Tiles = tiles
					});
					CommandSources[num2].SetTiles(tiles);
					list2 = CommandSources;
				}
			}
			else
			{
				Sources?.Clear();
			}
		}

		private void RefreshRenderTexture()
		{
			int size = _size;
			_renderTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32);
			if (_renderTextureCount >= 1)
			{
				RefreshRenderTextures();
				return;
			}
			RenderTexture[] renderTextures = _renderTextures;
			if (renderTextures == null)
			{
				goto IL_0179;
			}
			long num;
			if (renderTextures == null)
			{
				num = 0L;
				goto IL_0150;
			}
			num = 0L;
			IL_00b4:
			while (num < renderTextures.Length)
			{
				UnityEngine.Object.DestroyImmediate(renderTextures[(nint)num]);
				renderTextures = _renderTextures;
				if (renderTextures == null)
				{
					num++;
					goto IL_0150;
				}
				num++;
			}
			IL_0179:
			_renderTextures = new RenderTexture[0];
			TilePool = new CubismMaskTilePool(_subdivisions, 4);
			ReinitializeSources();
			return;
			IL_0150:
			RefreshRenderTextures();
			renderTextures = _renderTextures;
			goto IL_00b4;
		}

		private void RefreshRenderTextures()
		{
			CubismMaskCommandBuffer.RemoveSource(this);
			RenderTexture[] renderTextures = _renderTextures;
			if (renderTextures == null)
			{
				goto IL_0122;
			}
			long num;
			if (renderTextures == null)
			{
				num = 0L;
				goto IL_00f9;
			}
			num = 0L;
			IL_005d:
			while (num < renderTextures.Length)
			{
				UnityEngine.Object.DestroyImmediate(renderTextures[(nint)num]);
				renderTextures = _renderTextures;
				if (renderTextures == null)
				{
					num++;
					goto IL_00f9;
				}
				num++;
			}
			IL_0122:
			_renderTextures = new RenderTexture[_renderTextureCount];
			if (_renderTextureCount >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					RenderTexture[] renderTextures2 = _renderTextures;
					if (renderTextures2 == null)
					{
						RefreshRenderTextures();
						renderTextures2 = _renderTextures;
					}
					int size = _size;
					RenderTexture renderTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32);
					if (renderTextures2 == null)
					{
						throw new NullReferenceException();
					}
					if (renderTexture is not null)
					{
						object obj = renderTexture;
						if (((!renderTextures2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					renderTextures2[(nint)num2] = renderTexture;
					if (num2 + 1L >= _renderTextureCount)
					{
						break;
					}
					num2++;
				}
			}
			CubismMaskCommandBuffer.AddSource(this);
			TilePool = new CubismMaskTilePool(-1, 4, _renderTextureCount);
			ReinitializeSources();
			return;
			IL_00f9:
			RefreshRenderTextures();
			renderTextures = _renderTextures;
			goto IL_005d;
		}

		public void DeleteRenderTexture()
		{
			RenderTexture[] renderTextures = _renderTextures;
			if (renderTextures != null)
			{
				long num = 4L;
				while (num + -4L < renderTextures.Length)
				{
					if (renderTextures[(nint)(num + -4L)] != null)
					{
						_renderTextures[(nint)(num + -4L)].Release();
						UnityEngine.Object.DestroyImmediate(_renderTextures[(nint)(num + -4L)]);
						_renderTextures[(nint)(num + -4L)] = null;
					}
					renderTextures = _renderTextures;
					num++;
				}
				_renderTextures = null;
			}
			if (_renderTexture != null)
			{
				_renderTexture.Release();
				UnityEngine.Object.DestroyImmediate(_renderTexture);
				_renderTexture = null;
			}
		}

		private void OnEnable()
		{
			CubismMaskCommandBuffer.AddSource(this);
		}

		private void OnDestroy()
		{
			CubismMaskCommandBuffer.RemoveSource(this);
		}

		void ICubismMaskCommandSource.AddToCommandBuffer(CommandBuffer buffer, bool isUsingMultipleBuffer, int renderTextureIndex)
		{
			List<ICubismMaskTextureCommandSource> list = CommandSources;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int renderTextureCount = _renderTextureCount;
			List<SourcesItem> list2;
			if (isUsingMultipleBuffer)
			{
				if ((uint)renderTextureIndex >> 31 << 31 != 0 || renderTextureCount <= renderTextureIndex)
				{
					return;
				}
				RenderTexture[] renderTextures = _renderTextures;
				if (renderTextures == null)
				{
					RefreshRenderTextures();
					renderTextures = _renderTextures;
				}
				buffer.SetRenderTarget(renderTextures[renderTextureIndex]);
				buffer.ClearRenderTarget(clearDepth: false, clearColor: true, default);
				list2 = Sources;
			}
			else
			{
				if (renderTextureCount >= 1)
				{
					return;
				}
				buffer.SetRenderTarget(RenderTexture);
				buffer.ClearRenderTarget(clearDepth: false, clearColor: true, default);
				list2 = Sources;
			}
			for (int num = 0; num < list2.Count; num++)
			{
				list2[num].Source.AddToCommandBuffer(buffer, isUsingMultipleBuffer, renderTextureIndex);
				list2 = Sources;
			}
		}

		public void SetTileManually(int tileCount)
		{
			TilePool = new CubismMaskTilePool(-1, 4, _renderTextureCount);
			CubismMaskTilePool cubismMaskTilePool = TilePool;
			cubismMaskTilePool.UsedMaskCount = tileCount;
			cubismMaskTilePool.ResetTiles();
		}

		public void RenderManually(CommandBuffer commandBuffer, CubismMaskController cubismMaskController, int renderTextureIndex, int tileCount)
		{
			CubismMaskTile[] tilesCache = _tilesCache;
			if (tilesCache == null || tilesCache.Length != tileCount)
			{
				_tilesCache = TilePool.AcquireTiles(tileCount);
				CubismMaskTilePool cubismMaskTilePool = TilePool;
				tilesCache = _tilesCache;
				cubismMaskTilePool.UsedMaskCount = tileCount;
			}
			((ICubismMaskTextureCommandSource)cubismMaskController).SetTiles(tilesCache);
			RenderTexture[] renderTextures = _renderTextures;
			if (renderTextures == null)
			{
				RefreshRenderTextures();
				renderTextures = _renderTextures;
			}
			commandBuffer.SetRenderTarget(renderTextures[renderTextureIndex]);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, default);
			((ICubismMaskCommandSource)cubismMaskController).AddToCommandBuffer(commandBuffer, true, renderTextureIndex);
			Graphics.ExecuteCommandBuffer(commandBuffer);
		}
	}
}
