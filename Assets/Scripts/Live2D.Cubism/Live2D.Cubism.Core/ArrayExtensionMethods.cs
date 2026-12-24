using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	public static class ArrayExtensionMethods
	{
		public static CubismParameter FindById(this CubismParameter[] self, string id)
		{
			CubismParameter cubismParameter;
			if (self != null)
			{
				Span<CubismParameter> span = self.AsSpan();
				if (span.Length < 1)
				{
					cubismParameter = null;
				}
				else
				{
					int num = span.Length;
					int num2 = 0;
					while (true)
					{
						cubismParameter = span[num2];
						if (!(cubismParameter.name != id))
						{
							break;
						}
						if (num != 1)
						{
							num2++;
							num += -1;
							continue;
						}
						cubismParameter = null;
						break;
					}
				}
			}
			else
			{
				cubismParameter = null;
			}
			return cubismParameter;
		}

		internal static void Revive(this CubismParameter[] self, CubismUnmanagedModel model)
		{
			Array.Sort(self, (CubismParameter a, CubismParameter b) => a.UnmanagedIndex - b.UnmanagedIndex);
			Span<CubismParameter> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Revive(model);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		internal unsafe static void WriteTo(this CubismParameter[] self, CubismUnmanagedModel unmanagedModel)
		{
			CubismUnmanagedFloatArrayView values = unmanagedModel.Parameters.Values;
			float* ptr = (float*)((values == null) ? null : Unsafe.AsPointer(ref values.GetPinnableReference()));
			Span<CubismParameter> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				CubismParameter cubismParameter = span[num2];
				*(float*)((byte*)ptr + (cubismParameter.UnmanagedIndex & 0x3FFFFFFFFFFFFFFFL) * 4L) = cubismParameter.Value;
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		internal unsafe static void ReadFrom(this CubismParameter[] self, CubismUnmanagedModel unmanagedModel)
		{
			CubismUnmanagedFloatArrayView values = unmanagedModel.Parameters.Values;
			float* ptr = (float*)((values == null) ? null : Unsafe.AsPointer(ref values.GetPinnableReference()));
			Span<CubismParameter> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				CubismParameter cubismParameter = span[num2];
				cubismParameter.Value = *(float*)((byte*)ptr + (cubismParameter.UnmanagedIndex & 0x3FFFFFFFFFFFFFFFL) * 4L);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public static CubismPart FindById(this CubismPart[] self, string id)
		{
			CubismPart cubismPart;
			if (self != null)
			{
				Span<CubismPart> span = self.AsSpan();
				if (span.Length < 1)
				{
					cubismPart = null;
				}
				else
				{
					int num = span.Length;
					int num2 = 0;
					while (true)
					{
						cubismPart = span[num2];
						if (!(cubismPart.name != id))
						{
							break;
						}
						if (num != 1)
						{
							num2++;
							num += -1;
							continue;
						}
						cubismPart = null;
						break;
					}
				}
			}
			else
			{
				cubismPart = null;
			}
			return cubismPart;
		}

		internal static void Revive(this CubismPart[] self, CubismUnmanagedModel model)
		{
			Array.Sort(self, (CubismPart a, CubismPart b) => a.UnmanagedIndex - b.UnmanagedIndex);
			Span<CubismPart> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Revive(model);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		internal unsafe static void WriteTo(this CubismPart[] self, CubismUnmanagedModel unmanagedModel)
		{
			CubismUnmanagedFloatArrayView opacities = unmanagedModel.Parts.Opacities;
			float* ptr = (float*)((opacities == null) ? null : Unsafe.AsPointer(ref opacities.GetPinnableReference()));
			Span<CubismPart> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				CubismPart cubismPart = span[num2];
				*(float*)((byte*)ptr + (cubismPart.UnmanagedIndex & 0x3FFFFFFFFFFFFFFFL) * 4L) = cubismPart.Opacity;
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		internal static void Revive(this CubismDrawable[] self, CubismUnmanagedModel model)
		{
			Array.Sort(self, (CubismDrawable a, CubismDrawable b) => a.UnmanagedIndex - b.UnmanagedIndex);
			Span<CubismDrawable> span = self.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Revive(model);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		internal unsafe static void ReadFrom(this CubismDynamicDrawableData[] self, CubismUnmanagedModel unmanagedModel)
		{
			CubismUnmanagedDrawables drawables = unmanagedModel.Drawables;
			CubismUnmanagedByteArrayView flags = drawables.DynamicFlags;
			CubismUnmanagedFloatArrayView opacities = drawables.Opacities;
			CubismUnmanagedIntArrayView drawOrders = drawables.DrawOrders;
			CubismUnmanagedIntArrayView renderOrders = drawables.RenderOrders;
			CubismUnmanagedFloatArrayView[] vertexPositions = drawables.VertexPositions;
			CubismUnmanagedFloatArrayView multiplyColors = drawables.MultiplyColors;
			CubismUnmanagedFloatArrayView screenColors = drawables.ScreenColors;
			Span<CubismDynamicDrawableData> span = self.AsSpan();
			for (int i = 0; i < span.Length; i++)
			{
				CubismDynamicDrawableData data = span[i];
				data.Flags = flags[i];
				data.Opacity = opacities[i];
				data.DrawOrder = drawOrders[i];
				data.RenderOrder = renderOrders[i];
				if (!data.AreVertexPositionsDirty)
				{
					continue;
				}
				CubismUnmanagedFloatArrayView positions = vertexPositions[i];
				float* source = (float*)((positions == null) ? null : Unsafe.AsPointer(ref positions.GetPinnableReference()));
				Vector3[] destination = data.VertexPositions;
				for (int v = 0; v < destination.Length; v++)
				{
					destination[v].x = source[v * 2];
					destination[v].y = source[v * 2 + 1];
				}
				if (!data.IsBlendColorDirty)
				{
					continue;
				}
				int colorIndex = i * 4;
				data.MultiplyColor = new Color(multiplyColors[colorIndex], multiplyColors[colorIndex + 1], multiplyColors[colorIndex + 2], multiplyColors[colorIndex + 3]);
				data.ScreenColor = new Color(screenColors[colorIndex], screenColors[colorIndex + 1], screenColors[colorIndex + 2], screenColors[colorIndex + 3]);
			}
			drawables.ResetDynamicFlags();
		}
	}
}
