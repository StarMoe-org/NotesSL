using System;
using System.IO;
using System.IO.Compression;

namespace Fwk.Utility
{
	public static class Compression
	{
		public static byte[] Decompress(byte[] input)
		{
			using MemoryStream stream = new MemoryStream(input);
			GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
			byte[] result = default;
			Exception ex3;
			try
			{
				result = null;
				MemoryStream memoryStream = new MemoryStream();
				result = null;
				Exception ex2;
				try
				{
					gZipStream.CopyTo(memoryStream);
					result = memoryStream.ToArray();
				}
				catch (Exception ex)
				{
					ex2 = ex;
					result = null;
					goto IL_007e;
				}
				ex2 = null;
				IL_007e:
				((IDisposable)memoryStream)?.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
				ex3 = null;
			}
			catch (Exception ex4)
			{
				ex3 = ex4;
			}
			((IDisposable)gZipStream)?.Dispose();
			if (ex3 != null)
			{
				throw ex3;
			}
			return result;
		}
	}
}
