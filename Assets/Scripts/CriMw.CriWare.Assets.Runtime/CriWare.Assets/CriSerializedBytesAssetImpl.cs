using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare.Assets
{
	[Serializable]
	public class CriSerializedBytesAssetImpl : ICriMemoryAssetImpl, ICriAssetImpl, IDisposable
	{
		[SerializeField]
		[HideInInspector]
		private byte[] data;

		private GCHandle handle;

		public IntPtr PinnedAddress
		{
			get
			{
				if ((ulong)(nuint)(nint)(IntPtr)handle == 0u)
				{
					handle = GCHandle.Alloc(data, GCHandleType.Pinned);
				}
				return handle.AddrOfPinnedObject();
			}
		}

		public int Size => data.Length;

		public byte[] Data => data;

		public void Dispose()
		{
			if ((ulong)(nuint)(nint)(IntPtr)handle != 0u)
			{
				handle.Free();
			}
		}

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
			if ((ulong)(nuint)(nint)(IntPtr)handle != 0u)
			{
				handle.Free();
			}
		}
	}
}
