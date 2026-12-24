using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedMoc
	{
		public IntPtr Ptr { get; private set; }

		public uint MocVersion { get; private set; }

		public static CubismUnmanagedMoc FromBytes(byte[] bytes)
		{
			if (bytes != null)
			{
				CubismUnmanagedMoc cubismUnmanagedMoc = new CubismUnmanagedMoc(bytes);
				return ((ulong)(nuint)(nint)cubismUnmanagedMoc.Ptr != 0u) ? cubismUnmanagedMoc : null;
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

		private CubismUnmanagedMoc(byte[] bytes)
		{
			IntPtr intPtr = CubismUnmanagedMemory.Allocate(bytes.Length, 64);
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CubismUnmanagedMemory.Write(bytes, intPtr);
				IntPtr intPtr2 = (Ptr = CubismCoreDll.ReviveMocInPlace(intPtr, (uint)bytes.Length));
				if ((ulong)(nuint)(nint)intPtr2 != 0u)
				{
					MocVersion = CubismCoreDll.GetMocVersion(intPtr2, (uint)bytes.Length);
				}
				else
				{
					CubismUnmanagedMemory.Deallocate(intPtr);
				}
			}
		}
	}
}
