using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2D.Cubism.Rendering
{
	[ExecuteInEditMode]
	[CubismDontMoveOnReimport]
	public sealed class CubismRenderController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		[HideInInspector]
		public float Opacity = 1f;

		[SerializeField]
		[HideInInspector]
		private float _lastOpacity;

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenModelMultiplyColors;

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenModelScreenColors;

		[SerializeField]
		[HideInInspector]
		private Color _modelMultiplyColor;

		[SerializeField]
		[HideInInspector]
		private Color _modelScreenColor;

		[SerializeField]
		[HideInInspector]
		private int _sortingLayerId;

		[SerializeField]
		[HideInInspector]
		private CubismSortingMode _sortingMode;

		[SerializeField]
		[HideInInspector]
		private int _sortingOrder;

		[SerializeField]
		public Camera CameraToFace;

		[SerializeField]
		[HideInInspector]
		private UnityEngine.Object _drawOrderHandler;

		[NonSerialized]
		private ICubismDrawOrderHandler _drawOrderHandlerInterface;

		[SerializeField]
		[HideInInspector]
		private UnityEngine.Object _opacityHandler;

		private ICubismOpacityHandler _opacityHandlerInterface;

		[SerializeField]
		[HideInInspector]
		private UnityEngine.Object _multiplyColorHandler;

		private ICubismBlendColorHandler _multiplyColorHandlerInterface;

		[SerializeField]
		[HideInInspector]
		private UnityEngine.Object _screenColorHandler;

		private ICubismBlendColorHandler _screenColorHandlerInterface;

		[SerializeField]
		[HideInInspector]
		public float _depthOffset = 1E-05f;

		private Transform _drawablesRootTransform;

		[NonSerialized]
		private CubismRenderer[] _renderers;

		private Color[] _newMultiplyColors;

		private Color[] _newScreenColors;

		private bool _isInitialized;

		public bool OverwriteFlagForModelMultiplyColors
		{
			get
			{
				return _isOverriddenModelMultiplyColors;
			}
			set
			{
				_isOverriddenModelMultiplyColors = value;
			}
		}

		public bool OverwriteFlagForModelScreenColors
		{
			get
			{
				return _isOverriddenModelScreenColors;
			}
			set
			{
				_isOverriddenModelScreenColors = value;
			}
		}

		public CubismSortingMode SortingMode
		{
			get
			{
				return _sortingMode;
			}
			set
			{
				if (_sortingMode == value)
				{
					return;
				}
				_sortingMode = value;
				Span<CubismRenderer> renderersSpan = RenderersSpan;
				if (renderersSpan.Length < 1)
				{
					return;
				}
				int num = renderersSpan.Length;
				int num2 = 0;
				while (true)
				{
					renderersSpan[num2].OnControllerSortingModeDidChange(_sortingMode);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
		}

		public int SortingOrder
		{
			get
			{
				return _sortingOrder;
			}
			set
			{
				if (_sortingOrder == value)
				{
					return;
				}
				_sortingOrder = value;
				Span<CubismRenderer> renderersSpan = RenderersSpan;
				if (renderersSpan.Length < 1)
				{
					return;
				}
				int num = renderersSpan.Length;
				int num2 = 0;
				while (true)
				{
					renderersSpan[num2].OnControllerSortingOrderDidChange(_sortingOrder);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
		}

		public UnityEngine.Object DrawOrderHandler
		{
			get
			{
				return _drawOrderHandler;
			}
			set
			{
				_drawOrderHandler = value.ToNullUnlessImplementsInterface<ICubismDrawOrderHandler>();
			}
		}

		private ICubismDrawOrderHandler DrawOrderHandlerInterface
		{
			get
			{
				ICubismDrawOrderHandler drawOrderHandlerInterface = _drawOrderHandlerInterface;
				if (drawOrderHandlerInterface == null)
				{
					_drawOrderHandlerInterface = _drawOrderHandler.GetInterface<ICubismDrawOrderHandler>();
					drawOrderHandlerInterface = _drawOrderHandlerInterface;
				}
				return drawOrderHandlerInterface;
			}
		}

		private ICubismOpacityHandler OpacityHandlerInterface
		{
			get
			{
				ICubismOpacityHandler opacityHandlerInterface = _opacityHandlerInterface;
				if (opacityHandlerInterface == null)
				{
					_opacityHandlerInterface = _opacityHandler.GetInterface<ICubismOpacityHandler>();
					opacityHandlerInterface = _opacityHandlerInterface;
				}
				return opacityHandlerInterface;
			}
		}

		private ICubismBlendColorHandler MultiplyColorHandlerInterface
		{
			get
			{
				ICubismBlendColorHandler multiplyColorHandlerInterface = _multiplyColorHandlerInterface;
				if (multiplyColorHandlerInterface == null)
				{
					_multiplyColorHandlerInterface = _multiplyColorHandler?.GetInterface<ICubismBlendColorHandler>();
					multiplyColorHandlerInterface = _multiplyColorHandlerInterface;
				}
				return multiplyColorHandlerInterface;
			}
		}

		private ICubismBlendColorHandler ScreenColorHandlerInterface
		{
			get
			{
				ICubismBlendColorHandler screenColorHandlerInterface = _screenColorHandlerInterface;
				if (screenColorHandlerInterface == null)
				{
					_screenColorHandlerInterface = _screenColorHandler?.GetInterface<ICubismBlendColorHandler>();
					screenColorHandlerInterface = _screenColorHandlerInterface;
				}
				return screenColorHandlerInterface;
			}
		}

		private Transform DrawablesRootTransform
		{
			get
			{
				if (_drawablesRootTransform == null)
				{
					_drawablesRootTransform = this.FindCubismModel().Drawables[0].transform.parent;
				}
				return _drawablesRootTransform;
			}
		}

		public CubismRenderer[] Renderers
		{
			get
			{
				CubismRenderer[] renderers = _renderers;
				if (renderers == null)
				{
					_renderers = this.FindCubismModel().Drawables.GetComponentsMany<CubismRenderer>();
					renderers = _renderers;
				}
				return renderers;
			}
			private set
			{
				_renderers = value;
			}
		}

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismRenderController;

		private Span<CubismRenderer> RenderersSpan => Renderers.AsSpan();

		public void TryInitializeRenderers()
		{
			CubismRenderer[] array = Renderers;
			int num;
			if (array != null)
			{
				num = array.Length;
				if (num != 0)
				{
					goto IL_00be;
				}
			}
			array = (_renderers = this.FindCubismModel().Drawables.AddComponentEach<CubismRenderer>());
			if (array == null)
			{
				return;
			}
			num = array.Length;
			if (num == 0)
			{
				return;
			}
			IL_00be:
			uint num2;
			if (num < 1)
			{
				num2 = (uint)num;
			}
			else
			{
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					if ((uint)num3 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num4].TryInitialize(this);
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num3++;
					num4++;
				}
				num2 = (uint)num;
			}
			if (num2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			_sortingLayerId = array[0].MeshRenderer.sortingLayerID;
			_isInitialized = true;
		}

		private void UpdateOpacity()
		{
			float opacity = Opacity;
			float lastOpacity = _lastOpacity;
			float epsilon = Mathf.Epsilon;
			if (Math.Abs(opacity - lastOpacity) < epsilon)
			{
				return;
			}
			Opacity = ((opacity < 0f) ? 0f : ((!(opacity > 1f)) ? opacity : 1f));
			_lastOpacity = ((opacity < 0f) ? 0f : ((!(opacity > 1f)) ? opacity : 1f));
			if ((OpacityHandlerInterface == null || Opacity > 1f - Mathf.Epsilon) && Renderers != null)
			{
				Span<CubismRenderer> renderersSpan = RenderersSpan;
				if (renderersSpan.Length >= 1)
				{
					int num = renderersSpan.Length;
					int num2 = 0;
					while (true)
					{
						renderersSpan[num2].OnModelOpacityDidChange(Opacity);
						if (num == 1)
						{
							break;
						}
						num2++;
						num += -1;
					}
				}
			}
			if (OpacityHandlerInterface != null)
			{
				OpacityHandlerInterface.OnOpacityDidChange(this, Opacity);
			}
		}

		private void UpdateBlendColors()
		{
			if (Renderers == null)
			{
				return;
			}
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (_newMultiplyColors == null)
			{
				_newMultiplyColors = new Color[renderersSpan.Length];
			}
			if (_newScreenColors == null)
			{
				_newScreenColors = new Color[renderersSpan.Length];
			}
			bool flag;
			bool flag2;
			if (renderersSpan.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				flag = false;
				flag2 = false;
				while (true)
				{
					CubismRenderer cubismRenderer = renderersSpan[(int)num];
					int num3;
					bool lastIsUseUserMultiplyColor;
					if (cubismRenderer.OverwriteFlagForDrawableMultiplyColors)
					{
						num3 = 1;
						lastIsUseUserMultiplyColor = true;
					}
					else
					{
						bool isOverriddenModelMultiplyColors = _isOverriddenModelMultiplyColors;
						uint num4 = (isOverriddenModelMultiplyColors ? 1u : 0u) & 1u;
						lastIsUseUserMultiplyColor = isOverriddenModelMultiplyColors;
						num3 = (int)num4;
					}
					Color multiplyColor = cubismRenderer.MultiplyColor;
					float num5 = cubismRenderer.LastMultiplyColor.r;
					Color lastMultiplyColor = cubismRenderer.LastMultiplyColor;
					float num6 = lastMultiplyColor.g;
					bool lastIsUseUserMultiplyColor2 = cubismRenderer.LastIsUseUserMultiplyColor;
					float num7 = lastMultiplyColor.b;
					float a = lastMultiplyColor.a;
					if (num3 != 0)
					{
						if (lastIsUseUserMultiplyColor2)
						{
							if ((a - multiplyColor.a) * (a - multiplyColor.a) + ((num7 - multiplyColor.b) * (num7 - multiplyColor.b) + ((num5 - multiplyColor.r) * (num5 - multiplyColor.r) + (num6 - multiplyColor.g) * (num6 - multiplyColor.g))) < 9.9999994E-11f)
							{
								float r = multiplyColor.r;
								float g = multiplyColor.g;
								float b = multiplyColor.b;
								a = multiplyColor.a;
								num7 = b;
								num6 = g;
								num5 = r;
								goto IL_03d0;
							}
							float r2 = multiplyColor.r;
							float g2 = multiplyColor.g;
							float b2 = multiplyColor.b;
							a = multiplyColor.a;
							num7 = b2;
							num6 = g2;
							num5 = r2;
							goto IL_0376;
						}
					}
					else if (!lastIsUseUserMultiplyColor2)
					{
						goto IL_0421;
					}
					cubismRenderer.MultiplyColor = lastMultiplyColor;
					goto IL_0376;
					IL_0421:
					_newMultiplyColors[(nint)num] = cubismRenderer.MultiplyColor;
					bool overwriteFlagForDrawableScreenColors = cubismRenderer.OverwriteFlagForDrawableScreenColors;
					cubismRenderer.LastIsUseUserMultiplyColor = lastIsUseUserMultiplyColor;
					int num8;
					bool lastIsUseUserScreenColors;
					if (overwriteFlagForDrawableScreenColors)
					{
						num8 = 1;
						lastIsUseUserScreenColors = true;
					}
					else
					{
						bool isOverriddenModelScreenColors = _isOverriddenModelScreenColors;
						uint num9 = (isOverriddenModelScreenColors ? 1u : 0u) & 1u;
						lastIsUseUserScreenColors = isOverriddenModelScreenColors;
						num8 = (int)num9;
					}
					Color screenColor = cubismRenderer.ScreenColor;
					float num10 = cubismRenderer.LastScreenColor.r;
					Color lastScreenColor = cubismRenderer.LastScreenColor;
					float num11 = lastScreenColor.g;
					bool lastIsUseUserScreenColors2 = cubismRenderer.LastIsUseUserScreenColors;
					float num12 = lastScreenColor.b;
					float a2 = lastScreenColor.a;
					if (num8 != 0)
					{
						if (lastIsUseUserScreenColors2)
						{
							if ((a2 - screenColor.a) * (a2 - screenColor.a) + ((num12 - screenColor.b) * (num12 - screenColor.b) + ((num10 - screenColor.r) * (num10 - screenColor.r) + (num11 - screenColor.g) * (num11 - screenColor.g))) < 9.9999994E-11f)
							{
								float r3 = screenColor.r;
								float g3 = screenColor.g;
								float b3 = screenColor.b;
								a2 = screenColor.a;
								num12 = b3;
								num11 = g3;
								num10 = r3;
								goto IL_0707;
							}
							float r4 = screenColor.r;
							float g4 = screenColor.g;
							float b4 = screenColor.b;
							a2 = screenColor.a;
							num12 = b4;
							num11 = g4;
							num10 = r4;
							goto IL_06ad;
						}
					}
					else if (!lastIsUseUserScreenColors2)
					{
						goto IL_0758;
					}
					cubismRenderer.ScreenColor = lastScreenColor;
					goto IL_06ad;
					IL_0376:
					cubismRenderer.ApplyMultiplyColor(new Color
					{
						r = num5,
						g = num6,
						b = num7,
						a = a
					});
					flag = true;
					goto IL_03d0;
					IL_0758:
					_newScreenColors[(nint)num] = cubismRenderer.ScreenColor;
					cubismRenderer.LastIsUseUserScreenColors = lastIsUseUserScreenColors;
					if (renderersSpan.Length == num2 + 1)
					{
						break;
					}
					num++;
					num2++;
					continue;
					IL_03d0:
					cubismRenderer.LastMultiplyColor = new Color
					{
						r = num5,
						g = num6,
						b = num7,
						a = a
					};
					goto IL_0421;
					IL_06ad:
					cubismRenderer.ApplyScreenColor(new Color
					{
						r = num10,
						g = num11,
						b = num12,
						a = a2
					});
					flag2 = true;
					IL_0707:
					cubismRenderer.LastScreenColor = new Color
					{
						r = num10,
						g = num11,
						b = num12,
						a = a2
					};
					goto IL_0758;
				}
			}
			else
			{
				flag = false;
				flag2 = false;
			}
			bool flag3 = _multiplyColorHandler != null;
			if (flag && flag3)
			{
				MultiplyColorHandlerInterface.OnBlendColorDidChange(this, _newMultiplyColors);
			}
			bool flag4 = _screenColorHandler != null;
			if (flag2 && flag4)
			{
				ScreenColorHandlerInterface.OnBlendColorDidChange(this, _newScreenColors);
			}
		}

		public void OnLateUpdate()
		{
			if (enabled)
			{
				UpdateOpacity();
				UpdateBlendColors();
				if (!(CameraToFace == null))
				{
					DrawablesRootTransform.rotation = Quaternion.LookRotation(CameraToFace.transform.forward, Vector3.up);
				}
			}
		}

		public void EnableLighting()
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].EnableLighting();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void DisableLighting()
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].DisableLighting();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void EnableRimLighting()
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].EnableRimLighting();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void DisableRimLighting()
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].DisableRimLighting();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetRimIntensity(float intensity)
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].SetRimIntensity(intensity);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetRimSmoothness(float smooth)
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].SetRimSmoothness(smooth);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetShadowIntensity(float intensity)
		{
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			if (renderersSpan.Length < 1)
			{
				return;
			}
			int num = renderersSpan.Length;
			int num2 = 0;
			while (true)
			{
				renderersSpan[num2].SetShadowIntensity(intensity);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		private void Start()
		{
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
		}

		private void OnEnable()
		{
			if (!(this.FindCubismModel() == null))
			{
				TryInitializeRenderers();
				this.FindCubismModel().OnDynamicDrawableData += OnDynamicDrawableData;
			}
		}

		private void OnDisable()
		{
			if (!(this.FindCubismModel() == null))
			{
				this.FindCubismModel().OnDynamicDrawableData -= OnDynamicDrawableData;
			}
		}

		private void OnDynamicDrawableData(CubismModel sender, CubismDynamicDrawableData[] data)
		{
			Span<CubismDrawable> span = sender.Drawables.AsSpan();
			Span<CubismRenderer> renderersSpan = RenderersSpan;
			Span<CubismDynamicDrawableData> span2 = data.AsSpan();
			ICubismDrawOrderHandler drawOrderHandlerInterface = DrawOrderHandlerInterface;
			if (_newMultiplyColors == null)
			{
				_newMultiplyColors = new Color[renderersSpan.Length];
			}
			Color[] newScreenColors = _newScreenColors;
			if (newScreenColors == null)
			{
				_newScreenColors = new Color[renderersSpan.Length];
				newScreenColors = _newScreenColors;
			}
			Color[] newMultiplyColors = _newMultiplyColors;
			bool flag;
			bool flag2;
			UnityEngine.Object multiplyColorHandler;
			if (span2.Length >= 1)
			{
				long num = 0L;
				flag = false;
				flag2 = false;
				while (true)
				{
					if (num == (uint)renderersSpan.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismRenderer cubismRenderer = renderersSpan[(int)num];
					cubismRenderer.UpdateVisibility();
					cubismRenderer.UpdateRenderOrder();
					bool flag3 = cubismRenderer.OverwriteFlagForDrawableMultiplyColors || _isOverriddenModelMultiplyColors;
					bool flag4 = cubismRenderer.OverwriteFlagForDrawableScreenColors || _isOverriddenModelScreenColors;
					if (span2[(int)num].IsAnyDirty)
					{
						bool flag5 = span2[(int)num].IsVisibilityDirty;
						if (flag5)
						{
							cubismRenderer.OnDrawableVisiblityDidChange(span2[(int)num].IsVisible);
						}
						bool isRenderOrderDirty = span2[(int)num].IsRenderOrderDirty;
						CubismDynamicDrawableData cubismDynamicDrawableData = span2[(int)num];
						if (isRenderOrderDirty)
						{
							int renderOrder = cubismDynamicDrawableData.RenderOrder;
							if (cubismRenderer._renderOrder == renderOrder)
							{
								flag5 = true;
							}
							else
							{
								cubismRenderer._ThisSwap.NewRenderOrder = true;
								cubismDynamicDrawableData = span2[(int)num];
								cubismRenderer._renderOrder = renderOrder;
								flag5 = true;
							}
						}
						if (cubismDynamicDrawableData.IsOpacityDirty)
						{
							cubismRenderer.OnDrawableOpacityDidChange(span2[(int)num].Opacity);
							flag5 = true;
						}
						if (span2[(int)num].AreVertexPositionsDirty)
						{
							cubismRenderer.OnDrawableVertexPositionsDidChange(span2[(int)num].VertexPositions);
						}
						else if (!flag5)
						{
							goto IL_04aa;
						}
						cubismRenderer.SwapMeshes();
						IL_04aa:
						if (drawOrderHandlerInterface != null && span2[(int)num].IsDrawOrderDirty)
						{
							if ((uint)num >= (uint)span.Length)
							{
								throw new IndexOutOfRangeException();
							}
							drawOrderHandlerInterface.OnDrawOrderDidChange(newDrawOrder: span2[(int)num].DrawOrder, controller: this, drawable: span[(int)num]);
						}
						if (span2[(int)num].IsBlendColorDirty)
						{
							if (!flag3)
							{
								cubismRenderer.RefreshMultiplyColorCache();
								cubismRenderer.ApplyMultiplyColor(cubismRenderer.MultiplyColor);
								flag = true;
							}
							if (!flag4)
							{
								cubismRenderer.RefreshScreenColorCache();
								cubismRenderer.ApplyScreenColor(cubismRenderer.ScreenColor);
								flag2 = true;
							}
						}
					}
					newMultiplyColors[(nint)num] = cubismRenderer.MultiplyColor;
					newScreenColors[(nint)num] = cubismRenderer.ScreenColor;
					if (num + 1L == (uint)span2.Length)
					{
						break;
					}
					num++;
				}
				multiplyColorHandler = _multiplyColorHandler;
			}
			else
			{
				multiplyColorHandler = _multiplyColorHandler;
				flag = false;
				flag2 = false;
			}
			bool flag6 = multiplyColorHandler != null;
			if (flag && flag6)
			{
				MultiplyColorHandlerInterface.OnBlendColorDidChange(this, newMultiplyColors);
			}
			bool flag7 = _screenColorHandler != null;
			if (flag2 && flag7)
			{
				ScreenColorHandlerInterface.OnBlendColorDidChange(this, newScreenColors);
			}
		}
	}
}
