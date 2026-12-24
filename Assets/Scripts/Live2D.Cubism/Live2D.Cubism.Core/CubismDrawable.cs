using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	[CubismDontMoveOnReimport]
	public sealed class CubismDrawable : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private int _unmanagedIndex = -1;

		private Color _multiplyColor;

		public Color _screenColor;

		private CubismUnmanagedDrawables UnmanagedDrawables { get; set; }

		internal int UnmanagedIndex
		{
			get
			{
				return _unmanagedIndex;
			}
			private set
			{
				_unmanagedIndex = value;
			}
		}

		public string Id => UnmanagedDrawables.Ids[_unmanagedIndex];

		public unsafe Color MultiplyColor
		{
			get
			{
				CubismUnmanagedFloatArrayView multiplyColors = UnmanagedDrawables.MultiplyColors;
				int unmanagedIndex = _unmanagedIndex;
				float* ptr = (float*)Unsafe.AsPointer(ref multiplyColors.GetPinnableReference());
				float r = *(float*)((byte*)ptr + (((long)((ulong)(uint)(unmanagedIndex & 0x3FFFFFFF) << 34) >> 34) & 0xFFFFFFFFFFFFFFFL) * 16L);
				_multiplyColor.r = r;
				float g = *(float*)((byte*)ptr + ((1 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_multiplyColor.g = g;
				float b = *(float*)((byte*)ptr + ((2 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_multiplyColor.b = b;
				float a = *(float*)((byte*)ptr + ((3 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_multiplyColor.a = a;
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
		}

		public unsafe Color ScreenColor
		{
			get
			{
				CubismUnmanagedFloatArrayView screenColors = UnmanagedDrawables.ScreenColors;
				int unmanagedIndex = _unmanagedIndex;
				float* ptr = (float*)Unsafe.AsPointer(ref screenColors.GetPinnableReference());
				float r = *(float*)((byte*)ptr + (((long)((ulong)(uint)(unmanagedIndex & 0x3FFFFFFF) << 34) >> 34) & 0xFFFFFFFFFFFFFFFL) * 16L);
				_screenColor.r = r;
				float g = *(float*)((byte*)ptr + ((1 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_screenColor.g = g;
				float b = *(float*)((byte*)ptr + ((2 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_screenColor.b = b;
				float a = *(float*)((byte*)ptr + ((3 | ((unmanagedIndex & 0x3FFFFFFF) << 2)) & 0x3FFFFFFFFFFFFFFFL) * 4L);
				_screenColor.a = a;
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
		}

		public int ParentPartIndex
		{
			get
			{
				CubismUnmanagedIntArrayView parentPartIndices = UnmanagedDrawables.ParentPartIndices;
				int unmanagedIndex = _unmanagedIndex;
				return parentPartIndices[_unmanagedIndex];
			}
		}

		public unsafe CubismDrawable[] Masks
		{
			get
			{
				CubismDrawable[] drawables = this.FindCubismModel(includeParents: true).Drawables;
				CubismUnmanagedDrawables cubismUnmanagedDrawables = UnmanagedDrawables;
				CubismUnmanagedIntArrayView maskCounts = cubismUnmanagedDrawables.MaskCounts;
				int unmanagedIndex = _unmanagedIndex;
				CubismUnmanagedIntArrayView[] masks = cubismUnmanagedDrawables.Masks;
				CubismDrawable[] array = new CubismDrawable[maskCounts[_unmanagedIndex]];
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int num2 = drawables.Length;
						if (num2 >= 1)
						{
							int num3 = 0;
							long num4 = 0L;
							while (true)
							{
								if (num2 == num3)
								{
									throw new IndexOutOfRangeException();
								}
								CubismDrawable cubismDrawable = drawables[(nint)num4];
								if (cubismDrawable is null)
								{
									throw new NullReferenceException();
								}
								int* ptr = (int*)Unsafe.AsPointer(ref masks[_unmanagedIndex].GetPinnableReference());
								if (cubismDrawable._unmanagedIndex != *(int*)((byte*)ptr + (num & 0x3FFFFFFFFFFFFFFFL) * 4L))
								{
									if ((num2 & ~((int)((uint)num2 >> 31 << 31) >> 31)) == num3 + 1)
									{
										break;
									}
									num4 = (uint)(num3 + 1);
									num3++;
									continue;
								}
								array[(nint)num] = cubismDrawable;
								break;
							}
						}
						if (num + 1L >= array.Length)
						{
							break;
						}
						num++;
					}
					return array;
				}
				return array;
			}
		}

		public unsafe Vector3[] VertexPositions
		{
			get
			{
				CubismUnmanagedDrawables cubismUnmanagedDrawables = UnmanagedDrawables;
				CubismUnmanagedIntArrayView vertexCounts = cubismUnmanagedDrawables.VertexCounts;
				int unmanagedIndex = _unmanagedIndex;
				CubismUnmanagedFloatArrayView[] vertexPositions = cubismUnmanagedDrawables.VertexPositions;
				Vector3[] array = new Vector3[vertexCounts[_unmanagedIndex]];
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					int num4 = 0;
					int num5 = 0;
					while (true)
					{
						CubismUnmanagedFloatArrayView cubismUnmanagedFloatArrayView = vertexPositions[_unmanagedIndex];
						if (cubismUnmanagedFloatArrayView == null)
						{
							throw new NullReferenceException();
						}
						if ((uint)num2 >= num3)
						{
							throw new IndexOutOfRangeException();
						}
						float* ptr = (float*)Unsafe.AsPointer(ref cubismUnmanagedFloatArrayView.GetPinnableReference());
						float x = *(float*)((byte*)ptr + (num4 & 0x3FFFFFFFFFFFFFFFL) * 4L);
						float y = *(float*)((byte*)ptr + (num5 * 8L + 4L));
						array[(nint)num2] = new Vector3
						{
							x = x,
							y = y
						};
						int num6 = array.Length;
						if (num2 + 1L >= num6)
						{
							break;
						}
						num2++;
						num3 = (uint)num6;
						num4 += 2;
						num5++;
					}
					return array;
				}
				return array;
			}
		}

		public unsafe Vector2[] VertexUvs
		{
			get
			{
				CubismUnmanagedDrawables cubismUnmanagedDrawables = UnmanagedDrawables;
				CubismUnmanagedIntArrayView vertexCounts = cubismUnmanagedDrawables.VertexCounts;
				int unmanagedIndex = _unmanagedIndex;
				CubismUnmanagedFloatArrayView[] vertexUvs = cubismUnmanagedDrawables.VertexUvs;
				Vector2[] array = new Vector2[vertexCounts[_unmanagedIndex]];
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					int num4 = 0;
					while (true)
					{
						CubismUnmanagedFloatArrayView cubismUnmanagedFloatArrayView = vertexUvs[_unmanagedIndex];
						if (cubismUnmanagedFloatArrayView == null)
						{
							throw new NullReferenceException();
						}
						if ((uint)num2 >= num3)
						{
							throw new IndexOutOfRangeException();
						}
						float* ptr = (float*)Unsafe.AsPointer(ref cubismUnmanagedFloatArrayView.GetPinnableReference());
						int num5 = array.Length;
						float x = cubismUnmanagedFloatArrayView[num4 * 2];
						float y = *(float*)((byte*)ptr + (num4 * 8L + 4L));
						array[(nint)num2] = new Vector2
						{
							x = x,
							y = y
						};
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
						num4++;
					}
					return array;
				}
				return array;
			}
		}

		public unsafe int[] Indices
		{
			get
			{
				CubismUnmanagedDrawables cubismUnmanagedDrawables = UnmanagedDrawables;
				CubismUnmanagedIntArrayView indexCounts = cubismUnmanagedDrawables.IndexCounts;
				int unmanagedIndex = _unmanagedIndex;
				CubismUnmanagedUshortArrayView[] indices = cubismUnmanagedDrawables.Indices;
				int[] array = new int[indexCounts[_unmanagedIndex]];
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						CubismUnmanagedUshortArrayView cubismUnmanagedUshortArrayView = indices[_unmanagedIndex];
						if (cubismUnmanagedUshortArrayView == null)
						{
							throw new NullReferenceException();
						}
						if ((ulong)(uint)num << 1 == (ulong)(num2 * 2L))
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num2] = *(ushort*)((byte*)cubismUnmanagedUshortArrayView.UnmanagedFixedAddress + num2 * 2L);
						if ((ulong)(uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)) << 1 == (ulong)(num2 * 2L + 2L))
						{
							break;
						}
						num2++;
					}
					return array;
				}
				return array;
			}
		}

		public bool IsDoubleSided
		{
			get
			{
				CubismUnmanagedByteArrayView constantFlags = UnmanagedDrawables.ConstantFlags;
				int unmanagedIndex = _unmanagedIndex;
				return (byte)((byte)((uint)constantFlags[_unmanagedIndex] >> (2 & 7)) & (byte)1) != (byte)0;
			}
		}

		public bool IsMasked
		{
			get
			{
				CubismUnmanagedIntArrayView maskCounts = UnmanagedDrawables.MaskCounts;
				int unmanagedIndex = _unmanagedIndex;
				return maskCounts[_unmanagedIndex] > 0;
			}
		}

		public bool MultiplyBlend
		{
			get
			{
				CubismUnmanagedByteArrayView constantFlags = UnmanagedDrawables.ConstantFlags;
				int unmanagedIndex = _unmanagedIndex;
				return (byte)((byte)((uint)constantFlags[_unmanagedIndex] >> (1 & 7)) & (byte)1) != (byte)0;
			}
		}

		internal static GameObject CreateDrawables(CubismUnmanagedModel unmanagedModel)
		{
			GameObject gameObject = new GameObject("Drawables");
			CubismDrawable[] array = new CubismDrawable[unmanagedModel.Drawables.Count];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					CubismDrawable cubismDrawable = new GameObject().AddComponent<CubismDrawable>();
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2] = cubismDrawable;
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].transform.SetParent(gameObject.transform);
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].Reset(unmanagedModel, num);
					if (num + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return gameObject;
			}
			return gameObject;
		}

		internal void Revive(CubismUnmanagedModel unmanagedModel)
		{
			UnmanagedDrawables = unmanagedModel.Drawables;
		}

		private void Reset(CubismUnmanagedModel unmanagedModel, int unmanagedIndex)
		{
			UnmanagedDrawables = unmanagedModel.Drawables;
			_unmanagedIndex = unmanagedIndex;
			name = Id;
		}
	}
}
