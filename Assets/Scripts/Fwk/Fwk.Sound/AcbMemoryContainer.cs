using System;
using System.Runtime.InteropServices;
using Cpp2CS;

namespace Fwk.Sound
{
	public sealed class AcbMemoryContainer : IDisposable
	{
		private GCHandle _handle;

		public byte[]? Data
		{
			get
			{
				return _handle.IsAllocated ? (byte[])_handle.Target : null;
			}
		}

		public AcbMemoryContainer(byte[] data)
		{
			_handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		}

		public void Dispose()
		{
			if ((ulong)(nuint)(nint)(IntPtr)_handle != 0u)
			{
				_handle.Free();
			}
		}
	}
}
