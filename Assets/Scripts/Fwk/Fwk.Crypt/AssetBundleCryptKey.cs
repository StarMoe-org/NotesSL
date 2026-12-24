using System;
using System.Security.Cryptography;
using System.Text;

namespace Fwk.Crypt
{
	public static class AssetBundleCryptKey
	{
		private static byte[]? _key;

		private static byte[]? _nonceSeed;

		private static int _encryptedHeaderSize = 16384;

		public static byte[] Key
		{
			get
			{
				if (_key != null)
				{
					return _key;
				}
				throw new InvalidOperationException("AssetBundleCryptKey has not been initialized. Call Initialize during app bootstrap.");
			}
		}

		public static int EncryptedHeaderSize => _encryptedHeaderSize;

		public static bool IsInitialized
		{
			get
			{
				if (_key != null)
				{
					return _nonceSeed != null;
				}
				return false;
			}
		}

		public static void Initialize(byte[] key, byte[] nonceSeed, int encryptedHeaderSize = 16384)
		{
			string paramName;
			string message;
			if (key != null)
			{
				if (key.Length != 16)
				{
					paramName = "key";
					message = "Key must be 16 bytes.";
				}
				else if (nonceSeed != null)
				{
					if (nonceSeed.Length != 8)
					{
						paramName = "nonceSeed";
						message = "Nonce seed must be <NonceLength> bytes.";
					}
					else
					{
						if (encryptedHeaderSize > 0)
						{
							object obj = key.Clone();
							if (obj != null)
							{
								if (!(obj is byte[] key2))
								{
									throw new InvalidCastException();
								}
								_key = key2;
								if (!(obj is byte[]))
								{
									throw new InvalidCastException();
								}
							}
							else
							{
								_key = null;
							}
							object obj2 = nonceSeed.Clone();
							if (obj2 != null)
							{
								if (!(obj2 is byte[] nonceSeed2))
								{
									throw new InvalidCastException();
								}
								_nonceSeed = nonceSeed2;
								if (!(obj2 is byte[]))
								{
									throw new InvalidCastException();
								}
							}
							else
							{
								_nonceSeed = null;
							}
							_encryptedHeaderSize = encryptedHeaderSize;
							return;
						}
						paramName = "encryptedHeaderSize";
						message = "Encrypted header size must be positive.";
					}
				}
				else
				{
					paramName = "nonceSeed";
					message = "Nonce seed must be <NonceLength> bytes.";
				}
			}
			else
			{
				paramName = "key";
				message = "Key must be 16 bytes.";
			}
			throw new ArgumentException(message, paramName);
		}

		public static byte[] GetNonceFor(string bundleName)
		{
			SystemException ex;
			if (!string.IsNullOrEmpty(bundleName))
			{
				if (_nonceSeed != null)
				{
					using SHA256 sHA = SHA256.Create();
					byte[] bytes = Encoding.UTF8.GetBytes(bundleName);
					int num = _nonceSeed.Length;
					byte[] array = new byte[bytes.Length + num];
					byte[] nonceSeed = _nonceSeed;
					Buffer.BlockCopy(nonceSeed, 0, array, 0, nonceSeed.Length);
					Buffer.BlockCopy(bytes, 0, array, _nonceSeed.Length, bytes.Length);
					byte[] src = sHA.ComputeHash(array);
					byte[] array2 = new byte[8];
					Buffer.BlockCopy(src, 0, array2, 0, 8);
					return array2;
				}
				ex = new InvalidOperationException("AssetBundleCryptKey has not been initialized.");
			}
			else
			{
				ex = new ArgumentException("bundleName must be non-empty.", "bundleName");
			}
			throw ex;
		}
	}
}
