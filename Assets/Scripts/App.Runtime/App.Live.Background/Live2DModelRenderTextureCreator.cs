using System;
using System.Collections.Generic;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using Live2DAnimation;
using UnityEngine;
using UnityEngine.Rendering;

namespace App.Live.Background
{
	public sealed class Live2DModelRenderTextureCreator : MonoBehaviour
	{
		private class CharacterRenderData
		{
			public int Index;

			public Live2DCharacterController CharacterController;

			public MeshRenderer MeshRenderer;

			public Material Material;

			public Material OriginalSharedMaterial;

			public int CullingMask;
		}

		[SerializeField]
		private Transform[] _root;

		[SerializeField]
		private Vector2 _renderTextureSize = new Vector2
		{
			x = 2048f,
			y = 2048f
		};

		private static int MainTex = Shader.PropertyToID("_BaseMap");

		private readonly List<CharacterRenderData> _characters = new List<CharacterRenderData>(5);

		private static readonly bool useDynamicResolution = true;

		private Vector2Int _renderTextureInstancedSize;

		[SerializeField]
		private List<RenderTexture> _renderTextures = new List<RenderTexture>(5);

		private int[] _layerMasks;

		private bool _isLowerScaleRenderingEnabled;

		private float _lowerScaleRate = 0.5f;

		[SerializeField]
		private List<CubismMaskTexture> _cubismMaskTextures = new List<CubismMaskTexture>(5);

		private int _maskTextureSizeOverride;

		private readonly List<RenderTexture> _drawTextures = new List<RenderTexture>(5);

		private readonly List<RenderTexture[]> _downscaleSteps = new List<RenderTexture[]>(5);

		private static readonly int AreaDownscaleTaps = Shader.PropertyToID("_AreaDownscaleTaps");

		private static readonly int AreaDownscalePremultiply = Shader.PropertyToID("_AreaDownscalePremultiply");

		private Material _areaDownscaleMaterial;

		private bool _isPremultipliedDownscaleEnabled;

		private bool _isAreaDownscaleEnabled = true;

		private bool _isSupersampleEnabled;

		private readonly List<CubismMaskTexture> _overrideMaskTextures = new List<CubismMaskTexture>(5);

		private CommandBuffer _commandBuffer;

		private readonly HashSet<int> _forceRenderIndices = new HashSet<int>(5);

		private readonly List<DirectCaptureRenderer> _captureRenderer = new List<DirectCaptureRenderer>(5);

		private bool _isForceRenderAllEnabled;

		private float _overrideResolutionScale;

		private readonly List<DirectCaptureDrawOrderHandler> _drawOrderHandlers = new List<DirectCaptureDrawOrderHandler>(5);

		private readonly Queue<CharacterRenderData> _renderQueue = new Queue<CharacterRenderData>();

		private void OnDestroy()
		{
			Release();
			foreach (CubismMaskTexture overrideMaskTexture in _overrideMaskTextures)
			{
				if (overrideMaskTexture != null)
				{
					UnityEngine.Object.Destroy(overrideMaskTexture);
				}
			}
			_overrideMaskTextures.Clear();
		}

		public void Initialize()
		{
			_commandBuffer = new CommandBuffer();
			Release();
			int[] array = new int[5]
			{
				LayerMask.NameToLayer("Camera1"),
				0,
				0,
				0,
				0
			};
			int num = LayerMask.NameToLayer("Camera2");
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = num;
			array[2] = LayerMask.NameToLayer("Camera3");
			int num2 = LayerMask.NameToLayer("Camera4");
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = num2;
			array[4] = LayerMask.NameToLayer("Camera5");
			_layerMasks = array;
			_renderTextures = new List<RenderTexture>(5);
		}

