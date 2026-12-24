using System;

namespace Fwk.Crypt
{
	public static class AssetBundleCryptKeySettings
	{
		private static readonly byte[] _key = new byte[16]
		{
			115, 114, 164, 238, 119, 125, 179, 97, 173, 137,
			108, 153, 228, 8, 161, 130
		};

		private static readonly byte[] _nonceSeed = new byte[8] { 238, 36, 167, 2, 56, 226, 160, 229 };

		public static byte[] GetKey()
		{
			object obj = _key.Clone();
			byte[] array;
			if (obj == null)
			{
				array = null;
			}
			else
			{
				array = obj as byte[];
				if (array == null)
				{
					throw new InvalidCastException();
				}
			}
			return array;
		}

		public static byte[] GetNonceSeed()
		{
			object obj = _nonceSeed.Clone();
			byte[] array;
			if (obj == null)
			{
				array = null;
			}
			else
			{
				array = obj as byte[];
				if (array == null)
				{
					throw new InvalidCastException();
				}
			}
			return array;
		}
	}
}
