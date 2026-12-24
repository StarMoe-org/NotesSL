using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedFloatArrayView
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

		public unsafe float this[int index]
		{
			get
			{
				return *(float*)((byte*)UnmanagedFixedAddress + (index & 0x3FFFFFFFFFFFFFFFL) * 4L);
			}
			set
			{
				*(float*)((byte*)UnmanagedFixedAddress + (index & 0x3FFFFFFFFFFFFFFFL) * 4L) = value;
			}
		}

		private unsafe float* UnmanagedFixedAddress { get; set; }

		public unsafe ref float GetPinnableReference()
		{
			return ref *UnmanagedFixedAddress;
		}

		public unsafe CubismUnmanagedFloatArrayView(float* address, int length)
		{
			UnmanagedFixedAddress = address;
			Length = length;
		}

		public unsafe CubismUnmanagedFloatArrayView(IntPtr address, int length)
		{
			UnmanagedFixedAddress = (float*)address;
			Length = length;
		}
	}
}