		public void Release()
		{
			foreach (CharacterRenderData character in _characters)
			{
				if (character.MeshRenderer != null && character.OriginalSharedMaterial != null)
				{
					character.MeshRenderer.sharedMaterial = character.OriginalSharedMaterial;
				}
				UnityEngine.Object.Destroy(character.Material);
			}
			_characters.Clear();
			List<RenderTexture> renderTextures = _renderTextures;
			if (renderTextures != null)
			{
				int num = renderTextures.Count;
				if (num + -1 >= 0)
				{
					while (true)
					{
						RenderTexture renderTexture = _renderTextures[num + -1];
						if (!(renderTexture == null))
						{
							renderTexture.Release();
							UnityEngine.Object.Destroy(renderTexture);
						}
						if (num + -1 <= 0)
						{
							break;
						}
						num += -1;
					}
					renderTextures = _renderTextures;
				}
				renderTextures.Clear();
			}
			ReleaseSupersampleTextures();
			if (_areaDownscaleMaterial != null)
			{
				UnityEngine.Object.Destroy(_areaDownscaleMaterial);
				_areaDownscaleMaterial = null;
			}
			foreach (CubismMaskTexture cubismMaskTexture in _cubismMaskTextures)
			{
				cubismMaskTexture.DeleteRenderTexture();
			}
			foreach (CubismMaskTexture overrideMaskTexture in _overrideMaskTextures)
			{
				if (!(overrideMaskTexture == null))
				{
					overrideMaskTexture.DeleteRenderTexture();
				}
			}
			foreach (DirectCaptureRenderer item in _captureRenderer)
			{
				item.Dispose();
			}
			_captureRenderer.Clear();
			foreach (DirectCaptureDrawOrderHandler drawOrderHandler in _drawOrderHandlers)
			{
				if (drawOrderHandler != null)
				{
					UnityEngine.Object.Destroy(drawOrderHandler);
				}
			}
			_drawOrderHandlers.Clear();
			_forceRenderIndices.Clear();
		}

		private CubismMaskTexture ResolveMaskTexture(int index)
		{
			CubismMaskTexture cubismMaskTexture = _cubismMaskTextures[index];
			List<CubismMaskTexture> overrideMaskTextures = _overrideMaskTextures;
			while (overrideMaskTextures.Count <= index)
			{
				overrideMaskTextures.Add(null);
				overrideMaskTextures = _overrideMaskTextures;
			}
			CubismMaskTexture cubismMaskTexture2 = overrideMaskTextures[index];
			if (!(cubismMaskTexture2 == null) || _maskTextureSizeOverride >= 1)
			{
				if (cubismMaskTexture2 == null)
				{
					cubismMaskTexture2 = UnityEngine.Object.Instantiate(cubismMaskTexture);
					cubismMaskTexture2.name = $"CaptureMaskTexture_{index}";
					_overrideMaskTextures[index] = cubismMaskTexture2;
				}
				int num = _maskTextureSizeOverride;
				if (num <= 0)
				{
					num = cubismMaskTexture.Size;
				}
				cubismMaskTexture2.Size = num;
				cubismMaskTexture = cubismMaskTexture2;
			}
			return cubismMaskTexture;
		}

		public void Register(Live2DCharacterController characterController, Transform virtualCamera, MeshRenderer meshRenderer, int index)
		{
			characterController.SetMaskTexture(ResolveMaskTexture(index));
			int num = _layerMasks[index];
			characterController.SetLayer(num);
			CubismRenderController getRenderController = characterController.GetRenderController;
			DirectCaptureRenderer directCaptureRenderer = new DirectCaptureRenderer(virtualCamera, getRenderController);
			DirectCaptureDrawOrderHandler directCaptureDrawOrderHandler = getRenderController.gameObject.AddComponent<DirectCaptureDrawOrderHandler>();
			directCaptureDrawOrderHandler.SetCaptureRenderer(directCaptureRenderer);
			getRenderController.DrawOrderHandler = directCaptureDrawOrderHandler;
			_captureRenderer.Add(directCaptureRenderer);
			_drawOrderHandlers.Add(directCaptureDrawOrderHandler);
			List<CharacterRenderData> characters = _characters;
			CharacterRenderData characterRenderData = new CharacterRenderData();
			characterRenderData.Index = index;
			characterRenderData.CharacterController = characterController;
			characterRenderData.MeshRenderer = meshRenderer;
			characterRenderData.CullingMask = num;
			characterRenderData.OriginalSharedMaterial = meshRenderer.sharedMaterial;
			characterRenderData.Material = new Material(meshRenderer.sharedMaterial);
			characters.Add(characterRenderData);
			meshRenderer.gameObject.SetActive(value: true);
		}

