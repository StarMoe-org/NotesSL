using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedModel
	{
		public CubismUnmanagedParameters Parameters { get; private set; }

		public CubismUnmanagedParts Parts { get; private set; }

		public CubismUnmanagedDrawables Drawables { get; private set; }

		public CubismUnmanagedCanvasInformation CanvasInformation { get; private set; }

		public IntPtr Ptr { get; private set; }

		public static CubismUnmanagedModel FromMoc(CubismUnmanagedMoc moc)
		{
			if (moc != null)
			{
				CubismUnmanagedModel cubismUnmanagedModel = new CubismUnmanagedModel(moc);
				return ((ulong)(nuint)(nint)cubismUnmanagedModel.Ptr != 0u) ? cubismUnmanagedModel : null;
			}
			return null;
		}

		public void Release()
		{
			IntPtr intPtr = Ptr;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CubismUnmanagedMemory.Deallocate(intPtr);
				Ptr = (nint)0;
			}
		}

		private CubismUnmanagedModel(CubismUnmanagedMoc moc)
		{
			uint sizeofModel = CubismCoreDll.GetSizeofModel(moc.Ptr);
			IntPtr intPtr = CubismUnmanagedMemory.Allocate((int)sizeofModel, 16);
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				IntPtr intPtr2 = (Ptr = CubismCoreDll.InitializeModelInPlace(moc.Ptr, intPtr, sizeofModel));
				if ((ulong)(nuint)(nint)intPtr2 != 0u)
				{
					Parameters = new CubismUnmanagedParameters(intPtr2);
					Parts = new CubismUnmanagedParts(Ptr);
					Drawables = new CubismUnmanagedDrawables(Ptr);
					CanvasInformation = new CubismUnmanagedCanvasInformation(Ptr);
				}
				else
				{
					CubismUnmanagedMemory.Deallocate(intPtr);
				}
			}
		}
	}
}
