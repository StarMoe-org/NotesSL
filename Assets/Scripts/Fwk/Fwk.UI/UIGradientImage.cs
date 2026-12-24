using System;
using System.Collections.Generic;
using Cpp2CS;
using UnityEngine;
using UnityEngine.UI;

namespace Fwk.UI
{
	[RequireComponent(typeof(Graphic))]
	public class UIGradientImage : BaseMeshEffect
	{
		public enum BlendMode
		{
			Overwrite,
			Multiply
		}

		private static readonly int[] _horizontalDividedIndexes = new int[3] { 2, 3, 4 };

		private static readonly int[] _verticalDividedIndexes = new int[3] { 1, 2, 3 };

		private static readonly UIVertex[] _addVertexListCache = new UIVertex[6];

		[SerializeField]
		private Gradient _gradient;

		[SerializeField]
		[Range(0f, 360f)]
		private float _angleDeg;

		[SerializeField]
		private bool _splitAtKeysWhenAxisAligned = true;

		[SerializeField]
		private BlendMode _blendMode;

		private readonly List<UIVertex> _vertexList = new List<UIVertex>();

		private Vector2 _dir;

		private float _minS;

		private float _maxS;

		public void SetGradient(Gradient gradient)
		{
			_gradient = new Gradient();
			_gradient.colorKeys = gradient.colorKeys;
			_gradient.alphaKeys = gradient.alphaKeys;
			_gradient.mode = gradient.mode;
			graphic.SetVerticesDirty();
		}

		public override void ModifyMesh(VertexHelper helper)
		{
			if (_gradient != null)
			{
				List<UIVertex> vertexList = _vertexList;
				vertexList.Clear();
				helper.GetUIVertexStream(vertexList);
				CreateGradientMesh();
				SetVertexColor();
				helper.Clear();
				helper.AddUIVertexTriangleStream(_vertexList);
			}
		}

		private void CreateGradientMesh()
		{
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(_angleDeg * (MathF.PI / 180f), ref sine, ref cosine);
			List<UIVertex> vertexList = _vertexList;
			_dir = new Vector2
			{
				x = cosine,
				y = sine
			};
			_minS = float.PositiveInfinity;
			_maxS = float.NegativeInfinity;
			for (int num = 0; num < vertexList.Count; num++)
			{
				UIVertex uIVertex = vertexList[num];
				Vector2 dir = _dir;
				float minS = _minS;
				if (uIVertex.position.x * dir.x + uIVertex.position.y * dir.y < minS)
				{
					_minS = uIVertex.position.x * dir.x + uIVertex.position.y * dir.y;
				}
				float maxS = _maxS;
				if (uIVertex.position.x * dir.x + uIVertex.position.y * dir.y > maxS)
				{
					_maxS = uIVertex.position.x * dir.x + uIVertex.position.y * dir.y;
				}
				vertexList = _vertexList;
			}
			if (!_splitAtKeysWhenAxisAligned || (!IsHorizontalAligned() && !IsVerticalAligned()))
			{
				return;
			}
			GradientColorKey[] colorKeys = _gradient.colorKeys;
			if (colorKeys.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					DivideCheck(colorKeys[(nint)num2].time);
					if (num2 + 1L >= colorKeys.Length)
					{
						break;
					}
					num2++;
				}
			}
			GradientAlphaKey[] alphaKeys = _gradient.alphaKeys;
			if (alphaKeys.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				DivideCheck(alphaKeys[(nint)num3].time);
				if (num3 + 1L >= alphaKeys.Length)
				{
					break;
				}
				num3++;
			}
		}