		public void CreateTextures(float liveBackgroundResolutionScale)
		{
			List<CharacterRenderData> characters = _characters;
			float overrideResolutionScale = _overrideResolutionScale;
			for (int num = 0; num < characters.Count; num++)
			{
				CharacterRenderData characterRenderData = characters[num];
				RenderTexture renderTexture = Create(new Vector2
				{
					x = ((!(overrideResolutionScale > 0f)) ? liveBackgroundResolutionScale : overrideResolutionScale),
					y = ((!(overrideResolutionScale > 0f)) ? liveBackgroundResolutionScale : overrideResolutionScale)
				}, num);
				Material material = characterRenderData.Material;
				material.SetTexture(MainTex, renderTexture);
				characterRenderData.MeshRenderer.material = material;
				_renderTextures.Add(renderTexture);
				_captureRenderer[num].Initialize(ResolveDrawTarget(renderTexture, new Vector2
				{
					x = ((!(overrideResolutionScale > 0f)) ? liveBackgroundResolutionScale : overrideResolutionScale),
					y = ((!(overrideResolutionScale > 0f)) ? liveBackgroundResolutionScale : overrideResolutionScale)
				}, num));
				characters = _characters;
			}
			ForceRenderAll();
		}

		private RenderTexture Create(Vector2 live2DResolutionScale, int index, string role = null)
		{
			float x = _renderTextureSize.x;
			float y = _renderTextureSize.y;
			long num;
			if ((float)Math.Floor(live2DResolutionScale.y * y) == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = (float)Math.Floor(live2DResolutionScale.y * y);
				num = (long)((ulong)(uint)((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) << 32);
			}
			uint num3 = (uint)(num & 0xFFFFFFFFL);
			long num4;
			if ((float)Math.Floor(live2DResolutionScale.x * x) == float.PositiveInfinity)
			{
				num4 = 2147483648L;
			}
			else
			{
				float num5 = (float)Math.Floor(live2DResolutionScale.x * x);
				num4 = (uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int x2 = (int)num3 | (int)(num4 & 0xFFFFFFFFL);
			long num6;
			if ((float)Math.Floor(live2DResolutionScale.y * y) == float.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				float num7 = (float)Math.Floor(live2DResolutionScale.y * y);
				num6 = (long)((ulong)(uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) << 32);
			}
			uint num8 = (uint)((ulong)num6 >> 32);
			long num9;
			if ((float)Math.Floor(live2DResolutionScale.x * x) == float.PositiveInfinity)
			{
				num9 = 2147483648L;
			}
			else
			{
				float num10 = (float)Math.Floor(live2DResolutionScale.x * x);
				num9 = (uint)((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			return CreateSized(new Vector2Int(x2, (int)num8 | (int)((ulong)num9 >> 32)), index, role);
		}

		private RenderTexture CreateSized(Vector2Int size, int index, string role)
		{
			_renderTextureInstancedSize = size;
			RenderTexture renderTexture = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
			renderTexture.name = ((role == null) ? $"Live2DModelRenderTextureCreator{index}" : $"Live2DModelRenderTextureCreator{index}_{role}");
			renderTexture.antiAliasing = 1;
			renderTexture.filterMode = FilterMode.Bilinear;
			renderTexture.useDynamicScaleExplicit = useDynamicResolution;
			if (role != null)
			{
				renderTexture.wrapMode = TextureWrapMode.Clamp;
			}
			bool flag = renderTexture.Create();
			return renderTexture;
		}

		private static float ResolveSupersampleScale(float outputLongSideScale)
		{
			if (outputLongSideScale <= 0f)
			{
				return 1f;
			}
			if (outputLongSideScale >= 1f)
			{
				return 1f;
			}
			return 1f / outputLongSideScale;
		}

		private static int ResolveDownscaleStepCount(float supersampleScale, float lastStepScale)
		{
			if (supersampleScale > lastStepScale)
			{
				float num = supersampleScale;
				int num2 = 1;
				while (num * 0.5f > lastStepScale)
				{
					num *= 0.5f;
					num2++;
				}
				return num2 + 1;
			}
			return 1;
		}

		private RenderTexture ResolveDrawTarget(RenderTexture output, Vector2 outputScale, int index)
		{
			List<RenderTexture> drawTextures = _drawTextures;
			while (drawTextures.Count <= index)
			{
				drawTextures.Add(null);
				drawTextures = _drawTextures;
			}
			List<RenderTexture[]> downscaleSteps = _downscaleSteps;
			while (downscaleSteps.Count <= index)
			{
				downscaleSteps.Add(Array.Empty<RenderTexture>());
				downscaleSteps = _downscaleSteps;
			}
			RenderTexture renderTexture;
			if (_isSupersampleEnabled)
			{
				float num = ResolveSupersampleScale((!(outputScale.x > outputScale.y)) ? outputScale.y : outputScale.x);
				if (!(num <= 1f))
				{
					renderTexture = Create(new Vector2
					{
						x = outputScale.x * num,
						y = outputScale.y * num
					}, index, "Draw");
					_drawTextures[index] = renderTexture;
					int num2 = ResolveDownscaleStepCount(num, _isAreaDownscaleEnabled ? 8f : 2f);
					RenderTexture[] array = ((num2 + -1 <= 0) ? Array.Empty<RenderTexture>() : new RenderTexture[num2 + -1]);
					int num3 = renderTexture.width;
					int num4 = renderTexture.height;
					if (num2 + -1 >= 1)
					{
						int num5 = 0;
						long num6 = 0L;
						while (true)
						{
							int y = (int)((uint)((num4 < 0) ? (num4 + 1) : num4) >> 1 << 1) >> 1;
							int x = (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1;
							RenderTexture renderTexture2 = CreateSized(role: $"Down{num5}", size: new Vector2Int(x, y), index: index);
							if (array == null)
							{
								throw new NullReferenceException();
							}
							if (renderTexture2 is not null)
							{
								object obj = renderTexture2;
								if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new ArrayTypeMismatchException();
								}
							}
							int num7 = (int)((uint)((num4 < 0) ? (num4 + 1) : num4) >> 1 << 1) >> 1;
							int num8 = (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1;
							array[(nint)num6] = renderTexture2;
							if ((uint)(num2 + -1) == num6 + 1L)
							{
								break;
							}
							num5++;
							num3 = num8;
							num4 = num7;
							num6++;
						}
						_downscaleSteps[index] = array;
					}
					else
					{
						_downscaleSteps[index] = array;
					}
					return renderTexture;
				}
			}
			_drawTextures[index] = null;
			_downscaleSteps[index] = Array.Empty<RenderTexture>();
			renderTexture = output;
			return renderTexture;
		}

		private void DownscaleToOutput(int index)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return;
			}
			List<RenderTexture> drawTextures = _drawTextures;
			if (drawTextures.Count <= index)
			{
				return;
			}
			RenderTexture renderTexture = drawTextures[index];
			if (renderTexture == null || _renderTextures.Count <= index)
			{
				return;
			}
			RenderTexture[] array = _downscaleSteps[index];
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					Graphics.Blit(renderTexture, array[(nint)num]);
					int num2 = array.Length;
					renderTexture = array[(nint)num];
					if (num + 1L >= num2)
					{
						break;
					}
					num++;
				}
				BlitToOutput(renderTexture, _renderTextures[index]);
			}
			else
			{
				BlitToOutput(renderTexture, _renderTextures[index]);
			}
		}

		private void BlitToOutput(RenderTexture source, RenderTexture output)
		{
			if (_isAreaDownscaleEnabled)
			{
				Material material = ResolveAreaDownscaleMaterial();
				if (material == null)
				{
					Graphics.Blit(source, output);
					return;
				}
				float num = (float)source.width / (float)output.width;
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
				float num9 = (float)source.height / (float)output.height;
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
				int num22;
				if (num5 != double.PositiveInfinity)
				{
					double num17 = num5;
					int num19;
					if (((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0) < 8)
					{
						double num18 = num5;
						num19 = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
					}
					else
					{
						num19 = 8;
					}
					if (num19 > 1)
					{
						double num20 = num5;
						if (((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0) < 8)
						{
							double num21 = num5;
							num22 = ((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0);
						}
						else
						{
							num22 = 8;
						}
					}
					else
					{
						num22 = 1;
					}
				}
				else
				{
					num22 = 1;
				}
				int num23 = num22;
				int num29;
				if (num13 != double.PositiveInfinity)
				{
					double num24 = num13;
					int num26;
					if (((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0) < 8)
					{
						double num25 = num13;
						num26 = ((num25 == num25) ? ((!(num25 < 2147483648.0)) ? int.MaxValue : ((num25 > -2147483648.0) ? ((int)num25) : int.MinValue)) : 0);
					}
					else
					{
						num26 = 8;
					}
					if (num26 > 1)
					{
						double num27 = num13;
						if (((num27 == num27) ? ((!(num27 < 2147483648.0)) ? int.MaxValue : ((num27 > -2147483648.0) ? ((int)num27) : int.MinValue)) : 0) < 8)
						{
							double num28 = num13;
							num29 = ((num28 == num28) ? ((!(num28 < 2147483648.0)) ? int.MaxValue : ((num28 > -2147483648.0) ? ((int)num28) : int.MinValue)) : 0);
						}
						else
						{
							num29 = 8;
						}
					}
					else
					{
						num29 = 1;
					}
				}
				else
				{
					num29 = 1;
				}
				int num30 = num29;
				if ((uint)(num30 | num23) <= 1u)
				{
					Graphics.Blit(source, output);
					return;
				}
				int areaDownscaleTaps = AreaDownscaleTaps;
				int width = source.width;
				int height = source.height;
				material.SetVector(areaDownscaleTaps, new Vector4
				{
					x = num23,
					y = num30,
					z = 1f / (float)width,
					w = 1f / (float)height
				});
				material.SetFloat(AreaDownscalePremultiply, _isPremultipliedDownscaleEnabled ? 1f : 0f);
				Graphics.Blit(source, output, material);
			}
			else
			{
				Graphics.Blit(source, output);
			}
		}

		private Material ResolveAreaDownscaleMaterial()
		{
			if (!(_areaDownscaleMaterial != null))
			{
				Shader shader = Shader.Find("Hidden/App/Live2DCaptureAreaDownscale");
				if (shader == null)
				{
					return null;
				}
				_areaDownscaleMaterial = new Material(shader);
				return _areaDownscaleMaterial;
			}
			return _areaDownscaleMaterial;
		}

		private void ReleaseSupersampleTextures()
		{
			List<RenderTexture> drawTextures = _drawTextures;
			for (int num = 0; num < drawTextures.Count; num++)
			{
				RenderTexture renderTexture = drawTextures[num];
				if (!(renderTexture == null))
				{
					renderTexture.Release();
					UnityEngine.Object.Destroy(renderTexture);
				}
				drawTextures = _drawTextures;
			}
			drawTextures.Clear();
			List<RenderTexture[]> downscaleSteps = _downscaleSteps;
			for (int num2 = 0; num2 < downscaleSteps.Count; num2++)
			{
				RenderTexture[] array = downscaleSteps[num2];
				if (array != null && array.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						if (!(array[(nint)num3] == null))
						{
							array[(nint)num3].Release();
							UnityEngine.Object.Destroy(array[(nint)num3]);
						}
						if (num3 + 1L >= array.Length)
						{
							break;
						}
						num3++;
					}
				}
				downscaleSteps = _downscaleSteps;
			}
			downscaleSteps.Clear();
		}

		private void RenderCharacterOnce(CharacterRenderData characterRenderData)
		{
			List<RenderTexture> drawTextures = _drawTextures;
			int index = characterRenderData.Index;
			((index >= drawTextures.Count) ? _renderTextures : ((drawTextures[index] != null) ? _drawTextures : _renderTextures))[index].ApplyDynamicScale();
			characterRenderData.CharacterController.UpdateMask(_commandBuffer);
			_captureRenderer[index].RenderOnce();
			DownscaleToOutput(index);
		}

		public void EnableLowerScaleRendering(bool isEnable)
		{
			_isLowerScaleRenderingEnabled = isEnable;
			float num = (isEnable ? _lowerScaleRate : 1f);
			ScalableBufferManager.ResizeBuffers(num, num);
		}

		public void ForceRenderAll()
		{
			foreach (CharacterRenderData character in _characters)
			{
				List<RenderTexture> renderTextures = _renderTextures;
				int index = character.Index;
				if (index < renderTextures.Count && index < _captureRenderer.Count)
				{
					RenderCharacterOnce(character);
				}
			}
		}

		public void RequestForceRender(int index)
		{
			_forceRenderIndices.Add(index);
		}

		public void ManualLateUpdate(float deltaTime)
		{
			if (_isForceRenderAllEnabled)
			{
				ForceRenderAll();
			}
			else
			{
				ManualRender();
			}
		}

		private void ManualRender()
		{
			foreach (CharacterRenderData character in _characters)
			{
				Live2DCharacterController characterController = character.CharacterController;
				if (characterController.IsShowing() && (_forceRenderIndices.Remove(character.Index) || characterController.IsScheduled()))
				{
					_renderQueue.Enqueue(character);
				}
			}
			Queue<CharacterRenderData> renderQueue = _renderQueue;
			CharacterRenderData result;
			while (renderQueue.TryDequeue(out result))
			{
				if (_renderTextures.Count > result.Index)
				{
					RenderCharacterOnce(result);
				}
				renderQueue = _renderQueue;
			}
		}
	}
}
