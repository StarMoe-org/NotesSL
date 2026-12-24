using System;

namespace CriWare.Assets
{
	public interface ICriMemoryAssetImpl : ICriAssetImpl
	{
		IntPtr PinnedAddress { get; }

		int Size { get; }

		byte[] Data { get; }
	}
}
