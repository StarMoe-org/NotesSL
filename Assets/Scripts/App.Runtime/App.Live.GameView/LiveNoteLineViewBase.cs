using System;
using System.Collections.Generic;
using Cpp2CS;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public abstract class LiveNoteLineViewBase : LiveViewElementBase
	{
		private static readonly int GradientTexPropertyId = Shader.PropertyToID("_GradientTex");

		private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");

		private MaterialPropertyBlock _materialPropertyBlock;

		private int _currentVertexPoolCount = 100;

		private readonly Vector2[] _currentOffsetValueTop = new Vector2[2];

		private readonly Vector2[] _currentOffsetValueBottom = new Vector2[2];

		[SerializeField]
		private Material _longMaterial;

		private Material _skinMaterial;

		[SerializeField]
		private MeshFilter _meshFilter;

		[SerializeField]
		protected MeshRenderer _meshRenderer;

		[SerializeField]
		private Vector3 _spawnPosition;

		[SerializeField]
		private GameObject[] _judgementGuidePositions;

		[SerializeField]
		private bool _isWireView;

		private readonly Trapezium[] _trapeziumVertexCache = new Trapezium[2];

		private readonly NoteLineTrapezoidCalculator.XReferenceRange[] _xReferenceCaches = new NoteLineTrapezoidCalculator.XReferenceRange[2];

		private Color[] _colors;

		private int _currentMeshCount;

		[SerializeField]
		private Vector2 _fragmentValue;

		[SerializeField]
		private float _slideAlpha = 0.8f;

		private float _alphaScale = 1f;

		private float _widthScale = 1f;

		private float _glowRangeScale = 1f;

		private IReadOnlyLiveNoteJudgementRoot _judgmentRoot;

		protected IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private float _laneWidthUnit;

		private Vector2[] _leftPoint;

		private Mesh _mesh;

		private NoteLineMeshUnitParam[] _meshUnitArray;

		private readonly NoteLineCenterLineBuilder _centerLineBuilder = new NoteLineCenterLineBuilder();

		private Func<float, float> _convertWidthFunc;

		private float _minLineLaneWidth = float.MaxValue;

		private IReadOnlyList<LiveNoteLineViewUnitParam> _unitParamList;

		[SerializeField]
		protected bool _isEnabled = true;

		[SerializeField]
		protected bool _isPressed;

		[SerializeField]
		protected bool _isMissed;

		private Vector2[] _rightPoint;

		private int[] _triangles;

		[SerializeField]
		private Vector2[] _uv;

		[SerializeField]
		private Vector2[] _uvOffsetLeft;

		[SerializeField]
		private Vector2[] _uvOffsetRight;

		[SerializeField]
		private Vector3[] _vertices;

		[SerializeField]
		private Color _slideNoteLinePressColor;

		[SerializeField]
		private Color _slideNoteLineExitColor;

		[SerializeField]
		private float _fadeInProgressRange = 0.01f;

		private static readonly int GradientStatePropertyId = Shader.PropertyToID("_GradientState");

		private float _noteSpeed;

		private float _laneXMin;

		private float _laneXMax;

		private float _laneTopPositionY;

		private Texture2D _gradientTexture;

		private int _lastTimeMs;

		private float _lastGradientState = -1f;

		public virtual LiveNoteLineViewType LineType { get; }

		public bool IsPerformance { get; set; }

		public void SetSlideAlpha(float alpha)
		{
			_slideAlpha = ((!(alpha < 0f)) ? alpha : 0f);
		}

		public void SetAlphaScale(float alphaScale)
		{
			_alphaScale = alphaScale;
		}

		public void SetWidthScale(float widthScale)
		{
			_widthScale = widthScale;
		}

		public void SetGlowRangeScale(float glowRangeScale)
		{
			_glowRangeScale = glowRangeScale;
		}

		public void SetEnable(bool isEnable)
		{
			_isEnabled = isEnable;
		}

		public void SetPress(bool isPress)
		{
			_isPressed = isPress;
		}

		public void SetMissed(bool isMissed)
		{
			_isMissed = isMissed;
		}

		public void SetSkinMaterial(Material material)
		{
			_skinMaterial = material;
		}

		public void SetGradientTexture(Texture2D gradientTexture)
		{
			_gradientTexture = gradientTexture;
		}

		public void Initialize(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed)
		{
			_spawnPosition = spawnPosition;
			_judgmentRoot = judgmentRoot;
			_laneTopPositionY = laneTopPositionY;
			_judgementAreaOffsetSettings = judgementAreaOffsetSettings;
			_noteSpeed = noteSpeed;
			Vector3 noteJudgementPosition = judgmentRoot.GetNoteJudgementPosition(0);
			Vector3 noteJudgementPosition2 = judgmentRoot.GetNoteJudgementPosition(1);
			_laneWidthUnit = Math.Abs(noteJudgementPosition.x - noteJudgementPosition2.x);
			InitializeVertexArray();
			Mesh mesh = new Mesh();
			mesh.name = GetType().Name + "_mesh";
			mesh.vertices = _vertices;
			mesh.uv = _uv;
			mesh.triangles = _triangles;
			_mesh = mesh;
			_mesh.SetColors(_colors);
			_mesh.MarkDynamic();
			_meshFilter.mesh = _mesh;
			_meshUnitArray = new NoteLineMeshUnitParam[77];
			MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
			_currentMeshCount = 0;
			_isEnabled = false;
			_isPressed = false;
			_isMissed = false;
			_lastGradientState = -1f;
			if (materialPropertyBlock == null)
			{
				_materialPropertyBlock = new MaterialPropertyBlock();
			}
			int laneCount = _judgmentRoot.LaneCount;
			Vector3 noteJudgementPosition3 = _judgmentRoot.GetNoteJudgementPosition(0);
			float laneWidthUnit = _laneWidthUnit;
			IReadOnlyLiveNoteJudgementRoot judgmentRoot2 = _judgmentRoot;
			_laneXMin = noteJudgementPosition3.x + laneWidthUnit * -0.5f;
			Vector3 noteJudgementPosition4 = judgmentRoot2.GetNoteJudgementPosition(laneCount + -1);
			float laneWidthUnit2 = _laneWidthUnit;
			_laneXMax = noteJudgementPosition4.x + laneWidthUnit2 * 0.5f;
			OnInitialize(spawnPosition, judgmentRoot, judgementAreaOffsetSettings, noteDisplayTimeOffset, laneTopPositionY, noteSpeed);
		}

		protected virtual void OnInitialize(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed)
		{
		}

		private void OnDestroy()
		{
			DestroyMesh();
		}

		private void DestroyMesh()
		{
			if (_mesh != null)
			{
				_mesh.Clear();
				_meshFilter.sharedMesh = null;
				UnityEngine.Object.Destroy(_mesh);
				_mesh = null;
			}
		}

		public void ApplyNoteLine(IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList)
		{
			_unitParamList = unitParamList;
			_meshRenderer.material = ((!(_skinMaterial != null)) ? _longMaterial : _skinMaterial);
			_minLineLaneWidth = float.MaxValue;
			for (int num = 0; num < unitParamList.Count; num++)
			{
				LiveNoteLineViewUnitParam liveNoteLineViewUnitParam = unitParamList[num];
				float beginLaneWidth = liveNoteLineViewUnitParam.BeginLaneWidth;
				float endLaneWidth = liveNoteLineViewUnitParam.EndLaneWidth;
				float minLineLaneWidth = _minLineLaneWidth;
				_minLineLaneWidth = ((!(minLineLaneWidth < ((!(beginLaneWidth < endLaneWidth)) ? endLaneWidth : beginLaneWidth))) ? ((!(beginLaneWidth < endLaneWidth)) ? endLaneWidth : beginLaneWidth) : minLineLaneWidth);
			}
			OnApplyNoteLine(unitParamList);
			ApplyGradientTexture();
		}

		protected virtual void OnApplyNoteLine(IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList)
		{
		}

		private void ApplyGradientTexture()
		{
			if (!(_meshRenderer == null) && !(_gradientTexture == null))
			{
				MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				if (materialPropertyBlock == null)
				{
					_materialPropertyBlock = new MaterialPropertyBlock();
					materialPropertyBlock = _materialPropertyBlock;
				}
				materialPropertyBlock.SetTexture(GradientTexPropertyId, _gradientTexture);
				Material material = ((!(_skinMaterial != null)) ? _longMaterial : _skinMaterial);
				if (material != null)
				{
					Color color = material.GetColor(ColorPropertyId);
					MaterialPropertyBlock materialPropertyBlock2 = _materialPropertyBlock;
					float alphaScale = _alphaScale;
					materialPropertyBlock2.SetColor(ColorPropertyId, new Color
					{
						r = color.r,
						g = color.g,
						b = color.b,
						a = alphaScale
					});
				}
				_meshRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		public void SetActiveLineView(bool active)
		{
			gameObject.SetActive(active);
		}

		public void UpdateView(int timeMs)
		{
			int currentMeshCount = _currentMeshCount;
			_lastTimeMs = timeMs;
			_currentMeshCount = 0;
			SetupAllMesh(timeMs, ref _currentMeshCount);
			int currentMeshCount2 = _currentMeshCount;
			if (currentMeshCount > currentMeshCount2)
			{
				ClearVertex(currentMeshCount2, currentMeshCount - currentMeshCount2);
			}
			_mesh.vertices = _vertices;
			_mesh.SetColors(_colors);
			_mesh.uv2 = _leftPoint;
			_mesh.uv3 = _rightPoint;
			_mesh.uv4 = _uvOffsetLeft;
			_mesh.uv5 = _uvOffsetRight;
			_meshFilter.mesh = _mesh;
			UpdateGradientState(BitConverter.Int32BitsToSingle((!_isPressed) ? ((!_isMissed) ? 1065353216 : 0) : 1073741824));
			if (_isWireView)
			{
				_meshFilter.sharedMesh.SetIndices(_meshFilter.sharedMesh.GetIndices(0), MeshTopology.LineStrip, 0);
			}
			OnUpdateView(timeMs);
		}

		protected virtual void OnUpdateView(int timeMs)
		{
		}

		protected virtual void UpdateGradientState(float gradientState)
		{
			if (_lastGradientState != gradientState)
			{
				MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				_lastGradientState = gradientState;
				materialPropertyBlock.SetFloat(GradientStatePropertyId, gradientState);
				_meshRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		private void InitializeVertexArray()
		{
			int currentVertexPoolCount = _currentVertexPoolCount;
			_vertices = new Vector3[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			ClearVertex(0, _currentVertexPoolCount);
			_leftPoint = new Vector2[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			_rightPoint = new Vector2[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			_uvOffsetLeft = new Vector2[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			_uvOffsetRight = new Vector2[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			_uv = new Vector2[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			_colors = new Color[(currentVertexPoolCount & 0x1FFFFFFF) << 3];
			int currentVertexPoolCount2 = _currentVertexPoolCount;
			_triangles = new int[(((currentVertexPoolCount2 & 0x7FFFFFFF) + ((currentVertexPoolCount2 & 0xFFFFFFF) << 3)) & 0x7FFFFFFF) << 1];
			if (_currentVertexPoolCount < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			int num3 = 3;
			while (true)
			{
				int num4 = 0;
				int num5 = num * 8;
				bool flag = false;
				long num6 = 0L;
				while (true)
				{
					Vector2[] uv = _uv;
					if ((uint)(num * 8 + num4) >= (uint)uv.Length)
					{
						throw new IndexOutOfRangeException();
					}
					uv[num5] = new Vector2
					{
						y = (flag ? 1 : 0)
					};
					Color[] colors = _colors;
					if ((uint)(num * 8 + num4) >= (uint)colors.Length)
					{
						throw new IndexOutOfRangeException();
					}
					colors[(nint)(num * 8 + (num6 & 0xFFFFFFFFFFFFFFFL))] = new Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					if (num6 + 1L == 8L)
					{
						break;
					}
					int num7 = num4 + 1;
					int num8 = num5 + 1;
					bool flag2 = !flag;
					num6++;
					flag = flag2;
					num5 = num8;
					num4 = num7;
				}
				int[] triangles = _triangles;
				int num9 = -18;
				int num10 = num3;
				long num11 = -18L;
				while (true)
				{
					triangles[num * 18 + num9 + 18] = num10 + -3;
					triangles[num * 18 + num9 + 19] = num10 + -2;
					triangles[num * 18 + num9 + 20] = num10 + -1;
					triangles[num * 18 + num9 + 21] = num10 + -2;
					triangles[num * 18 + num9 + 22] = num10;
					triangles[num * 18 + num9 + 23] = num10 + -1;
					if (num11 + 6L == 0L)
					{
						break;
					}
					num9 += 6;
					num10 += 2;
					num11 += 6L;
				}
				if (num2 + 1L >= _currentVertexPoolCount)
				{
					break;
				}
				num++;
				num2++;
				num3 += 8;
			}
		}

		private void ExpandVertexPool(int requiredCount)
		{
			int currentVertexPoolCount = _currentVertexPoolCount;
			float num = (float)Math.Ceiling((float)currentVertexPoolCount * 1.2f);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			int num5 = ((requiredCount <= num4) ? num4 : requiredCount);
			int num6 = (num5 & 0x1FFFFFFF) << 3;
			Debug.LogWarning($"[NoteLine] VertexPool拡張: {currentVertexPoolCount} → {num5} (required={requiredCount}) ※GCAlloc発生");
			Vector3[] vertices = _vertices;
			_currentVertexPoolCount = num5;
			int length = vertices.Length;
			Vector3[] array = new Vector3[num6];
			Vector2[] array2 = new Vector2[num6];
			Vector2[] array3 = new Vector2[num6];
			Vector2[] array4 = new Vector2[num6];
			Vector2[] array5 = new Vector2[num6];
			Vector2[] array6 = new Vector2[num6];
			Color[] array7 = new Color[num6];
			int[] array8 = new int[(((num5 & 0x7FFFFFFF) + ((num5 & 0xFFFFFFF) << 3)) & 0x7FFFFFFF) << 1];
			Array.Copy(_vertices, array, length);
			Array.Copy(_leftPoint, array2, length);
			Array.Copy(_rightPoint, array3, length);
			Array.Copy(_uvOffsetLeft, array4, length);
			Array.Copy(_uvOffsetRight, array5, length);
			Array.Copy(_uv, array6, length);
			Array.Copy(_colors, array7, length);
			int[] triangles = _triangles;
			Array.Copy(triangles, array8, triangles.Length);
			if (currentVertexPoolCount < num5)
			{
				int num7 = (currentVertexPoolCount & 0x1FFFFFFF) << 3;
				int num8 = (((currentVertexPoolCount & 0x7FFFFFFF) + ((currentVertexPoolCount & 0xFFFFFFF) << 3)) & 0x7FFFFFFF) << 1;
				int num9 = currentVertexPoolCount;
				while (true)
				{
					int num10 = 0;
					bool flag = false;
					long num11 = 0L;
					while (true)
					{
						array6[num7 + num10] = new Vector2
						{
							y = (flag ? 1 : 0)
						};
						array7[num7 + num10] = new Color
						{
							r = 1f,
							g = 1f,
							b = 1f,
							a = 1f
						};
						if (num11 + 1L == 8L)
						{
							break;
						}
						int num12 = num10 + 1;
						bool flag2 = !flag;
						num11++;
						flag = flag2;
						num10 = num12;
					}
					int num13 = -18;
					int num14 = num7;
					long num15 = -18L;
					while (true)
					{
						array8[num8 + num13 + 18] = num14;
						array8[num8 + num13 + 19] = num14 + 1;
						array8[num8 + num13 + 20] = num14 + 2;
						array8[num8 + num13 + 21] = num14 + 1;
						array8[num8 + num13 + 22] = num14 + 3;
						array8[num8 + num13 + 23] = num14 + 2;
						if (num15 + 6L == 0L)
						{
							break;
						}
						num13 += 6;
						num14 += 2;
						num15 += 6L;
					}
					float num16 = (float)Math.Ceiling((float)currentVertexPoolCount * 1.2f);
					int num17;
					if (num16 == float.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						float num18 = num16;
						num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					int num19 = num17;
					if (((requiredCount <= num19) ? num19 : requiredCount) == num9 + 1)
					{
						break;
					}
					num7 += 8;
					num8 += 18;
					num9++;
				}
			}
			_vertices = array;
			_leftPoint = array2;
			_rightPoint = array3;
			_uvOffsetLeft = array4;
			_uvOffsetRight = array5;
			_uv = array6;
			_colors = array7;
			_triangles = array8;
			_mesh.Clear();
			_mesh.vertices = _vertices;
			_mesh.SetColors(_colors);
			_mesh.uv = _uv;
			_mesh.triangles = _triangles;
			_mesh.uv2 = _leftPoint;
			_mesh.uv3 = _rightPoint;
			_mesh.uv4 = _uvOffsetLeft;
			_mesh.uv5 = _uvOffsetRight;
		}

		private void SetupAllMesh(int timeMs, ref int meshCount)
		{
			IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList = _unitParamList;
			int beginTimeMs = unitParamList[0].BeginTimeMs;
			int endTimeMs = unitParamList[unitParamList.Count + -1].EndTimeMs;
			int count = unitParamList.Count;
			int num2;
			if (count >= 1)
			{
				int num = 0;
				num2 = 0;
				while (true)
				{
					LiveNoteLineViewUnitParam liveNoteLineViewUnitParam = unitParamList[num];
					float beginProgress = liveNoteLineViewUnitParam.BeginProgress;
					float endProgress = liveNoteLineViewUnitParam.EndProgress;
					if (!(beginProgress < endProgress))
					{
						float num3 = LiveNoteLineViewUtility.CalculateSegmentScreenProgressSpan(beginProgress, endProgress);
						if (!(num3 <= 0f))
						{
							num2 = num2 + LiveNoteLineViewUtility.EstimateSegmentSplitCount(CalculateLodSplitCount(liveNoteLineViewUnitParam.BeginProgress, liveNoteLineViewUnitParam.EndProgress), num3, 2) + 5;
						}
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			if (num2 > _currentVertexPoolCount)
			{
				ExpandVertexPool(num2);
			}
			float num4;
			if (num2 >= 1)
			{
				int currentVertexPoolCount = _currentVertexPoolCount;
				num4 = ((!((float)currentVertexPoolCount / (float)num2 > 1f)) ? ((float)currentVertexPoolCount / (float)num2) : 1f);
			}
			else
			{
				num4 = 1f;
			}
			NoteLineCenterLineBuilder.LayoutContext layoutContext = CreateLayoutContext();
			if (count < 1)
			{
				return;
			}
			int num5 = 0;
			while (true)
			{
				LiveNoteLineViewUnitParam liveNoteLineViewUnitParam2 = unitParamList[num5];
				float beginProgress2 = liveNoteLineViewUnitParam2.BeginProgress;
				float endProgress2 = liveNoteLineViewUnitParam2.EndProgress;
				int num7;
				int num8;
				double num11;
				double num12;
				if (!(beginProgress2 < endProgress2))
				{
					float num6 = LiveNoteLineViewUtility.CalculateSegmentScreenProgressSpan(beginProgress2, endProgress2);
					if (!(num6 <= 0f))
					{
						int baseSplit = CalculateLodSplitCount(liveNoteLineViewUnitParam2.BeginProgress, liveNoteLineViewUnitParam2.EndProgress);
						num7 = LiveNoteLineViewUtility.CalculateMinSplitCount(num6, 2);
						num8 = LiveNoteLineViewUtility.EstimateSegmentSplitCount(baseSplit, num6, 2);
						float num9 = num4 * (float)num8;
						if (!(num9 >= 0f))
						{
							double num10 = Math.Truncate(num9);
							if ((((double)num9 != num10) ? ((double)num9 - num10) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								num11 = num10 + -1.0;
								goto IL_0538;
							}
							num12 = Math.Ceiling((double)num9 + -0.5);
						}
						else
						{
							double num13 = Math.Truncate(num9);
							if ((((double)num9 != num13) ? ((double)num9 - num13) : (((double)num9 == 0.0) ? ((double)num9) : ((!((double)num9 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								num11 = num13 + 1.0;
								goto IL_0538;
							}
							num12 = Math.Floor((double)num9 + 0.5);
						}
						goto IL_0625;
					}
				}
				IL_07dd:
				if (num5 + 1 == count)
				{
					break;
				}
				num5++;
				continue;
				IL_0538:
				double num14 = Math.Truncate(num4 * (float)num8);
				double num15 = num14;
				num12 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? num11 : num14);
				IL_0625:
				NoteLineCenterLineBuilder.LayoutContext layout = layoutContext;
				int num16;
				if (num12 == double.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					double num17 = num12;
					num16 = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
				}
				int lodSplitCount;
				if (num7 > num16)
				{
					lodSplitCount = num7;
				}
				else if (num12 == double.PositiveInfinity)
				{
					lodSplitCount = int.MinValue;
				}
				else
				{
					double num18 = num12;
					lodSplitCount = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
				}
				int num19 = SetupCenterPosition(in layout, liveNoteLineViewUnitParam2, lodSplitCount);
				int num20 = meshCount;
				if (_currentVertexPoolCount < num20 + num19)
				{
					break;
				}
				if (num19 >= 2)
				{
					SetupMesh(beginTimeMs, timeMs, ref meshCount, num19, beginTimeMs, endTimeMs);
				}
				goto IL_07dd;
			}
		}

		private int CalculateLodSplitCount(float beginProgress, float endProgress)
		{
			float num = LiveGameCurveUtility.ConvertNoteViewProgress((!(beginProgress > endProgress)) ? endProgress : beginProgress);
			float num2 = (_noteSpeed + -4f) * 0.125f;
			float num3 = ((num2 < 0f) ? 0f : ((!(num2 > 1f)) ? num2 : 1f));
			float num4 = 0.6f - ((!(num3 < 0f)) ? num3 : 0f) * 0.6f;
			float num5;
			if (!(num4 > 0.001f))
			{
				num5 = 1f;
			}
			else
			{
				float num6 = num / num4;
				num5 = ((num6 < 0f) ? 0f : ((!(num6 > 1f)) ? num6 : 1f));
			}
			float num7 = ((!(num5 < 0f)) ? num5 : 0f) * 68f + 2f;
			double num11;
			if (!(num7 >= 0f))
			{
				double num8 = Math.Truncate(num7);
				if ((((double)num7 != num8) ? ((double)num7 - num8) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num9 = num8 + -1.0;
					double num10 = num8;
					num11 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? num9 : num8);
				}
				else
				{
					num11 = Math.Ceiling((double)num7 + -0.5);
				}
			}
			else
			{
				double num12 = Math.Truncate(num7);
				if ((((double)num7 != num12) ? ((double)num7 - num12) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = num12 + 1.0;
					double num14 = num12;
					num11 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? num13 : num12);
				}
				else
				{
					num11 = Math.Floor((double)num7 + 0.5);
				}
			}
			int result;
			if (num11 == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num15 = num11;
				result = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
			}
			return result;
		}

		private void SetupMesh(int beginTimeMs, int timeMs, ref int meshCount, int meshDataCount, int lineBeginTimeMs, int lineEndTimeMs)
		{
			SetStatusValue(beginTimeMs, timeMs);
			float num = ((lineEndTimeMs - lineBeginTimeMs < 1) ? 0f : (1f / (float)(lineEndTimeMs - lineBeginTimeMs)));
			if (meshDataCount + -1 < 1)
			{
				return;
			}
			int num2 = meshCount;
			float slideAlpha = _slideAlpha;
			long num3 = 0L;
			int num4 = (num2 & 0x1FFFFFFF) << 3;
			while (true)
			{
				NoteLineMeshUnitParam[] meshUnitArray = _meshUnitArray;
				int num5 = meshUnitArray.Length;
				if ((uint)num3 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)(num3 + 1L) >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				NoteLineMeshUnitParam startMeshParam = meshUnitArray[(nint)num3];
				NoteLineMeshUnitParam endMeshParam = meshUnitArray[(nint)(num3 + 1L)];
				float currentProgress = startMeshParam.CurrentProgress;
				float currentProgress2 = endMeshParam.CurrentProgress;
				int fromTimeMs = ((NoteLineMeshUnitParam)meshUnitArray[(nint)num3]).FromTimeMs;
				int toTimeMs = ((NoteLineMeshUnitParam)meshUnitArray[(nint)num3]).ToTimeMs;
				int fromTimeMs2 = ((NoteLineMeshUnitParam)meshUnitArray[(nint)(num3 + 1L)]).FromTimeMs;
				int toTimeMs2 = ((NoteLineMeshUnitParam)meshUnitArray[(nint)(num3 + 1L)]).ToTimeMs;
				CalculateTrapezoidVertex(startMeshParam, endMeshParam);
				float num6 = CalculateFadeInAlpha(currentProgress, slideAlpha);
				float num7 = CalculateFadeInAlpha(currentProgress2, slideAlpha);
				float num8 = ModifyAlpha(fromTimeMs, lineEndTimeMs);
				float num9 = ModifyAlpha(fromTimeMs2, lineEndTimeMs);
				UpdateVertex(num4, new Color
				{
					r = num * (float)(fromTimeMs - lineBeginTimeMs),
					a = num6 * num8
				}, new Color
				{
					r = num * (float)(fromTimeMs2 - lineBeginTimeMs),
					a = num7 * num9
				});
				meshCount++;
				if ((long)(uint)(meshDataCount + -1) * 48L == num3 * 48L + 48L)
				{
					break;
				}
				num3++;
				num4 += 8;
			}
		}

		private float CalculateFadeInAlpha(float currentProgress, float baseAlpha)
		{
			if (currentProgress <= 1f)
			{
				return baseAlpha;
			}
			float fadeInProgressRange = _fadeInProgressRange;
			if (fadeInProgressRange <= 0f)
			{
				return baseAlpha;
			}
			return ((!((currentProgress + -1f) / fadeInProgressRange < 0f)) ? (1f - ((!((currentProgress + -1f) / fadeInProgressRange > 1f)) ? ((currentProgress + -1f) / fadeInProgressRange) : 1f)) : 1f) * baseAlpha;
		}

		private void ClearVertex(int startIndex, int length)
		{
			Vector3[] vertices = _vertices;
			if (vertices == null || (length & 0x1FFFFFFF) << 3 < 1)
			{
				return;
			}
			int num = vertices.Length;
			int num2 = (startIndex & 0x1FFFFFFF) << 3;
			long num3 = (long)((ulong)(uint)(startIndex & 0x1FFFFFFF) << 3);
			long num4 = (long)((ulong)(uint)(length & 0x1FFFFFFF) << 3);
			while (true)
			{
				if (num2 < num)
				{
					vertices[(nint)num3] = default;
				}
				if (num4 == 1L)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
				num4 += -1L;
			}
		}

		private void SetStatusValue(int beginTimeMs, int timeMs)
		{
			float num = ((float)timeMs / 1000f - (float)beginTimeMs / 1000f) * MathF.PI;
			float num2 = num + num;
			LiveNoteLineViewType lineType = LineType;
			float num3 = NativeImports.cosf(num2 + num2);
			bool flag = IsPerformance;
			_fragmentValue = new Vector2
			{
				x = ((lineType != LiveNoteLineViewType.Guide) ? (0.5f - num3 * 0.5f) : 1f),
				y = (flag ? (1f / 6f) : ((lineType != LiveNoteLineViewType.Guide) ? 0.8333334f : 0.5f))
			};
		}

		private void CalculateTrapezoidVertex(NoteLineMeshUnitParam startMeshParam, NoteLineMeshUnitParam endMeshParam)
		{
			NoteLineTrapezoidCalculator.Calculate((NoteLineMeshUnitParam)startMeshParam, (NoteLineMeshUnitParam)endMeshParam, _laneXMin, _laneXMax, _glowRangeScale, _trapeziumVertexCache, _xReferenceCaches, _currentOffsetValueTop, _currentOffsetValueBottom);
		}

		private void UpdateVertex(int vertexIndex, Color fromColor, Color toColor)
		{
			int num = 0;
			bool flag = true;
			while (true)
			{
				int num2 = vertexIndex + ((int)(num & 0x3FFFFFFFL) << 2);
				int num3 = num2 + 1;
				int num4 = num2 + 3;
				Trapezium[] trapeziumVertexCache = _trapeziumVertexCache;
				if ((uint)num >= (uint)trapeziumVertexCache.Length)
				{
					throw new IndexOutOfRangeException();
				}
				NoteLineTrapezoidCalculator.XReferenceRange[] xReferenceCaches = _xReferenceCaches;
				if ((uint)num >= (uint)xReferenceCaches.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector3[] vertices = _vertices;
				int num5 = vertices.Length;
				if ((uint)num4 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				float x = ((Trapezium)trapeziumVertexCache[num]).TopRight.x;
				vertices[num4].x = x;
				float y = ((Trapezium)trapeziumVertexCache[num]).TopRight.y;
				vertices[num4].y = y;
				if ((uint)num3 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				float x2 = ((Trapezium)trapeziumVertexCache[num]).TopLeft.x;
				vertices[num3].x = x2;
				float y2 = ((Trapezium)trapeziumVertexCache[num]).TopLeft.y;
				vertices[num3].y = y2;
				int num6 = num2 + 2;
				if ((uint)num6 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				float x3 = ((Trapezium)trapeziumVertexCache[num]).BottomRight.x;
				vertices[num6].x = x3;
				float y3 = ((Trapezium)trapeziumVertexCache[num]).BottomRight.y;
				vertices[num6].y = y3;
				if ((uint)num2 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2[] leftPoint = _leftPoint;
				float x4 = ((Trapezium)trapeziumVertexCache[num]).BottomLeft.x;
				vertices[num2].x = x4;
				float y4 = ((Trapezium)trapeziumVertexCache[num]).BottomLeft.y;
				vertices[num2].y = y4;
				int num7 = leftPoint.Length;
				if ((uint)num4 >= (uint)num7)
				{
					throw new IndexOutOfRangeException();
				}
				float topLeft = xReferenceCaches[num].TopLeft;
				leftPoint[num4].x = topLeft;
				leftPoint[num3].x = topLeft;
				if ((uint)num6 >= (uint)num7)
				{
					throw new IndexOutOfRangeException();
				}
				float bottomLeft = xReferenceCaches[num].BottomLeft;
				leftPoint[num6].x = bottomLeft;
				Vector2[] rightPoint = _rightPoint;
				leftPoint[num2].x = bottomLeft;
				int num8 = rightPoint.Length;
				if ((uint)num4 >= (uint)num8)
				{
					throw new IndexOutOfRangeException();
				}
				float topRight = xReferenceCaches[num].TopRight;
				rightPoint[num4].x = topRight;
				rightPoint[num3].x = topRight;
				if ((uint)num6 >= (uint)num8)
				{
					throw new IndexOutOfRangeException();
				}
				float bottomRight = xReferenceCaches[num].BottomRight;
				rightPoint[num6].x = bottomRight;
				Vector2[] currentOffsetValueTop = _currentOffsetValueTop;
				rightPoint[num2].x = bottomRight;
				if ((uint)num >= (uint)currentOffsetValueTop.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2[] currentOffsetValueBottom = _currentOffsetValueBottom;
				if ((uint)num >= (uint)currentOffsetValueBottom.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2[] uvOffsetLeft = _uvOffsetLeft;
				int num9 = uvOffsetLeft.Length;
				if ((uint)num4 >= (uint)num9)
				{
					throw new IndexOutOfRangeException();
				}
				float x5 = currentOffsetValueTop[num].x;
				uvOffsetLeft[num4].x = x5;
				uvOffsetLeft[num3].x = x5;
				if ((uint)num6 >= (uint)num9)
				{
					throw new IndexOutOfRangeException();
				}
				float x6 = currentOffsetValueBottom[num].x;
				uvOffsetLeft[num6].x = x6;
				Vector2[] uvOffsetRight = _uvOffsetRight;
				uvOffsetLeft[num2].x = x6;
				int num10 = uvOffsetRight.Length;
				if ((uint)num4 >= (uint)num10)
				{
					throw new IndexOutOfRangeException();
				}
				float y5 = currentOffsetValueTop[num].y;
				uvOffsetRight[num4].x = y5;
				uvOffsetRight[num3].x = y5;
				if ((uint)num6 >= (uint)num10)
				{
					throw new IndexOutOfRangeException();
				}
				float y6 = currentOffsetValueBottom[num].y;
				uvOffsetRight[num6].x = y6;
				uvOffsetRight[num2].x = y6;
				float x7 = _fragmentValue.x;
				uvOffsetLeft[num4].y = x7;
				uvOffsetLeft[num3].y = x7;
				uvOffsetLeft[num6].y = x7;
				uvOffsetLeft[num2].y = x7;
				float y7 = _fragmentValue.y;
				uvOffsetRight[num4].y = y7;
				Color[] colors = _colors;
				uvOffsetRight[num3].y = y7;
				float y8 = _fragmentValue.y;
				uvOffsetRight[num6].y = y8;
				uvOffsetRight[num2].y = y8;
				colors[num4] = new Color
				{
					r = toColor.r,
					g = ((!flag) ? 1f : 0f),
					b = toColor.b,
					a = toColor.a
				};
				_colors[num3] = new Color
				{
					r = toColor.r,
					g = ((!flag) ? 0f : 1f),
					b = toColor.b,
					a = toColor.a
				};
				_colors[num6] = new Color
				{
					r = fromColor.r,
					g = ((!flag) ? 1f : 0f),
					b = fromColor.b,
					a = fromColor.a
				};
				_colors[num2] = new Color
				{
					r = fromColor.r,
					g = ((!flag) ? 0f : 1f),
					b = fromColor.b,
					a = fromColor.a
				};
				if (!flag)
				{
					break;
				}
				num = 1;
				flag = false;
			}
		}

		private int SetupCenterPosition(in NoteLineCenterLineBuilder.LayoutContext layout, LiveNoteLineViewUnitParam unitParam, int lodSplitCount)
		{
			return _centerLineBuilder.Build(in layout, unitParam, lodSplitCount, _meshUnitArray);
		}

		private NoteLineCenterLineBuilder.LayoutContext CreateLayoutContext()
		{
			Func<float, float> convertWidthFunc = _convertWidthFunc;
			if (convertWidthFunc == null)
			{
				_convertWidthFunc = ConvertWidth;
				convertWidthFunc = _convertWidthFunc;
			}
			Vector3 spawnPosition = _spawnPosition;
			IReadOnlyLiveNoteJudgementRoot judgmentRoot = _judgmentRoot;
			float laneWidthUnit = _laneWidthUnit;
			float laneXMin = _laneXMin;
			float laneXMax = _laneXMax;
			float laneTopPositionY = _laneTopPositionY;
			float widthInset = NoteLineCenterLineBuilder.ClampWidthInset(NoteLineCenterLineBuilder.ToWidthInset(_widthScale), _minLineLaneWidth);
			float fadeInProgressRange = _fadeInProgressRange;
			return new NoteLineCenterLineBuilder.LayoutContext
			{
				JudgementRoot = judgmentRoot,
				ConvertWidth = convertWidthFunc,
				SpawnPosition = spawnPosition,
				LaneTopPositionY = laneTopPositionY,
				LaneWidthUnit = laneWidthUnit,
				LaneXMin = laneXMin,
				LaneXMax = laneXMax,
				WidthInset = widthInset,
				FadeInProgressRange = fadeInProgressRange
			};
		}

		protected virtual float ConvertWidth(float width)
		{
			return width;
		}

		protected virtual float ModifyAlpha(int timeMs, int lineEndTimeMs)
		{
			return 1f;
		}
	}
}
