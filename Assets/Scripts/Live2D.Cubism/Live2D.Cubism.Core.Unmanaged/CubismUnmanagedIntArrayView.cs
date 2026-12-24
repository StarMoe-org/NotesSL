using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedIntArrayView
	{
		public int Length { get; private set; }

		public unsafe bool IsValid
		{
			get
			{
				if ((ulong)UnmanagedFixedAddress != null)
				{
					return Length > 0;
				}
				return false;
			}
		}

		public unsafe int this[int index]
		{
			get
			{
				return *(int*)((byte*)UnmanagedFixedAddress + (index & 0x3FFFFFFFFFFFFFFFL) * 4L);
			}
			set
			{
				*(int*)((byte*)UnmanagedFixedAddress + (index & 0x3FFFFFFFFFFFFFFFL) * 4L) = value;
			}
		}

		private unsafe int* UnmanagedFixedAddress { get; set; }

		public unsafe ref int GetPinnableReference()
		{
			return ref *UnmanagedFixedAddress;
		}

		public unsafe CubismUnmanagedIntArrayView(int* address, int length)
		{
			UnmanagedFixedAddress = address;
			Length = length;
		}
	}
}