		private void SetVertexColor()
		{
			List<UIVertex> vertexList = _vertexList;
			int num = 0;
			while (true)
			{
				if (num >= vertexList.Count)
				{
					return;
				}
				UIVertex uIVertex = vertexList[num];
				float minS = _minS;
				float maxS = _maxS;
				float time;
				if (minS != maxS)
				{
					Vector2 dir = _dir;
					time = (((uIVertex.position.x * dir.x + uIVertex.position.y * dir.y - minS) / (maxS - minS) < 0f) ? 0f : ((!((uIVertex.position.x * dir.x + uIVertex.position.y * dir.y - minS) / (maxS - minS) > 1f)) ? ((uIVertex.position.x * dir.x + uIVertex.position.y * dir.y - minS) / (maxS - minS)) : 1f));
				}
				else
				{
					time = 0f;
				}
				Color color = _gradient.Evaluate(time);
				float a;
				float b2;
				float g2;
				float r2;
				if (_blendMode != BlendMode.Multiply)
				{
					float r = color.r;
					float g = color.g;
					float b = color.b;
					a = color.a;
					b2 = b;
					g2 = g;
					r2 = r;
				}
				else
				{
					float num2 = color.r * ((float)(uint)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF) / 255f);
					float num3 = color.g * ((float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF) / 255f);
					float num4 = color.b * ((float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF) / 255f);
					a = color.a * ((float)((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 24) / 255f);
					b2 = num4;
					g2 = num3;
					r2 = num2;
				}
				Color32 color2 = new Color
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				};
				List<UIVertex> vertexList2 = _vertexList;
				if (vertexList2 == null)
				{
					break;
				}
				vertexList2[num] = new UIVertex
				{
					position = uIVertex.position,
					normal = uIVertex.normal,
					tangent = uIVertex.tangent,
					color = color2,
					uv0 = uIVertex.uv0,
					uv1 = uIVertex.uv1,
					uv2 = uIVertex.uv2,
					uv3 = uIVertex.uv3
				};
				vertexList = _vertexList;
				num++;
			}
			throw new NullReferenceException();
		}

		private bool IsHorizontalAligned()
		{
			float angleDeg = _angleDeg;
			float num = 180f - angleDeg;
			float num2 = num - (float)Math.Floor(num / 360f) * 360f;
			int num3 = ((num2 > 360f) ? (-1) : 0);
			float num4 = 0f - angleDeg;
			float num5 = num4 - (float)Math.Floor(num4 / 360f) * 360f;
			int num6 = ((num5 > 360f) ? (-1) : 0);
			return (((0.01f > Math.Abs(BitConverter.Int32BitsToSingle(((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) ^ ((((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) + -360f)) & ((BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) > BitConverter.Int32BitsToSingle(1127481344)) ? (-1) : 0))))) ? (-1) : 0) & 1) != 0 || (((0.01f > Math.Abs(BitConverter.Int32BitsToSingle(((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) ^ ((((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) + -360f)) & ((BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) > BitConverter.Int32BitsToSingle(1127481344)) ? (-1) : 0))))) ? (-1) : 0) & 1) != 0;
		}

		private bool IsVerticalAligned()
		{
			float angleDeg = _angleDeg;
			float num = -90f - angleDeg;
			float num2 = num - (float)Math.Floor(num / 360f) * 360f;
			int num3 = ((num2 > 360f) ? (-1) : 0);
			float num4 = 90f - angleDeg;
			float num5 = num4 - (float)Math.Floor(num4 / 360f) * 360f;
			int num6 = ((num5 > 360f) ? (-1) : 0);
			return (((0.01f > Math.Abs(BitConverter.Int32BitsToSingle(((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) ^ ((((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) + -360f)) & ((BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num5) ^ ((BitConverter.SingleToInt32Bits(num5) ^ 0x43B40000) & num6)) & ~((num5 < 0f) ? (-1) : 0)) > BitConverter.Int32BitsToSingle(1127481344)) ? (-1) : 0))))) ? (-1) : 0) & 1) != 0 || (((0.01f > Math.Abs(BitConverter.Int32BitsToSingle(((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) ^ ((((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) + -360f)) & ((BitConverter.Int32BitsToSingle((BitConverter.SingleToInt32Bits(num2) ^ ((BitConverter.SingleToInt32Bits(num2) ^ 0x43B40000) & num3)) & ~((num2 < 0f) ? (-1) : 0)) > BitConverter.Int32BitsToSingle(1127481344)) ? (-1) : 0))))) ? (-1) : 0) & 1) != 0;
		}

		private void DivideCheck(float key)
		{
			bool flag = IsHorizontalAligned();
			int count = _vertexList.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				UIVertex uIVertex = _vertexList[num];
				Vector2 dir = _dir;
				int num2 = BitConverter.SingleToInt32Bits(uIVertex.position.x * dir.x + uIVertex.position.y * dir.y);
				int num3 = BitConverter.SingleToInt32Bits(uIVertex.position.x * dir.x + uIVertex.position.y * dir.y);
				int num4 = num2;
				int num5 = 1;
				UIVertex uIVertex2;
				Vector2 dir2;
				while (true)
				{
					uIVertex2 = _vertexList[num + num5];
					dir2 = _dir;
					if (num5 + 1 == 6)
					{
						break;
					}
					int num6 = num5 + 1;
					int num7 = num4 ^ ((num4 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((BitConverter.Int32BitsToSingle(num4) > uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y) ? (-1) : 0));
					num3 ^= (num3 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y > BitConverter.Int32BitsToSingle(num3)) ? (-1) : 0);
					num4 = num7;
					num5 = num6;
				}
				float minS = _minS;
				float maxS = _maxS;
				int value;
				int value2;
				if (minS != maxS)
				{
					int num8 = (BitConverter.SingleToInt32Bits((BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((BitConverter.Int32BitsToSingle(num4) > uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y) ? (-1) : 0))) - minS) / (maxS - minS)) ^ ((BitConverter.SingleToInt32Bits((BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((BitConverter.Int32BitsToSingle(num4) > uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y) ? (-1) : 0))) - minS) / (maxS - minS)) ^ 0x3F800000) & (((BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((BitConverter.Int32BitsToSingle(num4) > uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y) ? (-1) : 0))) - minS) / (maxS - minS) > 1f) ? (-1) : 0))) & ~(((BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((BitConverter.Int32BitsToSingle(num4) > uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y) ? (-1) : 0))) - minS) / (maxS - minS) < 0f) ? (-1) : 0);
					value = (BitConverter.SingleToInt32Bits((BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y > BitConverter.Int32BitsToSingle(num3)) ? (-1) : 0))) - minS) / (maxS - minS)) ^ ((BitConverter.SingleToInt32Bits((BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y > BitConverter.Int32BitsToSingle(num3)) ? (-1) : 0))) - minS) / (maxS - minS)) ^ 0x3F800000) & (((BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y > BitConverter.Int32BitsToSingle(num3)) ? (-1) : 0))) - minS) / (maxS - minS) > 1f) ? (-1) : 0))) & ~(((BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ BitConverter.SingleToInt32Bits(uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y)) & ((uIVertex2.position.x * dir2.x + uIVertex2.position.y * dir2.y > BitConverter.Int32BitsToSingle(num3)) ? (-1) : 0))) - minS) / (maxS - minS) < 0f) ? (-1) : 0);
					value2 = num8;
				}
				else
				{
					value2 = 0;
					value = 0;
				}
				if (BitConverter.Int32BitsToSingle(value2) < BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(key)) && BitConverter.Int32BitsToSingle(value) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(key)))
				{
					Divide(num, minS + ((key < 0f) ? 0f : ((!(key > 1f)) ? key : 1f)) * (maxS - minS), ((!flag) ? 1 : 0) & 1, flag);
				}
				if (num + 6 >= count)
				{
					break;
				}
				num += 6;
			}
		}

		private void Divide(int startIndex, float targetCoord, int axisIndex, bool horizontalAligned)
		{
			int[] array;
			List<UIVertex> vertexList;
			if (horizontalAligned)
			{
				array = _horizontalDividedIndexes;
				UIVertex[] addVertexListCache = _addVertexListCache;
				UIVertex vertex = GetVertex(startIndex + 2);
				int num = addVertexListCache.Length;
				addVertexListCache[2] = vertex;
				UIVertex[] addVertexListCache2 = _addVertexListCache;
				UIVertex vertex2 = GetVertex(startIndex + 2);
				if ((uint)addVertexListCache2.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				addVertexListCache2[3] = vertex2;
				UIVertex[] addVertexListCache3 = _addVertexListCache;
				UIVertex vertex3 = GetVertex(startIndex + 4);
				int num2 = addVertexListCache3.Length;
				addVertexListCache3[4] = vertex3;
				vertexList = _vertexList;
			}
			else
			{
				array = _verticalDividedIndexes;
				UIVertex[] addVertexListCache4 = _addVertexListCache;
				UIVertex vertex4 = GetVertex(startIndex + 1);
				if ((uint)addVertexListCache4.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				addVertexListCache4[1] = vertex4;
				UIVertex[] addVertexListCache5 = _addVertexListCache;
				UIVertex vertex5 = GetVertex(startIndex + 2);
				int num3 = addVertexListCache5.Length;
				addVertexListCache5[2] = vertex5;
				UIVertex[] addVertexListCache6 = _addVertexListCache;
				UIVertex vertex6 = GetVertex(startIndex + 2);
				if ((uint)addVertexListCache6.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				addVertexListCache6[3] = vertex6;
				vertexList = _vertexList;
			}
			UIVertex uIVertex = vertexList[startIndex];
			IndexOutOfRangeException ex;
			float num4;
			if (axisIndex <= 1)
			{
				if (axisIndex != 0)
				{
					if (axisIndex != 1)
					{
						ex = new IndexOutOfRangeException("Invalid Vector4 index!");
						throw ex;
					}
					num4 = uIVertex.uv0.y;
				}
				else
				{
					num4 = uIVertex.uv0.x;
				}
			}
			else if (axisIndex != 2)
			{
				if (axisIndex != 3)
				{
					ex = new IndexOutOfRangeException("Invalid Vector4 index!");
					throw ex;
				}
				num4 = uIVertex.uv0.w;
			}
			else
			{
				num4 = uIVertex.uv0.z;
			}
			UIVertex uIVertex2 = _vertexList[startIndex];
			float num5;
			if (axisIndex <= 1)
			{
				if (axisIndex != 0)
				{
					if (axisIndex != 1)
					{
						ex = new IndexOutOfRangeException("Invalid Vector4 index!");
						throw ex;
					}
					num5 = uIVertex2.uv0.y;
				}
				else
				{
					num5 = uIVertex2.uv0.x;
				}
			}
			else if (axisIndex != 2)
			{
				if (axisIndex != 3)
				{
					ex = new IndexOutOfRangeException("Invalid Vector4 index!");
					throw ex;
				}
				num5 = uIVertex2.uv0.w;
			}
			else
			{
				num5 = uIVertex2.uv0.z;
			}
			UIVertex uIVertex3 = _vertexList[startIndex];
			float num6;
			if (axisIndex != 0)
			{
				if (axisIndex != 2)
				{
					if (axisIndex != 1)
					{
						ex = new IndexOutOfRangeException("Invalid Vector3 index!");
						throw ex;
					}
					num6 = uIVertex3.position.y;
				}
				else
				{
					num6 = uIVertex3.position.z;
				}
			}
			else
			{
				num6 = uIVertex3.position.x;
			}
			UIVertex uIVertex4 = _vertexList[startIndex];
			float num7;
			if (axisIndex != 0)
			{
				if (axisIndex != 2)
				{
					if (axisIndex != 1)
					{
						ex = new IndexOutOfRangeException("Invalid Vector3 index!");
						throw ex;
					}
					num7 = uIVertex4.position.y;
				}
				else
				{
					num7 = uIVertex4.position.z;
				}
			}
			else
			{
				num7 = uIVertex4.position.x;
			}
			int num8 = 1;
			while (true)
			{
				UIVertex uIVertex5 = _vertexList[startIndex + num8];
				float num9;
				if (axisIndex != 0)
				{
					if (axisIndex != 2)
					{
						if (axisIndex != 1)
						{
							ex = new IndexOutOfRangeException("Invalid Vector4 index!");
							break;
						}
						num9 = uIVertex5.uv0.y;
					}
					else
					{
						num9 = uIVertex5.uv0.z;
					}
				}
				else
				{
					num9 = uIVertex5.uv0.x;
				}
				UIVertex uIVertex6 = _vertexList[startIndex + num8];
				float num10;
				if (axisIndex != 0)
				{
					if (axisIndex != 2)
					{
						if (axisIndex != 1)
						{
							ex = new IndexOutOfRangeException("Invalid Vector3 index!");
							break;
						}
						num10 = uIVertex6.position.y;
					}
					else
					{
						num10 = uIVertex6.position.z;
					}
				}
				else
				{
					num10 = uIVertex6.position.x;
				}
				float num11 = ((!(num7 < num10)) ? num7 : num10);
				float num12 = ((!(num6 > num10)) ? num6 : num10);
				float num13 = ((!(num4 > num9)) ? num4 : num9);
				if (num8 + 1 != 6)
				{
					int num14 = num8 + 1;
					float num15 = ((!(num5 < num9)) ? num5 : num9);
					num7 = num11;
					num6 = num12;
					num5 = num15;
					num4 = num13;
					num8 = num14;
					continue;
				}
				int num16 = array.Length;
				if (!(num16 < 1))
				{
					long num17 = 0L;
					uint num18 = (uint)num16;
					while (true)
					{
						if ((uint)num17 >= num18)
						{
							throw new IndexOutOfRangeException();
						}
						List<UIVertex> vertexList2 = _vertexList;
						if (vertexList2 == null)
						{
							throw new NullReferenceException();
						}
						int num19 = array[(nint)num17];
						UIVertex uIVertex7 = vertexList2[num19 + startIndex];
						float z;
						float y2;
						float x;
						if (axisIndex != 2)
						{
							if (axisIndex != 1)
							{
								if (axisIndex != 0)
								{
									break;
								}
								float y = uIVertex7.position.y;
								z = uIVertex7.position.z;
								y2 = y;
								x = targetCoord;
							}
							else
							{
								float x2 = uIVertex7.position.x;
								z = uIVertex7.position.z;
								y2 = targetCoord;
								x = x2;
							}
						}
						else
						{
							float x3 = uIVertex7.position.x;
							float y3 = uIVertex7.position.y;
							z = targetCoord;
							y2 = y3;
							x = x3;
						}
						List<UIVertex> vertexList3;
						float z2;
						float y4;
						float x5;
						if (axisIndex != 0)
						{
							if (axisIndex != 2)
							{
								if (axisIndex != 1)
								{
									goto IL_0ca3;
								}
								float num20 = ((!(num7 < num10)) ? num7 : num10);
								float num21 = ((!(num6 > num10)) ? num6 : num10);
								float num22 = (targetCoord - num21) / (num20 - num21);
								float num23 = ((num21 == num20) ? 0f : ((num22 < 0f) ? 0f : ((!(num22 > 1f)) ? num22 : 1f)));
								float num24 = ((!(num4 > num9)) ? num4 : num9);
								float num25 = num24 + (((!(num5 < num9)) ? num5 : num9) - num24) * ((!(num23 < 0f)) ? num23 : 0f);
								vertexList3 = _vertexList;
								float x4 = uIVertex7.uv0.x;
								z2 = uIVertex7.uv0.z;
								y4 = num25;
								x5 = x4;
							}
							else
							{
								float num26 = ((!(num7 < num10)) ? num7 : num10);
								float num27 = ((!(num6 > num10)) ? num6 : num10);
								float num28 = (targetCoord - num27) / (num26 - num27);
								float num29 = ((num27 == num26) ? 0f : ((num28 < 0f) ? 0f : ((!(num28 > 1f)) ? num28 : 1f)));
								float num30 = ((!(num4 > num9)) ? num4 : num9);
								float num31 = num30 + (((!(num5 < num9)) ? num5 : num9) - num30) * ((!(num29 < 0f)) ? num29 : 0f);
								vertexList3 = _vertexList;
								float x6 = uIVertex7.uv0.x;
								float y5 = uIVertex7.uv0.y;
								z2 = num31;
								y4 = y5;
								x5 = x6;
							}
						}
						else
						{
							float num32 = ((!(num7 < num10)) ? num7 : num10);
							float num33 = ((!(num6 > num10)) ? num6 : num10);
							float num34 = (targetCoord - num33) / (num32 - num33);
							float num35 = ((num33 == num32) ? 0f : ((num34 < 0f) ? 0f : ((!(num34 > 1f)) ? num34 : 1f)));
							float num36 = ((!(num4 > num9)) ? num4 : num9);
							float num37 = num36 + (((!(num5 < num9)) ? num5 : num9) - num36) * ((!(num35 < 0f)) ? num35 : 0f);
							vertexList3 = _vertexList;
							float y6 = uIVertex7.uv0.y;
							z2 = uIVertex7.uv0.z;
							y4 = y6;
							x5 = num37;
						}
						vertexList3[num19 + startIndex] = new UIVertex
						{
							position = 
							{
								x = x,
								y = y2,
								z = z
							},
							normal = uIVertex7.normal,
							tangent = uIVertex7.tangent,
							color = uIVertex7.color,
							uv0 = 
							{
								x = x5,
								y = y4,
								z = z2,
								w = uIVertex7.uv0.w
							},
							uv1 = uIVertex7.uv1,
							uv2 = uIVertex7.uv2,
							uv3 = uIVertex7.uv3
						};
						int num38 = array.Length;
						if (num17 + 1L >= num38)
						{
							goto IL_10fb;
						}
						num17++;
						num18 = (uint)num38;
					}
					ex = new IndexOutOfRangeException("Invalid Vector3 index!");
					break;
				}
				IL_10fb:
				List<UIVertex> vertexList4;
				if (horizontalAligned)
				{
					_addVertexListCache[0] = GetVertex(startIndex + 4);
					UIVertex[] addVertexListCache7 = _addVertexListCache;
					UIVertex vertex7 = GetVertex(startIndex + 2);
					if ((uint)addVertexListCache7.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					addVertexListCache7[1] = vertex7;
					UIVertex[] addVertexListCache8 = _addVertexListCache;
					UIVertex vertex8 = GetVertex(startIndex + 4);
					int num39 = addVertexListCache8.Length;
					addVertexListCache8[5] = vertex8;
					vertexList4 = _vertexList;
				}
				else
				{
					_addVertexListCache[0] = GetVertex(startIndex + 1);
					UIVertex[] addVertexListCache9 = _addVertexListCache;
					UIVertex vertex9 = GetVertex(startIndex + 2);
					int num40 = addVertexListCache9.Length;
					addVertexListCache9[4] = vertex9;
					UIVertex[] addVertexListCache10 = _addVertexListCache;
					UIVertex vertex10 = GetVertex(startIndex + 1);
					int num41 = addVertexListCache10.Length;
					addVertexListCache10[5] = vertex10;
					vertexList4 = _vertexList;
				}
				vertexList4.AddRange(_addVertexListCache);
				return;
				IL_0ca3:
				ex = new IndexOutOfRangeException("Invalid Vector4 index!");
				break;
			}
			throw ex;
		}

		private UIVertex GetVertex(int index)
		{
			UIVertex uIVertex = _vertexList[index];
			UIVertex uIVertex2 = _vertexList[index];
			UIVertex uIVertex3 = _vertexList[index];
			UIVertex uIVertex4 = _vertexList[index];
			UIVertex uIVertex5 = _vertexList[index];
			return new UIVertex
			{
				position = uIVertex.position,
				normal = uIVertex4.normal,
				tangent = uIVertex5.tangent,
				color = uIVertex3.color,
				uv0 = uIVertex2.uv0
			};
		}
	}
}
