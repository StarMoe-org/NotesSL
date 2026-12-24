using System;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedUshortArrayView
	{
		public int Length { get; private set; }

		internal unsafe ushort* UnmanagedFixedAddress { get; private set; }

		public unsafe CubismUnmanagedUshortArrayView(ushort* address, int length)
		{
			UnmanagedFixedAddress = address;
			Length = length;
		}
	}
}
