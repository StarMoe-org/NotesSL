using System;
using System.Runtime.InteropServices;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedParts
	{
		public int Count { get; private set; }

		public string[] Ids { get; private set; }

		public CubismUnmanagedFloatArrayView Opacities { get; private set; }

		public CubismUnmanagedIntArrayView ParentIndices { get; private set; }

		internal unsafe CubismUnmanagedParts(IntPtr modelPtr)
		{
			Count = CubismCoreDll.GetPartCount(modelPtr);
			int partCount = CubismCoreDll.GetPartCount(modelPtr);
			Ids = new string[partCount];
			char** partIds = CubismCoreDll.GetPartIds(modelPtr);
			if (partCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					Ids[(nint)num] = Marshal.PtrToStringAnsi(*(IntPtr*)((byte*)partIds + num * 8L));
					if ((uint)partCount == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			Opacities = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetPartCount(modelPtr), address: CubismCoreDll.GetPartOpacities(modelPtr));
			ParentIndices = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetPartCount(modelPtr), address: CubismCoreDll.GetPartParentPartIndices(modelPtr));
		}
	}
}
