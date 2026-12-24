using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	public sealed class CubismDynamicDrawableData
	{
		internal byte Flags { private get; set; }

		public float Opacity { get; internal set; }

		public int DrawOrder { get; internal set; }

		public int RenderOrder { get; internal set; }

		public Vector3[] VertexPositions { get; internal set; }

		public Color MultiplyColor { get; internal set; }

		public Color ScreenColor { get; internal set; }

		public bool IsVisible => (byte)(Flags & (byte)1) != (byte)0;

		public bool IsVisibilityDirty => (byte)((byte)((uint)Flags >> (1 & 7)) & (byte)1) != (byte)0;

		public bool IsOpacityDirty => (byte)((byte)((uint)Flags >> (2 & 7)) & (byte)1) != (byte)0;

		public bool IsDrawOrderDirty => (byte)((byte)((uint)Flags >> (3 & 7)) & (byte)1) != (byte)0;

		public bool IsRenderOrderDirty => (byte)((byte)((uint)Flags >> (4 & 7)) & (byte)1) != (byte)0;

		public bool AreVertexPositionsDirty => (byte)((byte)((uint)Flags >> (5 & 7)) & (byte)1) != (byte)0;

		public bool IsBlendColorDirty => (byte)((byte)((uint)Flags >> (6 & 7)) & (byte)1) != (byte)0;

		public bool IsAnyDirty => Flags != 0;

		internal unsafe static CubismDynamicDrawableData[] CreateData(CubismUnmanagedModel unmanagedModel)
		{
			CubismUnmanagedDrawables drawables = unmanagedModel.Drawables;
			CubismDynamicDrawableData[] array = new CubismDynamicDrawableData[drawables.Count];
			if (array.Length >= 1)
			{
				CubismUnmanagedIntArrayView vertexCounts = drawables.VertexCounts;
				long num = 0L;
				while (true)
				{
					CubismDynamicDrawableData cubismDynamicDrawableData = new CubismDynamicDrawableData();
					cubismDynamicDrawableData.VertexPositions = new Vector3[*(int*)((byte*)Unsafe.AsPointer(ref vertexCounts.GetPinnableReference()) + num * 4L)];
					array[(nint)num] = cubismDynamicDrawableData;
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
}
