using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedCanvasInformation
	{
		public float CanvasWidth { get; private set; }

		public float CanvasHeight { get; private set; }

		public float CanvasOriginX { get; private set; }

		public float CanvasOriginY { get; private set; }

		public float PixelsPerUnit { get; private set; }

		internal unsafe CubismUnmanagedCanvasInformation(IntPtr modelPtr)
		{
			//The blocks IL_0124, IL_0134, IL_013f, IL_01e5, IL_01f5, IL_01f9, IL_0223, IL_0231, IL_023d, IL_02b6, IL_030f are reachable both inside and outside the pinned region starting at IL_00c1. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_023d, IL_02b6, IL_030f are reachable both inside and outside the pinned region starting at IL_01f5. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_014b, IL_0162, IL_0167, IL_016b, IL_0195, IL_01a3, IL_01a9, IL_01ad, IL_01d7, IL_01e5, IL_01f5, IL_01f9, IL_0223, IL_0231, IL_023d, IL_02b6, IL_030f are reachable both inside and outside the pinned region starting at IL_007f. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_023d, IL_02b6, IL_030f are reachable both inside and outside the pinned region starting at IL_01a9. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0231, IL_023d, IL_02b6, IL_030f, IL_034d are reachable both inside and outside the pinned region starting at IL_01a9. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_01e5, IL_01f5, IL_01f9, IL_0223, IL_023d, IL_02b6, IL_030f, IL_034d, IL_0354, IL_0359, IL_035d are reachable both inside and outside the pinned region starting at IL_0167. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_023d, IL_02b6, IL_030f, IL_034d, IL_0354 are reachable both inside and outside the pinned region starting at IL_01f5. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			if ((ulong)(nuint)(nint)modelPtr == 0u)
			{
				return;
			}
			float[] array = new float[2];
			float[] array2 = new float[2];
			float[] array3 = new float[1];
			float[] array4;
			float[] array5;
			float[] array6;
			float* ptr2;
			int num2;
			if (array != null)
			{
				int num = array.Length;
				if (array2 != null)
				{
					fixed (float* ptr = array)
					{
						ptr2 = ptr;
						num2 = array2.Length;
						if (array3 != null)
						{
							array4 = array2;
							fixed (float* ptr3 = array4)
							{
								float* ptr4 = ptr3;
								int num3 = array3.Length;
								array5 = array3;
								fixed (float* ptr5 = array5)
								{
									CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr4, (IntPtr)ptr5);
									int num4 = array.Length;
									CanvasWidth = array[0];
									CanvasHeight = array[1];
									int num5 = array2.Length;
									CanvasOriginX = array2[0];
									CanvasOriginY = array2[1];
									PixelsPerUnit = array3[0];
								}
							}
						}
						else
						{
							array6 = array2;
							fixed (float* ptr3 = array6)
							{
								CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr3, (IntPtr)(void*)null);
								int num4 = array.Length;
								CanvasWidth = array[0];
								CanvasHeight = array[1];
								int num5 = array2.Length;
								CanvasOriginX = array2[0];
								CanvasOriginY = array2[1];
								PixelsPerUnit = array3[0];
							}
						}
					}
					return;
				}
				fixed (float* ptr6 = array)
				{
					ptr2 = ptr6;
					if (array3 == null)
					{
						CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)(void*)null, (IntPtr)(void*)null);
						int num4 = array.Length;
						CanvasWidth = array[0];
						CanvasHeight = array[1];
						int num5 = array2.Length;
						CanvasOriginX = array2[0];
						CanvasOriginY = array2[1];
						PixelsPerUnit = array3[0];
						return;
					}
					float* ptr4 = null;
					int num3 = array3.Length;
					array5 = array3;
					fixed (float* ptr5 = array5)
					{
						CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr4, (IntPtr)ptr5);
						int num4 = array.Length;
						CanvasWidth = array[0];
						CanvasHeight = array[1];
						int num5 = array2.Length;
						CanvasOriginX = array2[0];
						CanvasOriginY = array2[1];
						PixelsPerUnit = array3[0];
					}
				}
				return;
			}
			if (array2 == null)
			{
				ptr2 = null;
				if (array3 != null)
				{
					float* ptr4 = null;
					int num3 = array3.Length;
					array5 = array3;
					fixed (float* ptr5 = array5)
					{
						CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr4, (IntPtr)ptr5);
						int num4 = array.Length;
						CanvasWidth = array[0];
						CanvasHeight = array[1];
						int num5 = array2.Length;
						CanvasOriginX = array2[0];
						CanvasOriginY = array2[1];
						PixelsPerUnit = array3[0];
					}
				}
				else
				{
					CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)(void*)null, (IntPtr)(void*)null);
					int num4 = array.Length;
					CanvasWidth = array[0];
					CanvasHeight = array[1];
					int num5 = array2.Length;
					CanvasOriginX = array2[0];
					CanvasOriginY = array2[1];
					PixelsPerUnit = array3[0];
				}
				return;
			}
			ptr2 = null;
			num2 = array2.Length;
			if (array3 != null)
			{
				array4 = array2;
				fixed (float* ptr3 = array4)
				{
					float* ptr4 = ptr3;
					int num3 = array3.Length;
					array5 = array3;
					fixed (float* ptr5 = array5)
					{
						CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr4, (IntPtr)ptr5);
						int num4 = array.Length;
						CanvasWidth = array[0];
						CanvasHeight = array[1];
						int num5 = array2.Length;
						CanvasOriginX = array2[0];
						CanvasOriginY = array2[1];
						PixelsPerUnit = array3[0];
					}
					return;
				}
			}
			array6 = array2;
			fixed (float* ptr3 = array6)
			{
				CubismCoreDll.ReadCanvasInfo(modelPtr, (IntPtr)ptr2, (IntPtr)ptr3, (IntPtr)(void*)null);
				int num4 = array.Length;
				CanvasWidth = array[0];
				CanvasHeight = array[1];
				int num5 = array2.Length;
				CanvasOriginX = array2[0];
				CanvasOriginY = array2[1];
				PixelsPerUnit = array3[0];
			}
		}
	}
}
