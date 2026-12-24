using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedDrawables
	{
		public int Count { get; private set; }

		public string[] Ids { get; private set; }

		public CubismUnmanagedByteArrayView ConstantFlags { get; private set; }

		public CubismUnmanagedByteArrayView DynamicFlags { get; private set; }

		public CubismUnmanagedIntArrayView TextureIndices { get; private set; }

		public CubismUnmanagedIntArrayView DrawOrders { get; private set; }

		public CubismUnmanagedIntArrayView RenderOrders { get; private set; }

		public CubismUnmanagedFloatArrayView Opacities { get; private set; }

		public CubismUnmanagedIntArrayView MaskCounts { get; private set; }

		public CubismUnmanagedIntArrayView[] Masks { get; private set; }

		public CubismUnmanagedIntArrayView VertexCounts { get; private set; }

		public CubismUnmanagedFloatArrayView[] VertexPositions { get; private set; }

		public CubismUnmanagedFloatArrayView[] VertexUvs { get; private set; }

		public CubismUnmanagedIntArrayView IndexCounts { get; private set; }

		public CubismUnmanagedUshortArrayView[] Indices { get; private set; }

		public CubismUnmanagedFloatArrayView MultiplyColors { get; private set; }

		public CubismUnmanagedFloatArrayView ScreenColors { get; private set; }

		public CubismUnmanagedIntArrayView ParentPartIndices { get; private set; }

		private IntPtr ModelPtr { get; set; }

		public void ResetDynamicFlags()
		{
			CubismCoreDll.ResetDrawableDynamicFlags(ModelPtr);
		}

		internal unsafe CubismUnmanagedDrawables(IntPtr modelPtr)
		{
			ModelPtr = modelPtr;
			Count = CubismCoreDll.GetDrawableCount(modelPtr);
			int drawableCount = CubismCoreDll.GetDrawableCount(modelPtr);
			Ids = new string[drawableCount];
			char** drawableIds = CubismCoreDll.GetDrawableIds(modelPtr);
			if (drawableCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					Ids[(nint)num] = Marshal.PtrToStringAnsi(*(IntPtr*)((byte*)drawableIds + num * 8L));
					if ((uint)drawableCount == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			ConstantFlags = new CubismUnmanagedByteArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableConstantFlags(modelPtr));
			DynamicFlags = new CubismUnmanagedByteArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableDynamicFlags(modelPtr));
			TextureIndices = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableTextureIndices(modelPtr));
			DrawOrders = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableDrawOrders(modelPtr));
			RenderOrders = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableRenderOrders(modelPtr));
			Opacities = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableOpacities(modelPtr));
			MaskCounts = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableMaskCounts(modelPtr));
			VertexCounts = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableVertexCounts(modelPtr));
			IndexCounts = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableIndexCounts(modelPtr));
			MultiplyColors = new CubismUnmanagedFloatArrayView(length: (CubismCoreDll.GetDrawableCount(modelPtr) & 0x3FFFFFFF) << 2, address: CubismCoreDll.GetDrawableMultiplyColors(modelPtr));
			ScreenColors = new CubismUnmanagedFloatArrayView(length: (CubismCoreDll.GetDrawableCount(modelPtr) & 0x3FFFFFFF) << 2, address: CubismCoreDll.GetDrawableScreenColors(modelPtr));
			ParentPartIndices = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetDrawableCount(modelPtr), address: CubismCoreDll.GetDrawableParentPartIndices(modelPtr));
			int drawableCount2 = CubismCoreDll.GetDrawableCount(modelPtr);
			CubismUnmanagedIntArrayView cubismUnmanagedIntArrayView = new CubismUnmanagedIntArrayView(CubismCoreDll.GetDrawableMaskCounts(modelPtr), drawableCount2);
			Masks = new CubismUnmanagedIntArrayView[drawableCount2];
			int** drawableMasks = CubismCoreDll.GetDrawableMasks(modelPtr);
			if (drawableCount2 >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					int* ptr = (int*)Unsafe.AsPointer(ref cubismUnmanagedIntArrayView.GetPinnableReference());
					Masks[(nint)num2] = new CubismUnmanagedIntArrayView(*(int**)((byte*)drawableMasks + (num2 & 0x1FFFFFFFFFFFFFFFL) * 8L), *(int*)((byte*)ptr + (num2 & 0x3FFFFFFFFFFFFFFFL) * 4L));
					if (num2 + 1L == (uint)drawableCount2)
					{
						break;
					}
					num2++;
				}
			}
			int drawableCount3 = CubismCoreDll.GetDrawableCount(modelPtr);
			CubismUnmanagedIntArrayView cubismUnmanagedIntArrayView2 = new CubismUnmanagedIntArrayView(CubismCoreDll.GetDrawableVertexCounts(modelPtr), drawableCount3);
			VertexPositions = new CubismUnmanagedFloatArrayView[drawableCount3];
			float** drawableVertexPositions = CubismCoreDll.GetDrawableVertexPositions(modelPtr);
			if (drawableCount3 >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					int* ptr2 = (int*)Unsafe.AsPointer(ref cubismUnmanagedIntArrayView2.GetPinnableReference());
					VertexPositions[(nint)num3] = new CubismUnmanagedFloatArrayView(*(float**)((byte*)drawableVertexPositions + (num3 & 0x1FFFFFFFFFFFFFFFL) * 8L), (*(int*)((byte*)ptr2 + (num3 & 0x3FFFFFFFFFFFFFFFL) * 4L) & 0x7FFFFFFF) << 1);
					if (num3 + 1L == (uint)drawableCount3)
					{
						break;
					}
					num3++;
				}
			}
			int drawableCount4 = CubismCoreDll.GetDrawableCount(modelPtr);
			CubismUnmanagedIntArrayView cubismUnmanagedIntArrayView3 = new CubismUnmanagedIntArrayView(CubismCoreDll.GetDrawableVertexCounts(modelPtr), drawableCount4);
			VertexUvs = new CubismUnmanagedFloatArrayView[drawableCount4];
			float** drawableVertexUvs = CubismCoreDll.GetDrawableVertexUvs(modelPtr);
			if (drawableCount4 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					int* ptr3 = (int*)Unsafe.AsPointer(ref cubismUnmanagedIntArrayView3.GetPinnableReference());
					VertexUvs[(nint)num4] = new CubismUnmanagedFloatArrayView(*(float**)((byte*)drawableVertexUvs + (num4 & 0x1FFFFFFFFFFFFFFFL) * 8L), (*(int*)((byte*)ptr3 + (num4 & 0x3FFFFFFFFFFFFFFFL) * 4L) & 0x7FFFFFFF) << 1);
					if (num4 + 1L == (uint)drawableCount4)
					{
						break;
					}
					num4++;
				}
			}
			int drawableCount5 = CubismCoreDll.GetDrawableCount(modelPtr);
			CubismUnmanagedIntArrayView cubismUnmanagedIntArrayView4 = new CubismUnmanagedIntArrayView(CubismCoreDll.GetDrawableIndexCounts(modelPtr), drawableCount5);
			Indices = new CubismUnmanagedUshortArrayView[drawableCount5];
			ushort** drawableIndices = CubismCoreDll.GetDrawableIndices(modelPtr);
			if (drawableCount5 < 1)
			{
				return;
			}
			long num5 = 0L;
			while (true)
			{
				int* ptr4 = (int*)Unsafe.AsPointer(ref cubismUnmanagedIntArrayView4.GetPinnableReference());
				Indices[(nint)num5] = new CubismUnmanagedUshortArrayView(*(ushort**)((byte*)drawableIndices + (num5 & 0x1FFFFFFFFFFFFFFFL) * 8L), *(int*)((byte*)ptr4 + (num5 & 0x3FFFFFFFFFFFFFFFL) * 4L));
				if (num5 + 1L == (uint)drawableCount5)
				{
					break;
				}
				num5++;
			}
		}
	}
}
