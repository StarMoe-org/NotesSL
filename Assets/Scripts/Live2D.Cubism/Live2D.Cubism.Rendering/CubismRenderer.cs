using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	public sealed class CubismRenderer : MonoBehaviour
	{
		internal struct SwapInfo
		{
			public bool NewVertexPositions { get; set; }

			public bool NewVertexColors { get; set; }

			public bool DidBecomeVisible { get; set; }

			public bool DidBecomeInvisible { get; set; }

			public bool NewRenderOrder { get; set; }
		}

		[SerializeField]
		[HideInInspector]
		private int _localSortingOrder;

		[SerializeField]
		[HideInInspector]
		private Color _color = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenDrawableMultiplyColors;

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenDrawableScreenColors;

		[SerializeField]
		[HideInInspector]
		private Color _multiplyColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private Color _cachedDrawableMultiplyColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[SerializeField]
		[HideInInspector]
		private Color _screenColor = default;

		private Color _cachedDrawableScreenColor = default;

		[SerializeField]
		[HideInInspector]
		private Texture2D _mainTexture;

		[SerializeField]
		[HideInInspector]
		private Texture2D _normalMap;

		[SerializeField]
		[HideInInspector]
		private Texture2D _multiplyTexture;

		[NonSerialized]
		private MeshFilter _meshFilter;

		[NonSerialized]
		private MeshRenderer _meshRenderer;

		[SerializeField]
		[HideInInspector]
		private CubismSortingMode _sortingMode;

		[SerializeField]
		[HideInInspector]
		private int _sortingOrder;

		[SerializeField]
		[HideInInspector]
		internal int _renderOrder;

		[SerializeField]
		[HideInInspector]
		private float _depthOffset = 1E-05f;

		[SerializeField]
		[HideInInspector]
		private float _opacity;

		private bool _isMeshRendererEnabled;

		private SwapInfo _LastSwap;

		internal SwapInfo _ThisSwap;

		private static MaterialPropertyBlock _sharedPropertyBlock;

		public static readonly int LightingEnabledId = Shader.PropertyToID("_LightingEnabled");

		public static readonly int RimLightingEnabledId = Shader.PropertyToID("_RimLightingEnabled");

		public static readonly int RimIntensityId = Shader.PropertyToID("_RimIntensity");

		public static readonly int RimSmoothId = Shader.PropertyToID("_RimSmooth");

		public static readonly int ShadowIntensityId = Shader.PropertyToID("_ShadowIntensity");

		public bool OverwriteFlagForDrawableMultiplyColors
		{
			get
			{
				return _isOverriddenDrawableMultiplyColors;
			}
			set
			{
				_isOverriddenDrawableMultiplyColors = value;
			}
		}

		public bool LastIsUseUserMultiplyColor { get; set; }

		public bool OverwriteFlagForDrawableScreenColors
		{
			get
			{
				return _isOverriddenDrawableScreenColors;
			}
			set
			{
				_isOverriddenDrawableScreenColors = value;
			}
		}

		public bool LastIsUseUserScreenColors { get; set; }

		public Color MultiplyColor
		{
			get
			{
				float r;
				float g;
				float b;
				float a;
				if (!_isOverriddenDrawableMultiplyColors && !RenderController.OverwriteFlagForModelMultiplyColors)
				{
					r = _cachedDrawableMultiplyColor.r;
					g = _cachedDrawableMultiplyColor.g;
					b = _cachedDrawableMultiplyColor.b;
					a = _cachedDrawableMultiplyColor.a;
				}
				else
				{
					r = _multiplyColor.r;
					g = _multiplyColor.g;
					b = _multiplyColor.b;
					a = _multiplyColor.a;
				}
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
			set
			{
				float r = _multiplyColor.r;
				float g = _multiplyColor.g;
				float b = _multiplyColor.b;
				float a = _multiplyColor.a;
				if (!((value.a - a) * (value.a - a) + ((value.b - b) * (value.b - b) + ((value.r - r) * (value.r - r) + (value.g - g) * (value.g - g))) < 9.9999994E-11f))
				{
					_multiplyColor = value;
				}
			}
		}

		public Color LastMultiplyColor { get; set; }

		public Color ScreenColor
		{
			get
			{
				float r;
				float g;
				float b;
				float a;
				if (!_isOverriddenDrawableScreenColors && !RenderController.OverwriteFlagForModelScreenColors)
				{
					r = _cachedDrawableScreenColor.r;
					g = _cachedDrawableScreenColor.g;
					b = _cachedDrawableScreenColor.b;
					a = _cachedDrawableScreenColor.a;
				}
				else
				{
					r = _screenColor.r;
					g = _screenColor.g;
					b = _screenColor.b;
					a = _screenColor.a;
				}
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
			set
			{
				float r = _screenColor.r;
				float g = _screenColor.g;
				float b = _screenColor.b;
				float a = _screenColor.a;
				if (!((value.a - a) * (value.a - a) + ((value.b - b) * (value.b - b) + ((value.r - r) * (value.r - r) + (value.g - g) * (value.g - g))) < 9.9999994E-11f))
				{
					_screenColor = value;
				}
			}
		}

		public Color LastScreenColor { get; set; }

		public Material Material
		{
			get
			{
				TryInitializeMeshRenderer();
				return _meshRenderer.material;
			}
			set
			{
				TryInitializeMeshRenderer();
				_meshRenderer.material = value;
			}
		}

		public Texture2D MainTexture
		{
			get
			{
				return _mainTexture;
			}
			set
			{
				if (!(value == _mainTexture) || !(_mainTexture != null))
				{
					_mainTexture = ((!(value != null)) ? Texture2D.whiteTexture : value);
					ApplyMainTexture();
				}
			}
		}

		private Mesh[] Meshes { get; set; }

		private int FrontMesh { get; set; }

		private int BackMesh { get; set; }

		public Mesh Mesh => Meshes[FrontMesh];

		public MeshRenderer MeshRenderer
		{
			get
			{
				TryInitializeMeshRenderer();
				return _meshRenderer;
			}
		}

		private CubismDrawable Drawable { get; set; }

		private CubismRenderController RenderController { get; set; }

		public bool IsMaskSource { get; set; }

		private Color[] VertexColors { get; set; }

		private static MaterialPropertyBlock SharedPropertyBlock
		{
			get
			{
				if (_sharedPropertyBlock == null)
				{
					_sharedPropertyBlock = new MaterialPropertyBlock();
				}
				return _sharedPropertyBlock;
			}
		}

		public int AppliedSortingOrder { get; private set; }

		public void EnableLighting()
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(LightingEnabledId, 1f);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void DisableLighting()
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(LightingEnabledId, 0f);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void EnableRimLighting()
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(RimLightingEnabledId, 1f);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void DisableRimLighting()
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(RimLightingEnabledId, 0f);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void SetRimIntensity(float intensity)
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(RimIntensityId, intensity);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void SetRimSmoothness(float intensity)
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(RimSmoothId, intensity);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void SetShadowIntensity(float intensity)
		{
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(sharedPropertyBlock);
			sharedPropertyBlock.SetFloat(ShadowIntensityId, intensity);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(sharedPropertyBlock);
		}

		public void SwapMeshes()
		{
			if (!_isMeshRendererEnabled)
			{
				SwapInfo thisSwap = _ThisSwap;
				bool newVertexPositions = ((SwapInfo)_ThisSwap).NewVertexPositions;
				bool newVertexColors = ((SwapInfo)_ThisSwap).NewVertexColors;
				bool didBecomeVisible = ((SwapInfo)_ThisSwap).DidBecomeVisible;
				bool didBecomeInvisible = ((SwapInfo)_ThisSwap).DidBecomeInvisible;
				if ((didBecomeVisible ? 1uL : 0uL) << 16 == 0L && !IsMaskSource)
				{
					_LastSwap = thisSwap;
					_ThisSwap.NewRenderOrder = false;
					_ThisSwap.NewVertexPositions = false;
					_ThisSwap.NewVertexColors = false;
					_ThisSwap.DidBecomeVisible = false;
					_ThisSwap.DidBecomeInvisible = false;
					return;
				}
			}
			int num = FrontMesh;
			Mesh[] array = Meshes;
			FrontMesh = ((num == 0L) ? 1 : 0) & 1;
			BackMesh = num;
			if ((uint)(((num == 0L) ? 1 : 0) & 1) >= (uint)array.Length)
			{
				throw new IndexOutOfRangeException();
			}
			Mesh mesh = array[num];
			if (mesh is null)
			{
				throw new NullReferenceException();
			}
			Color[] colors = VertexColors;
			Mesh mesh2 = array[(uint)(((num == 0) ? 1 : 0) & 1)];
			mesh.colors = colors;
			MeshFilter meshFilter = _meshFilter;
			SwapInfo thisSwap2 = _ThisSwap;
			_ThisSwap.NewVertexPositions = false;
			_ThisSwap.NewVertexColors = false;
			_ThisSwap.DidBecomeVisible = false;
			_ThisSwap.DidBecomeInvisible = false;
			_LastSwap = thisSwap2;
			_ThisSwap.NewRenderOrder = false;
			meshFilter.mesh = mesh2;
		}

		public void UpdateVisibility()
		{
			bool newVertexPositions = ((SwapInfo)_LastSwap).NewVertexPositions;
			bool newVertexColors = ((SwapInfo)_LastSwap).NewVertexColors;
			bool didBecomeVisible = ((SwapInfo)_LastSwap).DidBecomeVisible;
			bool didBecomeInvisible = ((SwapInfo)_LastSwap).DidBecomeInvisible;
			bool isMeshRendererEnabled;
			if ((didBecomeVisible ? 1uL : 0uL) << 16 != 0L)
			{
				TryInitializeMeshRenderer();
				_meshRenderer.enabled = true;
				isMeshRendererEnabled = true;
			}
			else
			{
				if ((didBecomeInvisible ? 1uL : 0uL) << 24 == 0L)
				{
					return;
				}
				TryInitializeMeshRenderer();
				_meshRenderer.enabled = false;
				isMeshRendererEnabled = false;
			}
			_isMeshRendererEnabled = isMeshRendererEnabled;
			bool newRenderOrder = ((SwapInfo)_LastSwap).NewRenderOrder;
			bool newVertexPositions2 = ((SwapInfo)_LastSwap).NewVertexPositions;
			bool newVertexColors2 = ((SwapInfo)_LastSwap).NewVertexColors;
			bool didBecomeVisible2 = ((SwapInfo)_LastSwap).DidBecomeVisible;
			bool didBecomeInvisible2 = ((SwapInfo)_LastSwap).DidBecomeInvisible;
			_LastSwap.NewVertexPositions = newVertexPositions2;
			_LastSwap.NewVertexColors = newVertexColors2;
			_LastSwap.DidBecomeVisible = false;
			_LastSwap.DidBecomeInvisible = false;
			_LastSwap.NewRenderOrder = newRenderOrder;
		}

		public void UpdateRenderOrder()
		{
			bool newVertexPositions;
			bool newVertexColors;
			bool didBecomeVisible;
			bool didBecomeInvisible;
			if (!((SwapInfo)_LastSwap).NewRenderOrder)
			{
				newVertexPositions = ((SwapInfo)_LastSwap).NewVertexPositions;
				newVertexColors = ((SwapInfo)_LastSwap).NewVertexColors;
				didBecomeVisible = ((SwapInfo)_LastSwap).DidBecomeVisible;
				didBecomeInvisible = ((SwapInfo)_LastSwap).DidBecomeInvisible;
			}
			else
			{
				ApplySorting();
				newVertexPositions = ((SwapInfo)_LastSwap).NewVertexPositions;
				newVertexColors = ((SwapInfo)_LastSwap).NewVertexColors;
				didBecomeVisible = ((SwapInfo)_LastSwap).DidBecomeVisible;
				didBecomeInvisible = ((SwapInfo)_LastSwap).DidBecomeInvisible;
			}
			_LastSwap.NewVertexPositions = newVertexPositions;
			_LastSwap.NewVertexColors = newVertexColors;
			_LastSwap.DidBecomeVisible = didBecomeVisible;
			_LastSwap.DidBecomeInvisible = didBecomeInvisible;
			_LastSwap.NewRenderOrder = false;
		}

		internal void OnControllerSortingModeDidChange(CubismSortingMode newSortingMode)
		{
			_sortingMode = newSortingMode;
			ApplySorting();
		}

		internal void OnControllerSortingOrderDidChange(int newSortingOrder)
		{
			_sortingOrder = newSortingOrder;
			ApplySorting();
		}

		internal void OnDrawableOpacityDidChange(float newOpacity)
		{
			_opacity = newOpacity;
			ApplyVertexColors();
		}

		internal void OnDrawableVertexPositionsDidChange(Vector3[] newVertexPositions)
		{
			if (_isMeshRendererEnabled || ((SwapInfo)_ThisSwap).DidBecomeVisible || IsMaskSource)
			{
				Mesh mesh = Mesh;
				mesh.vertices = newVertexPositions;
				mesh.RecalculateBounds();
				bool newVertexColors = ((SwapInfo)_ThisSwap).NewVertexColors;
				bool didBecomeVisible = ((SwapInfo)_ThisSwap).DidBecomeVisible;
				bool didBecomeInvisible = ((SwapInfo)_ThisSwap).DidBecomeInvisible;
				bool newRenderOrder = ((SwapInfo)_ThisSwap).NewRenderOrder;
				_ThisSwap.NewVertexPositions = true;
				_ThisSwap.NewVertexColors = newVertexColors;
				_ThisSwap.DidBecomeVisible = didBecomeVisible;
				_ThisSwap.DidBecomeInvisible = didBecomeInvisible;
				_ThisSwap.NewRenderOrder = newRenderOrder;
			}
		}

		internal void OnDrawableVisiblityDidChange(bool newVisibility)
		{
			bool newVertexPositions = ((SwapInfo)_ThisSwap).NewVertexPositions;
			bool newVertexColors = ((SwapInfo)_ThisSwap).NewVertexColors;
			bool didBecomeVisible = ((SwapInfo)_ThisSwap).DidBecomeVisible;
			bool didBecomeInvisible = ((SwapInfo)_ThisSwap).DidBecomeInvisible;
			_ThisSwap.NewVertexPositions = (byte)(sbyte)((byte)(sbyte)((newVertexPositions ? 1 : 0) & (int)(byte)(((!newVisibility) ? (-4278190081L) : (-16711681L)) & 0xFFL)) | (byte)(((!newVisibility) ? 16777216L : 65536L) & 0xFFL)) != 0;
			_ThisSwap.NewVertexColors = (byte)(sbyte)((byte)(sbyte)((newVertexColors ? 1 : 0) & (int)(byte)(((ulong)((!newVisibility) ? (-4278190081L) : (-16711681L)) >> 8) & 0xFFL)) | (byte)(((ulong)((!newVisibility) ? 16777216L : 65536L) >> 8) & 0xFFL)) != 0;
			_ThisSwap.DidBecomeVisible = (byte)(sbyte)((byte)(sbyte)((didBecomeVisible ? 1 : 0) & (int)(byte)(((ulong)((!newVisibility) ? (-4278190081L) : (-16711681L)) >> 16) & 0xFFL)) | (byte)(((ulong)((!newVisibility) ? 16777216L : 65536L) >> 16) & 0xFFL)) != 0;
			_ThisSwap.DidBecomeInvisible = (byte)(sbyte)((byte)(sbyte)((didBecomeInvisible ? 1 : 0) & (int)(byte)(((ulong)((!newVisibility) ? (-4278190081L) : (-16711681L)) >> 24) & 0xFFL)) | (byte)(((ulong)((!newVisibility) ? 16777216L : 65536L) >> 24) & 0xFFL)) != 0;
		}

		internal void OnMaskPropertiesDidChange(CubismMaskProperties newMaskProperties)
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			CubismMaskTexture texture = newMaskProperties.Texture;
			int renderTextureCount = texture.RenderTextureCount;
			int renderTextureIndex = newMaskProperties.Tile.RenderTextureIndex;
			if (renderTextureCount >= 1)
			{
				if (renderTextureIndex >= texture.RenderTextures.Length)
				{
					Debug.LogError("An invalid value has been entered for `newMaskProperties.Tile.RenderTextureIndex`.\n" + $"[Details] newMaskProperties.Tile.RenderTextureIndex: {renderTextureIndex}, newMaskProperties.Texture.RenderTextureCount: {newMaskProperties.Texture.RenderTextureCount}");
					return;
				}
				texture = newMaskProperties.Texture;
			}
			RenderTexture value = (RenderTexture)((texture.RenderTextureCount <= 0) ? ((Texture)texture) : texture.RenderTextures[renderTextureIndex]);
			SharedPropertyBlock.SetTexture(CubismShaderVariables.MaskTexture, value);
			MaterialPropertyBlock sharedPropertyBlock = SharedPropertyBlock;
			float row = newMaskProperties.Tile.Row;
			float size = newMaskProperties.Tile.Size;
			float channel = newMaskProperties.Tile.Channel;
			float column = newMaskProperties.Tile.Column;
			sharedPropertyBlock.SetVector(CubismShaderVariables.MaskTile, new Vector4
			{
				x = channel,
				y = column,
				z = row,
				w = size
			});
			MaterialPropertyBlock sharedPropertyBlock2 = SharedPropertyBlock;
			float x = newMaskProperties.Transform.Offset.x;
			float y = newMaskProperties.Transform.Offset.y;
			float scale = newMaskProperties.Transform.Scale;
			int maskTransform = CubismShaderVariables.MaskTransform;
			int uniqueId = CubismMaskTransform.UniqueId;
			sharedPropertyBlock2.SetVector(maskTransform, new Vector4
			{
				x = x,
				y = y,
				z = scale,
				w = uniqueId
			});
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		internal void OnModelOpacityDidChange(float newModelOpacity)
		{
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetFloat(CubismShaderVariables.ModelOpacity, newModelOpacity);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		private void ApplyMainTexture()
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetTexture(CubismShaderVariables.MainTexture, _mainTexture);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		private void ApplyNormalMap()
		{
			if (!(_normalMap == null))
			{
				TryInitializeMeshRenderer();
				_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
				SharedPropertyBlock.SetTexture(CubismShaderVariables.NormalMap, _normalMap);
				TryInitializeMeshRenderer();
				_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
			}
		}

		private void ApplySorting()
		{
			CubismSortingMode sortingMode = _sortingMode;
			Transform transform;
			float x;
			float y;
			float z;
			if ((uint)sortingMode >= 2u)
			{
				int sortingOrder = _sortingOrder;
				int renderOrder = _renderOrder;
				int localSortingOrder = _localSortingOrder;
				AppliedSortingOrder = ((sortingMode != CubismSortingMode.BackToFrontOrder) ? (-(localSortingOrder + renderOrder)) : (localSortingOrder + renderOrder)) + sortingOrder;
				TryInitializeMeshRenderer();
				_meshRenderer.sortingOrder = AppliedSortingOrder;
				transform = base.transform;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			}
			else
			{
				float depthOffset = _depthOffset;
				int sortingOrder2 = _sortingOrder;
				AppliedSortingOrder = _localSortingOrder + sortingOrder2;
				TryInitializeMeshRenderer();
				_meshRenderer.sortingOrder = AppliedSortingOrder;
				transform = base.transform;
				int renderOrder2 = _renderOrder;
				z = ((sortingMode != CubismSortingMode.BackToFrontZ) ? depthOffset : (-depthOffset)) * (float)renderOrder2;
				y = 0f;
				x = 0f;
			}
			transform.localPosition = new Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void ApplyVertexColors()
		{
			Color[] array = VertexColors;
			int num = array.Length;
			if (num >= 1)
			{
				float a = _color.a;
				float opacity = _opacity;
				float r = _color.r;
				float g = _color.g;
				float b = _color.b;
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2] = new Color
					{
						r = r,
						g = g,
						b = b,
						a = a * opacity
					};
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			bool newRenderOrder = ((SwapInfo)_ThisSwap).NewRenderOrder;
			bool newVertexPositions = ((SwapInfo)_ThisSwap).NewVertexPositions;
			bool newVertexColors = ((SwapInfo)_ThisSwap).NewVertexColors;
			bool didBecomeVisible = ((SwapInfo)_ThisSwap).DidBecomeVisible;
			bool didBecomeInvisible = ((SwapInfo)_ThisSwap).DidBecomeInvisible;
			_ThisSwap.NewVertexPositions = newVertexPositions;
			_ThisSwap.NewVertexColors = (byte)(sbyte)((byte)((newVertexColors ? 1 : 0) & 1) | (byte)1) != 0;
			_ThisSwap.DidBecomeVisible = didBecomeVisible;
			_ThisSwap.DidBecomeInvisible = didBecomeInvisible;
			_ThisSwap.NewRenderOrder = newRenderOrder;
		}

		public void ApplyMultiplyColor()
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetColor(CubismShaderVariables.MultiplyColor, MultiplyColor);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		public void ApplyMultiplyColor(Color color)
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetColor(CubismShaderVariables.MultiplyColor, color);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		private void TryInitializeMultiplyColor()
		{
			CubismDrawable cubismDrawable = Drawable;
			LastIsUseUserMultiplyColor = false;
			_cachedDrawableMultiplyColor = cubismDrawable.MultiplyColor;
			LastMultiplyColor = MultiplyColor;
			ApplyMultiplyColor();
		}

		internal void RefreshMultiplyColorCache()
		{
			_cachedDrawableMultiplyColor = Drawable.MultiplyColor;
		}

		public void ApplyScreenColor()
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetColor(CubismShaderVariables.ScreenColor, ScreenColor);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		public void ApplyScreenColor(Color color)
		{
			TryInitializeMeshRenderer();
			_meshRenderer.GetPropertyBlock(SharedPropertyBlock);
			SharedPropertyBlock.SetColor(CubismShaderVariables.ScreenColor, color);
			TryInitializeMeshRenderer();
			_meshRenderer.SetPropertyBlock(SharedPropertyBlock);
		}

		private void TryInitializeScreenColor()
		{
			CubismDrawable cubismDrawable = Drawable;
			LastIsUseUserScreenColors = false;
			_cachedDrawableScreenColor = cubismDrawable.ScreenColor;
			LastScreenColor = ScreenColor;
			ApplyScreenColor();
		}

		internal void RefreshScreenColorCache()
		{
			_cachedDrawableScreenColor = Drawable.ScreenColor;
		}

		private void TryInitializeMeshRenderer()
		{
			if (_meshRenderer == null)
			{
				_meshRenderer = GetComponent<MeshRenderer>();
				if (_meshRenderer == null)
				{
					_meshRenderer = gameObject.AddComponent<MeshRenderer>();
					_meshRenderer.hideFlags = HideFlags.HideInInspector;
					_meshRenderer.receiveShadows = false;
					_meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					_meshRenderer.lightProbeUsage = LightProbeUsage.BlendProbes;
				}
			}
		}

		private void TryInitializeMeshFilter()
		{
			if (_meshFilter == null)
			{
				_meshFilter = GetComponent<MeshFilter>();
				if (_meshFilter == null)
				{
					_meshFilter = gameObject.AddComponent<MeshFilter>();
					_meshFilter.hideFlags = HideFlags.HideInInspector;
				}
			}
		}

		private void TryInitializeMesh()
		{
			if (Meshes != null)
			{
				if (Mesh.vertexCount > 0)
				{
					return;
				}
				if (Meshes == null)
				{
					Meshes = new Mesh[2];
				}
			}
			else
			{
				Meshes = new Mesh[2];
			}
			long num = 0L;
			bool flag = true;
			while (true)
			{
				Mesh mesh = new Mesh();
				mesh.name = Drawable.name;
				mesh.vertices = Drawable.VertexPositions;
				mesh.uv = Drawable.VertexUvs;
				mesh.triangles = Drawable.Indices;
				mesh.MarkDynamic();
				mesh.RecalculateBounds();
				Meshes[(nint)num] = mesh;
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
		}

		private void TryInitializeVertexColor()
		{
			VertexColors = new Color[Mesh.vertexCount];
			Color[] array = VertexColors;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num2] = _color;
				array = VertexColors;
				int num4 = array.Length;
				float opacity = _opacity;
				float a = array[(nint)num2].a;
				array[(nint)num2].a = a * opacity;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void TryInitializeMainTexture()
		{
			if (_mainTexture == null)
			{
				MainTexture = null;
			}
			ApplyMainTexture();
		}

		public void TryInitialize(CubismRenderController renderController)
		{
			Drawable = GetComponent<CubismDrawable>();
			RenderController = renderController;
			TryInitializeMeshRenderer();
			TryInitializeMeshFilter();
			TryInitializeMesh();
			TryInitializeVertexColor();
			TryInitializeMainTexture();
			ApplyNormalMap();
			TryInitializeMultiplyColor();
			TryInitializeScreenColor();
			TryInitializeMeshRenderer();
			_isMeshRendererEnabled = _meshRenderer.enabled;
			ApplySorting();
		}

		private void OnDestroy()
		{
			Mesh[] array = Meshes;
			if (array != null)
			{
				for (long num = 0L; num < array.Length; num++)
				{
					UnityEngine.Object.DestroyImmediate(array[(nint)num]);
					array = Meshes;
				}
			}
		}
	}
}
