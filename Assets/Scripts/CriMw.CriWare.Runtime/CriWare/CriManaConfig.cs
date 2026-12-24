using System;

namespace CriWare
{
	[Serializable]
	public class CriManaConfig
	{
		public int numberOfDecoders = 8;

		public int numberOfMaxEntries = 4;

		public readonly bool graphicsMultiThreaded = true;

		public bool useStreamerManager;
	}
}
