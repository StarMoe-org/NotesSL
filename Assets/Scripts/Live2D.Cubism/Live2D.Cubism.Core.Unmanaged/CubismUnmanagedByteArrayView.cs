using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedByteArrayView
	{
		public int Length { get; private set; }

		public unsafe byte this[int index]
		{
			get
			{
				return UnmanagedFixedAddress[index];
			}
			set
			{
				UnmanagedFixedAddress[index] = value;
			}
		}

		private unsafe byte* UnmanagedFixedAddress { get; set; }

		public unsafe CubismUnmanagedByteArrayView(byte* address, int length)
		{
			UnmanagedFixedAddress = address;
			Length = length;
		}
	}
}
